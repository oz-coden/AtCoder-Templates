// Requires: GraphCore
namespace Competitive;

public sealed partial class Graph
{
    public long[] Dijkstra(int start) => Dijkstra(start, out _);

    /// <summary>Predecessors are -1 for the source and unreachable vertices.</summary>
    public long[] Dijkstra(int start, out int[] previous)
    {
        RangeGuard.Index(start, VertexCount);
        if (_hasNegative) throw new InvalidOperationException("Dijkstra requires nonnegative costs.");
        previous = new int[VertexCount];
        Array.Fill(previous, -1);
        // An overflowing detour need not be a shortest path. Narrow only the final distances.
        var dist = new Int128[VertexCount];
        Array.Fill(dist, Int128.MaxValue);
        var queue = new PriorityQueue<int, Int128>();
        dist[start] = 0;
        queue.Enqueue(start, 0);
        while (queue.TryDequeue(out int v, out var d))
        {
            if (d != dist[v]) continue;
            foreach (var (to, cost) in _adj[v])
            {
                Int128 next = d + cost;
                if (next >= dist[to]) continue;
                dist[to] = next;
                previous[to] = v;
                queue.Enqueue(to, next);
            }
        }
        return Array.ConvertAll(dist, static d => d == Int128.MaxValue ? -1L : checked((long)d));
    }
}
