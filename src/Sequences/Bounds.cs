// Requires: SequenceOrder
namespace Competitive;

/// <summary>Binary searches on lists sorted by the supplied comparer. Returns Count if there is no match.</summary>
public static class Bounds
{
    public static int LowerBound<T>(IReadOnlyList<T> sorted, T key, IComparer<T>? comparer = null) =>
        Search(sorted, key, comparer ?? SequenceOrder<T>.Default, upper: false);

    public static int UpperBound<T>(IReadOnlyList<T> sorted, T key, IComparer<T>? comparer = null) =>
        Search(sorted, key, comparer ?? SequenceOrder<T>.Default, upper: true);

    private static int Search<T>(IReadOnlyList<T> sorted, T key, IComparer<T> comparer, bool upper)
    {
        int lo = 0, hi = sorted.Count;
        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            int cmp = comparer.Compare(sorted[mid], key);
            if (cmp < 0 || (upper && cmp == 0)) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
