using System.Text.Json;
using MaxMind.GeoIP2.Exceptions;
using Microsoft.Extensions.Options;
using UAParser;
using Zedly.Api.Infrastructure.Persistence.Models;
using Zedly.Api.Infrastructure.Services;
using Zedly.Api.Shared.Channels;
using Zedly.Api.Shared.Messages;
using Zedly.Api.Shared.Options;
using Zedly.Api.Shared.Repositories;

namespace Zedly.Api.Infrastructure.Consumers;

internal sealed class ClickTrackingConsumer(
    IClickTrackingChannel channel,
    GeoIpDatabaseProvider geoIpDatabaseProvider,
    IServiceScopeFactory scopeFactory,
    IOptions<ClickTrackingOptions> options,
    ILogger<ClickTrackingConsumer> logger)
    : BackgroundService
{
    private sealed record GeoLocation(string? Country, string? City);

    private static readonly Parser UaParser = Parser.GetDefault();
    private static readonly JsonSerializerOptions JsonSerializerOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly ClickTrackingOptions _clickTrackingOptions = options.Value;

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
        => Parallel.ForEachAsync(
            source: channel.Reader.ReadAllAsync(stoppingToken),
            parallelOptions: new ParallelOptions
            {
                MaxDegreeOfParallelism = _clickTrackingOptions.MaxDegreeOfParallelism,
                CancellationToken = stoppingToken
            },
            body: ProcessAsync
        );

    private async ValueTask ProcessAsync(
        Guid messageId,
        CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var outboxRepository = scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
        var linkAccessRepository = scope.ServiceProvider.GetRequiredService<ILinkAccessRepository>();

        var outboxMessage = await GetMessageAsync(outboxRepository, messageId, cancellationToken);
        if (outboxMessage is null) return;

        try
        {
            var clickTrackingMessage = ExtractClickTrackingMessage(outboxMessage);
            var linkAccess = GenerateLinkAccesses(clickTrackingMessage);

            await linkAccessRepository.CreateAsync(linkAccess, cancellationToken);
            await MarkAsProcessedAsync(outboxRepository, outboxMessage, error: null, cancellationToken);

            logger.LogInformation(
                "ClickTrackingMessage {MessageId} processada com sucesso para Shortcode {Shortcode}",
                messageId,
                clickTrackingMessage.Shortcode);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao processar ClickTrackingMessage {MessageId}", messageId);
            await MarkAsProcessedAsync(outboxRepository, outboxMessage, ex.Message, cancellationToken);
        }
    }

    private static async Task MarkAsProcessedAsync(
        IOutboxRepository outboxRepository,
        OutboxMessages outboxMessage,
        string? error,
        CancellationToken cancellationToken)
    {
        outboxMessage.ProcessedOn = DateTimeOffset.UtcNow;
        outboxMessage.Error = error;
        await outboxRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<OutboxMessages?> GetMessageAsync(
        IOutboxRepository outboxRepository,
        Guid messageId,
        CancellationToken cancellationToken)
    {
        var outboxMessage = await outboxRepository
            .GetByIdAsync(messageId, cancellationToken);

        if (outboxMessage is null)
            logger.LogWarning("OutboxMessage {MessageId} não encontrada no repositório", messageId);

        return outboxMessage;
    }

    private static ClickTrackingMessage ExtractClickTrackingMessage(OutboxMessages message)
    {
        if (message.Type != nameof(ClickTrackingMessage))
            throw new InvalidOperationException($"Tipo de mensagem inesperado: {message.Type}. Esperado: {nameof(ClickTrackingMessage)}");

        var clickTrackingMessage = JsonSerializer
            .Deserialize<ClickTrackingMessage>(message.Payload, JsonSerializerOptions);

        return clickTrackingMessage
            ?? throw new InvalidOperationException($"Falha ao desserializar ClickTrackingMessage da OutboxMessage {message.Id}");
    }

    private LinkAccesses GenerateLinkAccesses(ClickTrackingMessage message)
    {
        var clientInfo = UaParser.Parse(message.UserAgent);
        var geoLocation = ResolveGeoLocation(message.IpAddress);

        return new LinkAccesses
        {
            Shortcode = message.Shortcode,
            Referrer = message.Referrer,
            UserAgent = message.UserAgent,
            IpAddress = message.IpAddress,
            DeviceType = clientInfo.Device.Family,
            OS = clientInfo.OS.Family,
            Browser = clientInfo.UA.Family,
            GeoCountry = geoLocation.Country,
            GeoCity = geoLocation.City,
            ClickedUrl = message.ClickedUrl,
            ClickedAt = message.ClickedAt
        };
    }

    private GeoLocation ResolveGeoLocation(string? ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            logger.LogWarning("GeoIP lookup ignorado: IP ausente");
            return new GeoLocation(null, null);
        }

        try
        {
            var city = geoIpDatabaseProvider.GetReader().City(ipAddress);

            logger.LogDebug(
                "GeoIP resolvido para {IpAddress}: {Country}, {City}",
                ipAddress,
                city.Country.Name,
                city.City.Name);

            return new GeoLocation(city.Country.Name, city.City.Name);
        }
        catch (AddressNotFoundException)
        {
            logger.LogWarning("IP {IpAddress} não encontrado na base GeoIP", ipAddress);
            return new GeoLocation(null, null);
        }
    }
}