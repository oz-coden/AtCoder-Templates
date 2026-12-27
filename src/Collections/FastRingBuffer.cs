// Requires: Deque
namespace Competitive;

/// <summary>Fixed capacity. Each push returns true if it evicted the opposite end.</summary>
public sealed class FastRingBuffer<T> : IReadOnlyList<T>
{
    private readonly Deque<T> _queue;
    public int Capacity { get; }
    public int Count => _queue.Count;
    public bool IsEmpty => _queue.IsEmpty;
    public bool IsFull => Count == Capacity;

    public FastRingBuffer(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        Capacity = capacity;
        _queue = new(capacity);
    }

    public T this[int index] { get => _queue[index]; set => _queue[index] = value; }
    public T this[Index index] { get => _queue[index]; set => _queue[index] = value; }
    public T Front => _queue.Front;
    public T Back => _queue.Back;

    public bool PushFront(T item)
    {
        bool full = IsFull;
        if (full) _queue.PopBack();
        _queue.PushFront(item);
        return full;
    }

    public bool PushBack(T item)
    {
        bool full = IsFull;
        if (full) _queue.PopFront();
        _queue.PushBack(item);
        return full;
    }

    public T PopFront() => _queue.PopFront();
    public T PopBack() => _queue.PopBack();
    public T PeekFront() => _queue.PeekFront();
    public T PeekBack() => _queue.PeekBack();
    public bool TryPopFront([MaybeNullWhen(false)] out T item) => _queue.TryPopFront(out item);
    public bool TryPopBack([MaybeNullWhen(false)] out T item) => _queue.TryPopBack(out item);
    public bool TryPeekFront([MaybeNullWhen(false)] out T item) => _queue.TryPeekFront(out item);
    public bool TryPeekBack([MaybeNullWhen(false)] out T item) => _queue.TryPeekBack(out item);
    public void Clear() => _queue.Clear();
    public T[] ToArray() => _queue.ToArray();
    public IEnumerator<T> GetEnumerator() => _queue.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
