// Requires: GraphCore
namespace Competitive;

public sealed partial class Graph
{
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
