using MaxMind.GeoIP2;
using Microsoft.Extensions.Options;
using Zedly.Api.Shared.Options;

namespace Zedly.Api.Infrastructure.Services;

/// <summary>
/// Classe responsável por gerenciar o provedor do banco de dados GeoIP.
/// Realiza operações relacionadas ao carregamento, acesso e recarregamento do banco de dados
/// GeoIP de forma thread-safe.
/// </summary>
internal sealed class GeoIpDatabaseProvider : IDisposable
{
    private DatabaseReader _reader;
    private readonly Lock _lock = new();
    private readonly string _path;

    public GeoIpDatabaseProvider(IOptions<GeoIpOptions> options)
    {
        _path = options.Value.DatabasePath;
        _reader = new DatabaseReader(_path);
    }

    /// <summary>
    /// Obtém a instância atual do leitor de banco de dados GeoIP.
    /// Garante que a operação seja thread-safe utilizando um bloqueio para acesso sincronizado.
    /// </summary>
    /// <returns>Uma instância de <see cref="MaxMind.GeoIP2.DatabaseReader"/> representando o leitor de banco de dados GeoIP atual.</returns>
    public DatabaseReader GetReader()
    {
        lock (_lock)
        {
            return _reader;
        }
    }

    /// <summary>
    /// Recarrega o leitor de banco de dados GeoIP, substituindo a instância atual por uma nova.
    /// Garante a substituição de forma thread-safe, utilizando um bloqueio para sincronização,
    /// enquanto assegura a liberação adequada dos recursos do leitor anterior.
    /// </summary>
    public void Reload()
    {
        var newRader = new DatabaseReader(_path);
        lock (_lock)
        {
            var oldReader = _reader;
            _reader = newRader;
            oldReader.Dispose();
        }
    }

    public void Dispose() => _reader.Dispose();
}