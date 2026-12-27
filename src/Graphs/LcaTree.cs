// Requires: RangeGuard
namespace Competitive;

/// <summary>Lowest common ancestor and distance queries on a rooted undirected tree via binary lifting.</summary>
public sealed class LcaTree
{
    private readonly int[][] _parent;
    private readonly int[] _depth;
    public int VertexCount => _depth.Length;

    public LcaTree(int n, IEnumerable<(int U, int V)> edges, int root = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);
        ArgumentNullException.ThrowIfNull(edges);
        RangeGuard.Index(root, n);
        var adj = new List<int>[n];
        for (int i = 0; i < n; i++) adj[i] = new();
        int count = 0;
        foreach (var (u, v) in edges)
        {
            RangeGuard.Index(u, n);
            RangeGuard.Index(v, n);
            adj[u].Add(v);
            adj[v].Add(u);
            count++;
        }
        if (count != n - 1) throw new ArgumentException("Expected n-1 edges.", nameof(edges));
        _depth = new int[n];
        Array.Fill(_depth, -1);
        _parent = new int[1 + BitOperations.Log2((uint)n)][];
        _parent[0] = new int[n];
        _parent[0][root] = root;
        _depth[root] = 0;
        var queue = new Queue<int>();
        queue.Enqueue(root);
        while (queue.TryDequeue(out int v))
        {
            foreach (int to in adj[v])
            {
                if (_depth[to] >= 0) continue;
                _parent[0][to] = v;
                _depth[to] = _depth[v] + 1;
                queue.Enqueue(to);
            }
        }
        if (Array.IndexOf(_depth, -1) >= 0) throw new ArgumentException("Disconnected tree.", nameof(edges));
        for (int k = 1; k < _parent.Length; k++)
        {
            int[] prev = _parent[k - 1];
            _parent[k] = new int[n];
            for (int i = 0; i < n; i++) _parent[k][i] = prev[prev[i]];
        }
    }

    public int Depth(int v)
    {
        RangeGuard.Index(v, VertexCount);
        return _depth[v];
    }

    public int Ancestor(int v, int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        if (steps > Depth(v)) return -1;
        for (int k = 0; steps != 0; steps >>= 1, k++)
            if ((steps & 1) != 0) v = _parent[k][v];
        return v;
    }

    public int Lca(int u, int v)
    {
        if (Depth(u) < Depth(v)) (u, v) = (v, u);
        u = Ancestor(u, _depth[u] - _depth[v]);
        if (u == v) return u;
        for (int k = _parent.Length - 1; k >= 0; k--)
        {
            if (_parent[k][u] == _parent[k][v]) continue;
            u = _parent[k][u];
            v = _parent[k][v];
        }
        return _parent[0][u];
    }

    public int Distance(int u, int v)
    {
        int baseDepth = _depth[Lca(u, v)];
        return (_depth[u] - baseDepth) + (_depth[v] - baseDepth);
    }
}
