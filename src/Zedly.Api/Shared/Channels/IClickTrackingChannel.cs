using System.Threading.Channels;

namespace Zedly.Api.Shared.Channels;

/// <summary>
/// Interface responsável por definir o canal para rastreamento de cliques (Click Tracking).
/// </summary>
/// <remarks>
/// Este canal é utilizado para envio e recebimento de identificadores únicos (GUIDs)
/// associados a eventos de rastreamento de cliques.
/// </remarks>
public interface IClickTrackingChannel
{
    /// <summary>
    /// Representa o escritor do canal que permite o envio de identificadores (Guid) no canal de comunicação.
    /// </summary>
    ChannelWriter<Guid> Writer { get; }

    /// <summary>
    /// Representa o leitor do canal que permite o recebimento de identificadores (Guid) no canal de comunicação.
    /// </summary>
    ChannelReader<Guid> Reader { get; }
}