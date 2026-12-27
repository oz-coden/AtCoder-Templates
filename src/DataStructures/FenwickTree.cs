// Requires: RangeGuard
namespace Competitive;

/// <summary>Point additions and half-open range sums. Stored sums must fit in Int64.</summary>
public sealed class FenwickTree
{
    private readonly long[] _bit;
    public int Length => _bit.Length - 1;

    public FenwickTree(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        _bit = new long[checked(n + 1)];
    }

    public FenwickTree(ReadOnlySpan<long> values) : this(values.Length)
    {
        for (int i = 1; i <= Length; i++)
        {
            _bit[i] += values[i - 1];
            int parent = i + (i & -i);
            if ((uint)parent <= (uint)Length) _bit[parent] += _bit[i];
        }
    }

    public void Add(int index, long delta)
    {
        RangeGuard.Index(index, Length);
        for (int i = index + 1; (uint)i <= (uint)Length; i += i & -i) _bit[i] += delta;
    }

    public long PrefixSum(int right)
    {
        RangeGuard.Check(0, right, Length);
        long sum = 0;
        for (int i = right; i > 0; i &= i - 1) sum += _bit[i];
        return sum;
    }

    public long Sum(int left, int right)
    {
        RangeGuard.Check(left, right, Length);
        return PrefixSum(right) - PrefixSum(left);
    }

    /// <summary>First index i with PrefixSum(i+1) >= target, or Length. Requires nonnegative elements.</summary>
    public int LowerBound(long target)
    {
        if (target <= 0) return 0;
        int pos = 0;
        for (int step = 1 << BitOperations.Log2((uint)Length); step > 0; step >>= 1)
        {
            int next = pos + step;
            if (next <= Length && _bit[next] < target)
            {
                pos = next;
                target -= _bit[next];
            }
        }
        return pos;
    }
}
