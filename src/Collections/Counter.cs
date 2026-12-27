// Requires: DefaultDict
namespace Competitive;

/// <summary>Signed counts. Absent keys read as zero without insertion. Zero counts are retained until removed.</summary>
public sealed class Counter<TKey> : IReadOnlyDictionary<TKey, long> where TKey : notnull
{
    private readonly Dictionary<TKey, long> _counts;

    public Counter(int capacity = 0, IEqualityComparer<TKey>? comparer = null) => _counts = new(capacity, comparer);

    public Counter(IEnumerable<TKey> collection, IEqualityComparer<TKey>? comparer = null) : this(0, comparer)
    {
        ArgumentNullException.ThrowIfNull(collection);
        foreach (var key in collection) Add(key);
    }

    public long this[TKey key]
    {
        get => _counts.GetValueOrDefault(key);
        set => _counts[key] = value;
    }

    public long Add(TKey key, long count = 1)
    {
        ref long slot = ref CollectionsMarshal.GetValueRefOrAddDefault(_counts, key, out _);
        return slot = checked(slot + count);
    }

    public bool Remove(TKey key) => _counts.Remove(key);
    public void Clear() => _counts.Clear();
    public bool ContainsKey(TKey key) => _counts.ContainsKey(key);
    public bool TryGetValue(TKey key, out long value) => _counts.TryGetValue(key, out value);
    public long GetOrDefault(TKey key, long fallback = 0) => _counts.GetValueOrDefault(key, fallback);
    public int Count => _counts.Count;
    public IEnumerable<TKey> Keys => _counts.Keys;
    public IEnumerable<long> Values => _counts.Values;
    public long Total
    {
        get
        {
            Int128 sum = 0;
            foreach (var value in _counts.Values) sum += value;
            return checked((long)sum);
        }
    }
    public long MaxCount => Count == 0 ? 0 : Values.Max();
    public long MinCount => Count == 0 ? 0 : Values.Min();

    public KeyValuePair<TKey, long>[] MostCommon(int? n = null) =>
        _counts.OrderByDescending(p => p.Value).Take(n ?? Count).ToArray();

    public List<TKey> GetAllMostCommon() => GetKeysByCount(MaxCount);
    public List<TKey> GetKeysByCount(long targetCount) =>
        _counts.Where(p => p.Value == targetCount).Select(p => p.Key).ToList();

    public DefaultDict<long, List<TKey>> ToCountGroups()
    {
        var groups = new DefaultDict<long, List<TKey>>(static () => new());
        foreach (var (key, value) in _counts) groups[value].Add(key);
        return groups;
    }

    public Dictionary<TKey, long>.Enumerator GetEnumerator() => _counts.GetEnumerator();
    IEnumerator<KeyValuePair<TKey, long>> IEnumerable<KeyValuePair<TKey, long>>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
