// Requires: RangeGuard
namespace Competitive;

public sealed class PrefixSum
{
    private readonly long[] _sums;
    public int Length => _sums.Length - 1;

    public PrefixSum(ReadOnlySpan<long> values)
    {
        _sums = new long[checked(values.Length + 1)];
        for (int i = 0; i < values.Length; i++) _sums[i + 1] = checked(_sums[i] + values[i]);
    }

    public long Sum(int left, int right)
    {
        RangeGuard.Check(left, right, Length);
        return checked(_sums[right] - _sums[left]);
    }
}

/// <summary>Rectangle sums with exclusive bottom and right coordinates.</summary>
public sealed class PrefixSum2D
{
    private readonly long[,] _sums;
    public int Height => _sums.GetLength(0) - 1;
    public int Width => _sums.GetLength(1) - 1;

    public PrefixSum2D(long[,] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        _sums = new long[checked(values.GetLength(0) + 1), checked(values.GetLength(1) + 1)];
        for (int row = 0; row < Height; row++)
        {
            Int128 sum = 0;
            for (int col = 0; col < Width; col++)
            {
                sum += values[row, col];
                _sums[row + 1, col + 1] = checked((long)(sum + _sums[row, col + 1]));
            }
        }
    }

    public long Sum(int top, int left, int bottom, int right)
    {
        RangeGuard.Check(top, bottom, Height);
        RangeGuard.Check(left, right, Width);
        return checked((long)((Int128)_sums[bottom, right] - _sums[bottom, left]
            - _sums[top, right] + _sums[top, left]));
    }
}
