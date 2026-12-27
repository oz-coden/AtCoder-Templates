// Requires: CoordinateCompression FenwickTree
namespace Competitive;

public static partial class SequenceAlgorithms
{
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
}
