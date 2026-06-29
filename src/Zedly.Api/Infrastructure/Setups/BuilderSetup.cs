using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using StackExchange.Redis;
using Zedly.Api.Infrastructure.Caching;
using Zedly.Api.Infrastructure.Channels;
using Zedly.Api.Infrastructure.Consumers;
using Zedly.Api.Infrastructure.Persistence;
using Zedly.Api.Infrastructure.Persistence.Repositories;
using Zedly.Api.Infrastructure.Services;
using Zedly.Api.Shared.Behaviors;
using Zedly.Api.Shared.Channels;
using Zedly.Api.Shared.Middlewares;
using Zedly.Api.Shared.Options;
using Zedly.Api.Shared.Repositories;
using Zedly.Api.Shared.Services;

namespace Zedly.Api.Infrastructure.Setups;

internal static class BuilderSetup
{
    extension(WebApplicationBuilder builder)
    {
        public void Configure()
        {
            builder.ConfigureApi();
            builder.ConfigureOptions();
            builder.ConfigureHealthChecks();
            builder.ConfigureDatabase();
            builder.ConfigureOpenTelemetry();
            builder.ConfigureServices();
            builder.ConfigureCaching();
        }

        private void ConfigureApi()
        {
            builder.Services.AddOpenApi();
            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

            builder.Services.AddMediator(options =>
            {
                options.ServiceLifetime = ServiceLifetime.Scoped;
                options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
            });

            builder.Services.AddValidatorsFromAssembly(
                typeof(Program).Assembly,
                includeInternalTypes: true
            );

            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
                options.KnownProxies.Add(IPAddress.Loopback);
            });
        }

        private void ConfigureHealthChecks()
        {
            builder.Services
                .AddHealthChecks()
                .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!);
        }


        private void ConfigureDatabase()
        {
            var isDevelopment = builder.Environment
                .IsDevelopment();

            builder.Services.AddDbContext<AppDbContext>(options => options
                .UseNpgsql(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    npgsql => npgsql
                        .MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)
                        .MigrationsHistoryTable("__ef_migrations_history"))
                .EnableSensitiveDataLogging(isDevelopment)
                .EnableDetailedErrors(isDevelopment));
        }

        private void ConfigureCaching()
        {
            var redisConnection = builder.Configuration
                .GetConnectionString("RedisConnection")!;

            builder.Services
                .AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnection))
                .AddStackExchangeRedisCache(options => options.Configuration = redisConnection);
        }

        private void ConfigureOpenTelemetry()
        {
            var openTelemetryOptions = builder.Configuration
                .GetSection("OpenTelemetry")
                .Get<OpenTelemetryOptions>()!;

            builder.Logging.AddOpenTelemetry(options =>
            {
                options.IncludeFormattedMessage = true;
                options.IncludeScopes = true;
            });

            builder.Services.AddOpenTelemetry()
                .ConfigureResource(resource => resource.AddService(
                    serviceName: openTelemetryOptions.ServiceName,
                    serviceVersion: openTelemetryOptions.ServiceVersion))
                .WithTracing(tracing => tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddNpgsql()
                    .AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(openTelemetryOptions.Endpoint);
                        options.Protocol = OtlpExportProtocol.Grpc;
                    }))
                .WithMetrics(metrics => metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(openTelemetryOptions.Endpoint);
                        options.Protocol = OtlpExportProtocol.Grpc;
                    }))
                .WithLogging(logging => logging.AddOtlpExporter());
        }

        private void ConfigureServices()
        {
            // Services
            builder.Services.AddSingleton<IHashService, HashService>();
            builder.Services.AddSingleton<IClickTrackingChannel, ClickTrackingChannel>();
            builder.Services.AddSingleton<GeoIpDatabaseProvider>();
            builder.Services.AddScoped<ICacheService, RedisCacheService>();
            builder.Services.AddScoped<IShortcodeCounterService, RedisCounterService>();

            // Background Services
            builder.Services.AddHostedService<ClickTrackingConsumer>();

            // Repositories
            builder.Services.AddScoped<ILinkRepository, LinkRepository>();
            builder.Services.AddScoped<ILinkAccessRepository, LinkAccessRepository>();
            builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();
        }

        private void ConfigureOptions()
        {
            builder.Services
                .AddOptions<HashIdsOptions>()
                .Bind(builder.Configuration.GetSection(HashIdsOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            builder.Services
                .AddOptions<OpenTelemetryOptions>()
                .Bind(builder.Configuration.GetSection(OpenTelemetryOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            builder.Services
                .AddOptions<GeoIpOptions>()
                .Bind(builder.Configuration.GetSection(GeoIpOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            builder.Services
                .AddOptions<ClickTrackingOptions>()
                .Bind(builder.Configuration.GetSection(ClickTrackingOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            builder.Services
                .AddOptions<ShortcodeCounter>()
                .Bind(builder.Configuration.GetSection(ShortcodeCounter.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
        }
    }
}