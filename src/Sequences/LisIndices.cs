// Requires: Bounds SequenceOrder
namespace Competitive;

public static partial class SequenceAlgorithms
{
    /// <summary>Indices of one longest increasing (or nondecreasing) subsequence in O(n log n).</summary>
    public static int[] LisIndices<T>(IReadOnlyList<T> values, bool strict = true, IComparer<T>? comparer = null)
    {
        comparer ??= SequenceOrder<T>.Default;
        var tails = new List<T>();
        var last = new int[values.Count];
        var prev = new int[values.Count];
        for (int i = 0; i < values.Count; i++)
        {
            T x = values[i];
            int len = strict ? Bounds.LowerBound(tails, x, comparer) : Bounds.UpperBound(tails, x, comparer);
            if (len == tails.Count) tails.Add(x);
            else tails[len] = x;
            prev[i] = len == 0 ? -1 : last[len - 1];
            last[len] = i;
        }
        if (tails.Count == 0) return [];
        var result = new int[tails.Count];
        int pos = last[result.Length - 1];
        for (int i = result.Length - 1; i >= 0; i--)
        {
            result[i] = pos;
            pos = prev[pos];
        }
        return result;
    }
}
