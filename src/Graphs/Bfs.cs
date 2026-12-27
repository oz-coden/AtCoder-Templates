// Requires: GraphCore
namespace Competitive;

public sealed partial class Graph
{
    /// <summary>Minimum number of edges, ignoring costs. Pass several starting vertices for multi-source BFS.</summary>
    public int[] Bfs(params ReadOnlySpan<int> sources)
    {
        var dist = new int[VertexCount];
        Array.Fill(dist, -1);
        var queue = new Queue<int>();
        foreach (int start in sources)
        {
            RangeGuard.Index(start, VertexCount);
            if (dist[start] == 0) continue;
            dist[start] = 0;
            queue.Enqueue(start);
        }
        while (queue.TryDequeue(out int v))
        {
            foreach (var (to, _) in _adj[v])
            {
                if (dist[to] >= 0) continue;
                dist[to] = dist[v] + 1;
                queue.Enqueue(to);
            }
        }
        return dist;
    }
}
