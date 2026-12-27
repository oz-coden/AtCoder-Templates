// Requires: RangeGuard Deque
namespace Competitive;

/// <summary>Zero-based adjacency lists. All distance arrays use -1 for unreachable vertices.</summary>
public sealed class Graph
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

    /// <summary>Returns false and an empty array if there is a directed cycle.</summary>
    public bool TryTopologicalSort(out int[] order)
    {
        var incoming = new int[VertexCount];
        foreach (var edges in _adj)
            foreach (var (to, _) in edges)
                incoming[to]++;
        order = new int[VertexCount];
        int count = 0;
        for (int i = 0; i < VertexCount; i++)
            if (incoming[i] == 0) order[count++] = i;
        for (int i = 0; i < count; i++)
            foreach (var (to, _) in _adj[order[i]])
                if (--incoming[to] == 0) order[count++] = to;
        if (count == VertexCount) return true;
        order = [];
        return false;
    }

    /// <summary>Component IDs are consecutive from zero, in topological order of the condensation DAG.</summary>
    public int[] StronglyConnectedComponents()
    {
        var reverse = new List<int>[VertexCount];
        for (int i = 0; i < VertexCount; i++) reverse[i] = new();
        for (int i = 0; i < VertexCount; i++)
            foreach (var (to, _) in _adj[i]) reverse[to].Add(i);

        // Record postorder without depending on the process stack for long paths.
        var seen = new bool[VertexCount];
        var order = new Stack<int>();
        var frames = new Stack<(int Vertex, int Edge)>();
        for (int root = 0; root < VertexCount; root++)
        {
            if (seen[root]) continue;
            frames.Push((root, 0));
            seen[root] = true;
            while (frames.TryPop(out var frame))
            {
                var (v, i) = frame;
                if (i == _adj[v].Count) { order.Push(v); continue; }
                frames.Push((v, i + 1));
                int to = _adj[v][i].To;
                if (seen[to]) continue;
                seen[to] = true;
                frames.Push((to, 0));
            }
        }

        var id = new int[VertexCount];
        Array.Fill(id, -1);
        int component = 0;
        var stack = new Stack<int>();
        while (order.TryPop(out int root))
        {
            if (id[root] >= 0) continue;
            id[root] = component;
            stack.Push(root);
            while (stack.TryPop(out int v))
            {
                foreach (int to in reverse[v])
                {
                    if (id[to] >= 0) continue;
                    id[to] = component;
                    stack.Push(to);
                }
            }
            component++;
        }
        return id;
    }
}
