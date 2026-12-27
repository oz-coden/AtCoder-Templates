// Requires: Deque SequenceOrder
namespace Competitive;

public static partial class SequenceAlgorithms
{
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
}
