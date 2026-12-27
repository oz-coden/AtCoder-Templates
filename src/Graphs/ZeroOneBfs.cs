// Requires: GraphCore Deque
namespace Competitive;

public sealed partial class Graph
{
    public int[] ZeroOneBfs(int start)
    {
        RangeGuard.Index(start, VertexCount);
        if (_hasNonBinary) throw new InvalidOperationException("Costs must be zero or one.");
        var dist = new int[VertexCount];
        Array.Fill(dist, -1);
        var queue = new Deque<(int Vertex, int Distance)>();
        dist[start] = 0;
        queue.PushBack((start, 0));
        while (queue.TryPopFront(out var item))
        {
            var (v, d) = item;
            if (d != dist[v]) continue;
            foreach (var (to, cost) in _adj[v])
            {
                int next = d + (int)cost;
                if (dist[to] >= 0 && next >= dist[to]) continue;
                dist[to] = next;
                if (cost == 0) queue.PushFront((to, next));
                else queue.PushBack((to, next));
            }
        }
        return dist;
    }
}
