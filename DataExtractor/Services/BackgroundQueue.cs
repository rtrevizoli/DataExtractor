using System.Runtime.CompilerServices;
using System.Threading.Channels;

public class BackgroundQueue<T> : IBackgroundQueue<T>
{
    private readonly Channel<T> _channel = Channel.CreateUnbounded<T>();

    public async ValueTask EnqueueAsync(T item)
    {
        await _channel.Writer.WriteAsync(item);
    }

    public async IAsyncEnumerable<T> DequeueAllAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        while (await _channel.Reader.WaitToReadAsync(cancellationToken))
        {
            while (_channel.Reader.TryRead(out var item))
                yield return item;
        }
    }

    public async ValueTask<T> DequeueAsync(CancellationToken cancellationToken)
    {
        return await _channel.Reader.ReadAsync(cancellationToken);
    }
}