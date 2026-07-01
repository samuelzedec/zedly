using System.Text.Json;
using System.Threading.Channels;
using Bogus;
using NSubstitute;
using Shouldly;
using Zedly.Api.Features.Links.Redirect;
using Zedly.Api.Infrastructure.Persistence.Models;
using Zedly.Api.Shared.Channels;
using Zedly.Api.Shared.Constants;
using Zedly.Api.Shared.Messages;
using Zedly.Api.Shared.Repositories;
using Zedly.Api.Shared.Services;

namespace Zedly.UnitTests.Features.Links;

public sealed class RedirectHandlerTests
{
    private const string TestClass = nameof(RedirectHandler);

    private readonly Faker _faker = new();
    private readonly ILinkRepository _linkRepository = Substitute.For<ILinkRepository>();
    private readonly IOutboxRepository _outboxRepository = Substitute.For<IOutboxRepository>();
    private readonly ICacheService _cacheService = Substitute.For<ICacheService>();
    private readonly IClickTrackingChannel _clickTrackingChannel = Substitute.For<IClickTrackingChannel>();
    private readonly Channel<Guid> _canalDeCliques = Channel.CreateUnbounded<Guid>();
    private readonly RedirectHandler _handler;

    public RedirectHandlerTests()
    {
        _clickTrackingChannel.Writer.Returns(_canalDeCliques.Writer);
        _clickTrackingChannel.Reader.Returns(_canalDeCliques.Reader);

        _handler = new RedirectHandler(_linkRepository, _outboxRepository, _cacheService, _clickTrackingChannel);
    }

