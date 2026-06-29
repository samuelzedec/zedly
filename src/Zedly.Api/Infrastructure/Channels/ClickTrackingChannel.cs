using System.Threading.Channels;
using Zedly.Api.Shared.Channels;

namespace Zedly.Api.Infrastructure.Channels;

internal sealed class ClickTrackingChannel : IClickTrackingChannel
{
    private readonly Channel<Guid> _channel = Channel.CreateUnbounded<Guid>(new UnboundedChannelOptions
    {
        SingleReader = false, SingleWriter = false
    });

    public ChannelWriter<Guid> Writer
        => _channel.Writer;

    public ChannelReader<Guid> Reader
        => _channel.Reader;
}