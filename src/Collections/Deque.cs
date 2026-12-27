namespace Competitive;

/// <summary>Resizable double-ended queue with amortized O(1) insertion and O(1) indexing.</summary>
public sealed class Deque<T> : IReadOnlyList<T>
{
    private T[] _items;
    private int _head, _version;
    public int Capacity => _items.Length;
    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;

    public Deque(int capacity = 8)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(capacity, 1 << 30);
        _items = new T[BitOperations.RoundUpToPowerOf2((uint)Math.Max(1, capacity))];
    }

    public Deque(IEnumerable<T> collection) : this(collection.TryGetNonEnumeratedCount(out int n) ? n : 8)
    {
        foreach (var item in collection) PushBack(item);
    }

    private int Offset(int index) => (_head + index) & (Capacity - 1);

    private int At(int index) => index >= 0 && index < Count
        ? Offset(index) : throw new ArgumentOutOfRangeException(nameof(index));

    public T this[int index]
    {
        get => _items[At(index)];
        set { _items[At(index)] = value; _version++; }
    }

    public T this[Index index]
    {
        get => this[index.GetOffset(Count)];
        set => this[index.GetOffset(Count)] = value;
    }

    public T Front => PeekFront();
    public T Back => PeekBack();

    private void CopyTo(T[] destination)
    {
        int first = Math.Min(Capacity - _head, Count);
        Array.Copy(_items, _head, destination, 0, first);
        Array.Copy(_items, 0, destination, first, Count - first);
    }

    public T[] ToArray()
    {
        var items = new T[Count];
        CopyTo(items);
        return items;
    }

    private void MakeRoom()
    {
        if (Count < Capacity) return;
        var items = new T[checked(Capacity * 2)];
        CopyTo(items);
        _items = items;
        _head = 0;
    }

    public void PushFront(T item)
    {
        MakeRoom();
        _head = Offset(-1);
        _items[_head] = item;
        Count++;
        _version++;
    }

    public void PushBack(T item)
    {
        MakeRoom();
        _items[Offset(Count++)] = item;
        _version++;
    }

    public T PeekFront() => IsEmpty ? throw new InvalidOperationException("Empty deque.") : _items[_head];
    public T PeekBack() => IsEmpty ? throw new InvalidOperationException("Empty deque.") : _items[Offset(Count - 1)];

    public T PopFront()
    {
        T value = PeekFront();
        _items[_head] = default!;
        _head = Offset(1);
        Count--;
        _version++;
        return value;
    }

    public T PopBack()
    {
        T value = PeekBack();
        _items[Offset(--Count)] = default!;
        _version++;
        return value;
    }

    public bool TryPeekFront([MaybeNullWhen(false)] out T item)
    {
        item = IsEmpty ? default : PeekFront();
        return !IsEmpty;
    }

    public bool TryPeekBack([MaybeNullWhen(false)] out T item)
    {
        item = IsEmpty ? default : PeekBack();
        return !IsEmpty;
    }

    public bool TryPopFront([MaybeNullWhen(false)] out T item)
    {
        if (IsEmpty) { item = default; return false; }
        item = PopFront();
        return true;
    }

    public bool TryPopBack([MaybeNullWhen(false)] out T item)
    {
        if (IsEmpty) { item = default; return false; }
        item = PopBack();
        return true;
    }

    public void Clear()
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
        {
            int first = Math.Min(Capacity - _head, Count);
            Array.Clear(_items, _head, first);
            Array.Clear(_items, 0, Count - first);
        }
        _head = Count = 0;
        _version++;
    }

    public IEnumerator<T> GetEnumerator() => Enumerate(_version);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerator<T> Enumerate(int version)
    {
        for (int i = 0; ; i++)
        {
            if (version != _version) throw new InvalidOperationException("Deque was modified.");
            if (i == Count) yield break;
            yield return _items[Offset(i)];
        }
    }
}