    private ClickTrackingMessage CriarClickTrackingMessage(string shortcode)
        => new(
            shortcode,
            _faker.Internet.Ip(),
            _faker.Internet.UserAgent(),
            _faker.Internet.Url(),
            _faker.Date.RecentOffset(),
            string.Empty);

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Deve retornar a URL do cache quando o shortcode estiver em cache.")]
    public async Task Handle_DeveRetornarUrlDoCache_QuandoShortcodeEstiverEmCache()
    {
        // Arrange
        var shortcode = _faker.Random.AlphaNumeric(6);
        var urlEmCache = _faker.Internet.Url();
        var query = new RedirectQuery(CriarClickTrackingMessage(shortcode));
        var chaveDeCache = $"{CacheKeyConstants.LinkShortcode}{shortcode}";

        _cacheService.GetAsync<string>(chaveDeCache).Returns(urlEmCache);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.IsSuccess.ShouldBeTrue();
        resultado.Value!.OriginalUrl.ShouldBe(urlEmCache);
    }

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Não deve consultar o repositório quando o shortcode estiver em cache.")]
    public async Task Handle_NaoDeveConsultarRepositorio_QuandoShortcodeEstiverEmCache()
    {
        // Arrange
        var shortcode = _faker.Random.AlphaNumeric(6);
        var query = new RedirectQuery(CriarClickTrackingMessage(shortcode));
        var chaveDeCache = $"{CacheKeyConstants.LinkShortcode}{shortcode}";

        _cacheService.GetAsync<string>(chaveDeCache).Returns(_faker.Internet.Url());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        await _linkRepository.DidNotReceive().GetByShortcodeAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Deve enfileirar o click tracking com a URL do cache quando o shortcode estiver em cache.")]
    public async Task Handle_DeveEnfileirarClickTrackingComUrlDoCache_QuandoShortcodeEstiverEmCache()
    {
        // Arrange
        var shortcode = _faker.Random.AlphaNumeric(6);
        var urlEmCache = _faker.Internet.Url();
        var query = new RedirectQuery(CriarClickTrackingMessage(shortcode));
        var chaveDeCache = $"{CacheKeyConstants.LinkShortcode}{shortcode}";

        _cacheService.GetAsync<string>(chaveDeCache).Returns(urlEmCache);

        OutboxMessages? outboxCriado = null;
        _ = _outboxRepository.CreateAsync(
            Arg.Do<OutboxMessages>(outbox => outboxCriado = outbox),
            Arg.Any<CancellationToken>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        outboxCriado.ShouldNotBeNull();
        outboxCriado!.Type.ShouldBe(nameof(ClickTrackingMessage));

        var mensagemEnfileirada = JsonSerializer.Deserialize<ClickTrackingMessage>(outboxCriado.Payload);
        mensagemEnfileirada!.Shortcode.ShouldBe(shortcode);
        mensagemEnfileirada.ClickedUrl.ShouldBe(urlEmCache);

        _canalDeCliques.Reader.TryRead(out var idEnviado).ShouldBeTrue();
        idEnviado.ShouldBe(outboxCriado.Id);
    }

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Deve retornar a URL do repositório e salvar no cache quando o shortcode não estiver em cache.")]
    public async Task Handle_DeveRetornarUrlDoRepositorioESalvarNoCache_QuandoShortcodeNaoEstiverEmCache()
    {
        // Arrange
        var shortcode = _faker.Random.AlphaNumeric(6);
        var query = new RedirectQuery(CriarClickTrackingMessage(shortcode));
        var chaveDeCache = $"{CacheKeyConstants.LinkShortcode}{shortcode}";
        var link = new Link { Shortcode = shortcode, OriginalUrl = _faker.Internet.Url() };

        _cacheService.GetAsync<string>(chaveDeCache).Returns((string?)null);
        _linkRepository.GetByShortcodeAsync(shortcode, Arg.Any<CancellationToken>()).Returns(link);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.IsSuccess.ShouldBeTrue();
        resultado.Value!.OriginalUrl.ShouldBe(link.OriginalUrl);
        await _cacheService.Received(1).SetAsync(chaveDeCache, link.OriginalUrl);
    }

    [Trait(TestClass, "Success")]
    [Fact(DisplayName = "Deve enfileirar o click tracking com a URL do repositório quando o shortcode não estiver em cache.")]
    public async Task Handle_DeveEnfileirarClickTrackingComUrlDoRepositorio_QuandoShortcodeNaoEstiverEmCache()
    {
        // Arrange
        var shortcode = _faker.Random.AlphaNumeric(6);
        var query = new RedirectQuery(CriarClickTrackingMessage(shortcode));
        var link = new Link { Shortcode = shortcode, OriginalUrl = _faker.Internet.Url() };

        _cacheService.GetAsync<string>(Arg.Any<string>()).Returns((string?)null);
        _linkRepository.GetByShortcodeAsync(shortcode, Arg.Any<CancellationToken>()).Returns(link);

        OutboxMessages? outboxCriado = null;
        _ = _outboxRepository.CreateAsync(
            Arg.Do<OutboxMessages>(outbox => outboxCriado = outbox),
            Arg.Any<CancellationToken>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        var mensagemEnfileirada = JsonSerializer.Deserialize<ClickTrackingMessage>(outboxCriado!.Payload);
        mensagemEnfileirada!.ClickedUrl.ShouldBe(link.OriginalUrl);

        _canalDeCliques.Reader.TryRead(out var idEnviado).ShouldBeTrue();
        idEnviado.ShouldBe(outboxCriado.Id);
    }

    [Trait(TestClass, "Failure")]
    [Fact(DisplayName = "Deve retornar NotFound quando o shortcode não existir no cache nem no repositório.")]
    public async Task Handle_DeveRetornarNotFound_QuandoShortcodeNaoExistirNoCacheNemNoRepositorio()
    {
        // Arrange
        var shortcode = _faker.Random.AlphaNumeric(6);
        var query = new RedirectQuery(CriarClickTrackingMessage(shortcode));

        _cacheService.GetAsync<string>(Arg.Any<string>()).Returns((string?)null);
        _linkRepository.GetByShortcodeAsync(shortcode, Arg.Any<CancellationToken>()).Returns((Link?)null);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.IsFailure.ShouldBeTrue();
        resultado.Error!.Message.ShouldBe("Shortcode não encontrado.");
    }

    [Trait(TestClass, "Failure")]
    [Fact(DisplayName = "Não deve enfileirar o click tracking quando o shortcode não for encontrado.")]
    public async Task Handle_NaoDeveEnfileirarClickTracking_QuandoShortcodeNaoForEncontrado()
    {
        // Arrange
        var shortcode = _faker.Random.AlphaNumeric(6);
        var query = new RedirectQuery(CriarClickTrackingMessage(shortcode));

        _cacheService.GetAsync<string>(Arg.Any<string>()).Returns((string?)null);
        _linkRepository.GetByShortcodeAsync(shortcode, Arg.Any<CancellationToken>()).Returns((Link?)null);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        await _outboxRepository.DidNotReceive().CreateAsync(Arg.Any<OutboxMessages>(), Arg.Any<CancellationToken>());
        _canalDeCliques.Reader.TryRead(out _).ShouldBeFalse();
    }
}