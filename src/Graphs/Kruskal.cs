// Requires: UnionFind
namespace Competitive;

public static class Kruskal
{
    /// <summary>Minimum spanning forest on undirected edges. A connected nonempty graph selects n-1 edges.</summary>
    public static (long Cost, (int U, int V, long Cost)[] Edges) MinimumSpanningForest(
        int n, IEnumerable<(int U, int V, long Cost)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        var sets = new UnionFind(n);
        var result = new List<(int, int, long)>();
        Int128 total = 0;
        foreach (var edge in edges.OrderBy(e => e.Cost))
        {
            if (!sets.Merge(edge.U, edge.V)) continue;
            result.Add(edge);
            total += edge.Cost;
        }
        return (checked((long)total), result.ToArray());
    }
}
