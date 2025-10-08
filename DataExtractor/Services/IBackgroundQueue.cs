public interface IBackgroundQueue<T>
{
    ValueTask EnqueueAsync(T item);
    IAsyncEnumerable<T> DequeueAllAsync(CancellationToken cancellationToken);
    ValueTask<T> DequeueAsync(CancellationToken cancellationToken);
}