// Requires: RangeGuard
namespace Competitive;

/// <summary>Range actions on ordered products. compose(newer, older) applies older first.</summary>
public sealed class LazySegmentTree<T, TUpdate>
{
    private readonly T[] _tree;
    private readonly TUpdate[] _tags;
    private readonly bool[] _pending;
    private readonly T _identity;
    private readonly Func<T, T, T> _op;
    private readonly Func<TUpdate, T, int, T> _map;
    private readonly Func<TUpdate, TUpdate, TUpdate> _compose;
    public int Length { get; }
    public T AllProd => _tree[1];

    public LazySegmentTree(ReadOnlySpan<T> values, T identity, Func<T, T, T> op,
        Func<TUpdate, T, int, T> map, Func<TUpdate, TUpdate, TUpdate> compose)
    {
        Length = values.Length;
        _identity = identity;
        _op = op ?? throw new ArgumentNullException(nameof(op));
        _map = map ?? throw new ArgumentNullException(nameof(map));
        _compose = compose ?? throw new ArgumentNullException(nameof(compose));
        int size = Math.Max(2, checked(4 * Length));
        _tree = new T[size];
        _tags = new TUpdate[size];
        _pending = new bool[size];
        if (Length == 0) _tree[1] = identity;
        else Build(1, values);
    }

    private void Build(int p, ReadOnlySpan<T> values)
    {
        if (values.Length == 1) { _tree[p] = values[0]; return; }
        int mid = values.Length / 2;
        Build(2 * p, values[..mid]);
        Build(2 * p + 1, values[mid..]);
        Pull(p);
    }

    private void Pull(int p) => _tree[p] = _op(_tree[2 * p], _tree[2 * p + 1]);

    private void Tag(int p, int length, TUpdate update)
    {
        _tree[p] = _map(update, _tree[p], length);
        if (length == 1) return;
        _tags[p] = _pending[p] ? _compose(update, _tags[p]) : update;
        _pending[p] = true;
    }

    private void Push(int p, int length)
    {
        if (!_pending[p]) return;
        Tag(2 * p, length / 2, _tags[p]);
        Tag(2 * p + 1, length - length / 2, _tags[p]);
        _pending[p] = false;
        _tags[p] = default!;
    }

    public void Apply(int left, int right, TUpdate update)
    {
        RangeGuard.Check(left, right, Length);
        if (left < right) Apply(1, 0, Length, left, right, update);
    }

    private void Apply(int p, int lo, int hi, int left, int right, TUpdate update)
    {
        if (left <= lo && hi <= right) { Tag(p, hi - lo, update); return; }
        Push(p, hi - lo);
        int mid = (lo + hi) / 2;
        if (left < mid) Apply(2 * p, lo, mid, left, right, update);
        if (right > mid) Apply(2 * p + 1, mid, hi, left, right, update);
        Pull(p);
    }

    public T Prod(int left, int right)
    {
        RangeGuard.Check(left, right, Length);
        return left == right ? _identity : Prod(1, 0, Length, left, right);
    }

    private T Prod(int p, int lo, int hi, int left, int right)
    {
        if (left <= lo && hi <= right) return _tree[p];
        Push(p, hi - lo);
        int mid = (lo + hi) / 2;
        if (right <= mid) return Prod(2 * p, lo, mid, left, right);
        if (left >= mid) return Prod(2 * p + 1, mid, hi, left, right);
        return _op(Prod(2 * p, lo, mid, left, right), Prod(2 * p + 1, mid, hi, left, right));
    }

    public T this[int index]
    {
        get
        {
            RangeGuard.Index(index, Length);
            return Prod(index, index + 1);
        }
        set
        {
            RangeGuard.Index(index, Length);
            Set(1, 0, Length, index, value);
        }
    }

    private void Set(int p, int lo, int hi, int index, T value)
    {
        if (hi - lo == 1) { _tree[p] = value; return; }
        Push(p, hi - lo);
        int mid = (lo + hi) / 2;
        if (index < mid) Set(2 * p, lo, mid, index, value);
        else Set(2 * p + 1, mid, hi, index, value);
        Pull(p);
    }
}
