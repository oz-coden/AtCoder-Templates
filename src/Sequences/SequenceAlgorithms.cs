// Requires: CoordinateCompression FenwickTree Deque SequenceOrder
namespace Competitive;

public static class SequenceAlgorithms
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

    public static long Inversions<T>(IReadOnlyList<T> values, IComparer<T>? comparer = null)
    {
        var ranks = new CoordinateCompression<T>(values, comparer);
        var counts = new FenwickTree(ranks.Count);
        long result = 0;
        for (int i = 0; i < values.Count; i++)
        {
            int r = ranks.Rank(values[i]);
            result += i - counts.PrefixSum(r + 1);
            counts.Add(r, 1);
        }
        return result;
    }

    /// <summary>Minimum in every window of the given width in linear time.</summary>
    public static T[] SlidingMin<T>(IReadOnlyList<T> values, int width, IComparer<T>? comparer = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, values.Count);
        comparer ??= SequenceOrder<T>.Default;
        var deque = new Deque<int>(width);
        var result = new T[values.Count - width + 1];
        for (int i = 0; i < values.Count; i++)
        {
            if (!deque.IsEmpty && deque.Front <= i - width) deque.PopFront();
            while (!deque.IsEmpty && comparer.Compare(values[deque.Back], values[i]) >= 0) deque.PopBack();
            deque.PushBack(i);
            if (i >= width - 1) result[i - width + 1] = values[deque.Front];
        }
        return result;
    }

    /// <summary>Advances in lexicographic order. At the last permutation restores the first and returns false.</summary>
    public static bool NextPermutation<T>(T[] values, IComparer<T>? comparer = null)
    {
        comparer ??= SequenceOrder<T>.Default;
        int i = values.Length - 2;
        while (i >= 0 && comparer.Compare(values[i], values[i + 1]) >= 0) i--;
        if (i < 0) { Array.Reverse(values); return false; }
        int j = values.Length - 1;
        while (comparer.Compare(values[i], values[j]) >= 0) j--;
        (values[i], values[j]) = (values[j], values[i]);
        Array.Reverse(values, i + 1, values.Length - i - 1);
        return true;
    }
}
