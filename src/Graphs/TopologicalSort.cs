// Requires: GraphCore
namespace Competitive;

public sealed partial class Graph
{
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
}
