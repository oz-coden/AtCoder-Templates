// Requires: RangeGuard
namespace Competitive;

/// <summary>Zero-based adjacency lists. All distance arrays use -1 for unreachable vertices.</summary>
public sealed partial class Graph
{
    private readonly List<(int To, long Cost)>[] _adj;
    private bool _hasNegative, _hasNonBinary;
    public int VertexCount => _adj.Length;

    public Graph(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        _adj = new List<(int, long)>[n];
        for (int i = 0; i < n; i++) _adj[i] = new();
    }

    public void AddDirected(int from, int to, long cost = 1)
    {
        RangeGuard.Index(from, VertexCount);
        RangeGuard.Index(to, VertexCount);
        _adj[from].Add((to, cost));
        _hasNegative |= cost < 0;
        _hasNonBinary |= cost is not (0 or 1);
    }

    public void AddUndirected(int u, int v, long cost = 1)
    {
        AddDirected(u, v, cost);
        AddDirected(v, u, cost);
    }
}
