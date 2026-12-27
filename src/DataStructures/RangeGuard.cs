namespace Competitive;

internal static class RangeGuard
{
    public static void Index(int index, int length)
    {
        if (index < 0 || index >= length) throw new ArgumentOutOfRangeException(nameof(index));
    }

    public static void Check(int left, int right, int length)
    {
        if (left < 0 || left > length) throw new ArgumentOutOfRangeException(nameof(left));
        if (right < left || right > length) throw new ArgumentOutOfRangeException(nameof(right));
    }
}
