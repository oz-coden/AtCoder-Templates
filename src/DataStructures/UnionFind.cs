namespace Competitive;

/// <summary>Disjoint sets with path compression and union by size. Indexing starts at zero.</summary>
public sealed class UnionFind
{
    // Negative at roots, where the absolute value is the component size.
    private readonly int[] _parent;
    public int Length => _parent.Length;
    public int GroupCount { get; private set; }

    public UnionFind(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        GroupCount = n;
        _parent = new int[n];
        Array.Fill(_parent, -1);
    }

    public int Leader(int x)
    {
        if ((uint)x >= (uint)Length) throw new ArgumentOutOfRangeException(nameof(x));
        int root = x;
        while (_parent[root] >= 0) root = _parent[root];
        while (x != root)
        {
            int parent = _parent[x];
            _parent[x] = root;
            x = parent;
        }
        return root;
    }

    public bool Same(int a, int b) => Leader(a) == Leader(b);
    public int Size(int x) => -_parent[Leader(x)];

    /// <summary>Returns true only if two previously distinct components were joined.</summary>
    public bool Merge(int a, int b)
    {
        a = Leader(a);
        b = Leader(b);
        if (a == b) return false;
        if (_parent[a] > _parent[b]) (a, b) = (b, a);
        _parent[a] += _parent[b];
        _parent[b] = a;
        GroupCount--;
        return true;
    }

    public int[][] Groups()
    {
        var index = new int[Length];
        var groups = new int[GroupCount][];
        var next = new int[GroupCount];
        int count = 0;
        for (int i = 0; i < Length; i++)
        {
            if (_parent[i] >= 0) continue;
            index[i] = count;
            groups[count++] = new int[-_parent[i]];
        }
        for (int i = 0; i < Length; i++)
        {
            int group = index[Leader(i)];
            groups[group][next[group]++] = i;
        }
        return groups;
    }
}
