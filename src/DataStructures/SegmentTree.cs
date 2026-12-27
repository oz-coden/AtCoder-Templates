// Requires: RangeGuard
namespace Competitive;

/// <summary>Point updates and ordered products on [left, right). The operation must be associative.</summary>
public sealed class SegmentTree<T>
{
    private readonly T[] _tree;
    private readonly int _size;
    private readonly T _identity;
    private readonly Func<T, T, T> _op;
    public int Length { get; }
    public T AllProd => _tree[1];

    public SegmentTree(int n, T identity, Func<T, T, T> op)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(n, 1 << 29);
        _op = op ?? throw new ArgumentNullException(nameof(op));
        Length = n;
        _identity = identity;
        _size = (int)BitOperations.RoundUpToPowerOf2((uint)Math.Max(n, 1));
        _tree = new T[2 * _size];
        Array.Fill(_tree, identity);
    }

    public SegmentTree(ReadOnlySpan<T> values, T identity, Func<T, T, T> op) : this(values.Length, identity, op)
    {
        values.CopyTo(_tree.AsSpan(_size));
        for (int i = _size - 1; i > 0; --i) Pull(i);
    }

    private void Pull(int i) => _tree[i] = _op(_tree[2 * i], _tree[2 * i + 1]);

    public T this[int index] { get => Get(index); set => Set(index, value); }

    public T Get(int index)
    {
        RangeGuard.Index(index, Length);
        return _tree[_size + index];
    }

    public void Set(int index, T value)
    {
        RangeGuard.Index(index, Length);
        int p = _size + index;
        _tree[p] = value;
        while ((p >>= 1) != 0) Pull(p);
    }

    public T Prod(int left, int right)
    {
        RangeGuard.Check(left, right, Length);
        T prefix = _identity, suffix = _identity;
        for (left += _size, right += _size; left < right; left >>= 1, right >>= 1)
        {
            if ((left & 1) != 0) prefix = _op(prefix, _tree[left++]);
            if ((right & 1) != 0) suffix = _op(_tree[--right], suffix);
        }
        return _op(prefix, suffix);
    }

    /// <summary>Greatest r with accept(Prod(left, r)). Accept must start true and change at most once.</summary>
    public int MaxRight(int left, Func<T, bool> accept)
    {
        RangeGuard.Check(left, left, Length);
        Validate(accept);
        if (left == Length) return Length;
        int p = left + _size;
        T prefix = _identity;
        do
        {
            while ((p & 1) == 0) p >>= 1;
            T next = _op(prefix, _tree[p]);
            if (!accept(next))
            {
                // Descend only inside the first block that fails.
                while (p < _size)
                {
                    p *= 2;
                    next = _op(prefix, _tree[p]);
                    if (accept(next)) { prefix = next; p++; }
                }
                return p - _size;
            }
            prefix = next;
            p++;
        } while (!BitOperations.IsPow2(p));
        return Length;
    }

    /// <summary>Smallest l with accept(Prod(l, right)). Extending left must never turn false back to true.</summary>
    public int MinLeft(int right, Func<T, bool> accept)
    {
        RangeGuard.Check(0, right, Length);
        Validate(accept);
        if (right == 0) return 0;
        int p = right + _size;
        T suffix = _identity;
        do
        {
            p--;
            while (p > 1 && (p & 1) != 0) p >>= 1;
            T next = _op(_tree[p], suffix);
            if (!accept(next))
            {
                while (p < _size)
                {
                    p = 2 * p + 1;
                    next = _op(_tree[p], suffix);
                    if (accept(next)) { suffix = next; p--; }
                }
                return p + 1 - _size;
            }
            suffix = next;
        } while (!BitOperations.IsPow2(p));
        return 0;
    }

    private void Validate(Func<T, bool> accept)
    {
        ArgumentNullException.ThrowIfNull(accept);
        if (!accept(_identity)) throw new ArgumentException("Predicate must accept the identity.", nameof(accept));
    }
}
