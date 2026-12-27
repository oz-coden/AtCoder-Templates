namespace Competitive;

/// <summary>Reading a missing key through the indexer inserts its default. Lookup methods never insert.</summary>
public sealed class DefaultDict<TKey, TValue> : IReadOnlyDictionary<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, TValue> _map;
    private readonly Func<TValue>? _factory;
    private readonly TValue _default = default!;

    // One positional argument sets the default. With two ints the capacity comes first.
    public DefaultDict(TValue defaultValue = default!) : this(0, defaultValue) { }

    public DefaultDict(IEqualityComparer<TKey>? comparer, TValue defaultValue = default!)
        : this(0, defaultValue, comparer) { }

    public DefaultDict(TValue value, IEqualityComparer<TKey>? comparer)
        : this(0, value, comparer) { }

    public DefaultDict(int capacity, TValue defaultValue = default!, IEqualityComparer<TKey>? comparer = null)
    {
        if (defaultValue is null)
            throw new ArgumentNullException(nameof(defaultValue),
                "Supply a non-null default value or a factory such as () => new List<int>().");
        _default = defaultValue;
        _map = new(capacity, comparer);
    }

    public DefaultDict(Func<TValue> defaultFactory, int capacity = 0, IEqualityComparer<TKey>? comparer = null)
    {
        _factory = defaultFactory ?? throw new ArgumentNullException(nameof(defaultFactory));
        _map = new(capacity, comparer);
    }

    public DefaultDict(int initialCapacity, Func<TValue> defaultFactory) : this(defaultFactory, initialCapacity) { }

    public DefaultDict(IEqualityComparer<TKey>? keyComparer, Func<TValue> defaultFactory)
        : this(defaultFactory, 0, keyComparer) { }

    public DefaultDict(int initialCapacity, IEqualityComparer<TKey>? comparer, Func<TValue> defaultFactory)
        : this(defaultFactory, initialCapacity, comparer) { }

    public int Count => _map.Count;
    public IEnumerable<TKey> Keys => _map.Keys;
    public IEnumerable<TValue> Values => _map.Values;
    public IEqualityComparer<TKey> Comparer => _map.Comparer;

    public TValue this[TKey key]
    {
        get
        {
            if (_map.TryGetValue(key, out var value)) return value;
            // Never retain an interior reference across user code or insert before the factory succeeds.
            value = _factory is null ? _default : _factory();
            if (value is null) throw new InvalidOperationException("The default factory returned null.");
            return _map.TryAdd(key, value) ? value : _map[key];
        }
        set => _map[key] = value;
    }

    public void Add(TKey key, TValue value) => _map.Add(key, value);
    public bool TryAdd(TKey key, TValue value) => _map.TryAdd(key, value);
    public bool Remove(TKey key) => _map.Remove(key);
    public void Clear() => _map.Clear();
    public bool ContainsKey(TKey key) => _map.ContainsKey(key);
    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value) => _map.TryGetValue(key, out value);
    public TValue? GetOrDefault(TKey key, TValue? fallback = default) =>
        _map.TryGetValue(key, out var value) ? value : fallback;
    public Dictionary<TKey, TValue>.Enumerator GetEnumerator() => _map.GetEnumerator();
    IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
