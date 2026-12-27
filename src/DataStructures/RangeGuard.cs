namespace Competitive;

internal static class RangeGuard
{
    public static void Index(int index, int length)
    {
        if ((uint)index >= (uint)length) throw new ArgumentOutOfRangeException(nameof(index));
    }

    public static void Check(int left, int right, int length)
    {
        if ((uint)left > (uint)length) throw new ArgumentOutOfRangeException(nameof(left));
        if (right < left || right > length) throw new ArgumentOutOfRangeException(nameof(right));
    }
}
