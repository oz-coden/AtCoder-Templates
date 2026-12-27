// Requires: Bounds SequenceOrder
namespace Competitive;

/// <summary>Distinct sorted values and their zero-based ranks under the same comparer.</summary>
public sealed class CoordinateCompression<T>
{
    private readonly T[] _values;
    private readonly IComparer<T> _comparer;
    public int Count => _values.Length;
    public T this[int rank] => _values[rank];

    public CoordinateCompression(IEnumerable<T> values, IComparer<T>? comparer = null)
    {
        _comparer = comparer ?? SequenceOrder<T>.Default;
        var sorted = values.ToArray();
        Array.Sort(sorted, _comparer);
        int size = 0;
        foreach (var item in sorted)
        {
            if (size == 0 || _comparer.Compare(sorted[size - 1], item) != 0)
                sorted[size++] = item;
        }
        Array.Resize(ref sorted, size);
        _values = sorted;
    }

    public int LowerBound(T value) => Bounds.LowerBound(_values, value, _comparer);
    public int UpperBound(T value) => Bounds.UpperBound(_values, value, _comparer);

    public int Rank(T value)
    {
        int i = LowerBound(value);
        if (i == Count || _comparer.Compare(_values[i], value) != 0) throw new KeyNotFoundException();
        return i;
    }

    public int[] Encode(IEnumerable<T> values) => values.Select(Rank).ToArray();
}
