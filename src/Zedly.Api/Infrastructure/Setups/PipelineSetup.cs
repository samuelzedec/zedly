using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using ZedEndpoints.Extensions;
using Zedly.Api.Infrastructure.Persistence;
using Zedly.Api.Infrastructure.Services;

namespace Zedly.Api.Infrastructure.Setups;

internal static class PipelineSetup
{
    extension(WebApplication app)
    {
        public async ValueTask ConfigureAsync()
        {
            await app.ApplyMigrationsAsync();
            app.UseForwardedHeaders();
            app.UseExceptionHandler();
            app.ConfigureDocumentationApi();
            app.ConfigureHealthCheck();
            app.MapEndpointGroups("/api");
        }

        private async ValueTask ApplyMigrationsAsync()
        {
            if (!app.Environment.IsDevelopment())
                return;

            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await context.Database.MigrateAsync();
        }

        private void ConfigureDocumentationApi()
        {
            if (!app.Environment.IsDevelopment())
                return;

            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                options.Title = "Zedly API";
                options.DarkMode = true;
                options.DotNetFlag = true;
                options.WithClassicLayout();
            });
        }

        private void ConfigureHealthCheck()
        {
            app.MapHealthChecks("/health",
                new HealthCheckOptions { ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse });
        }
    }
}