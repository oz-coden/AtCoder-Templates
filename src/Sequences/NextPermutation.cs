// Requires: SequenceOrder
namespace Competitive;

public static partial class SequenceAlgorithms
{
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
