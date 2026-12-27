internal static partial class Checks
{
    private static void Graphs()
    {
        var rng = new Random(474);
        for (int round = 0; round < 200; round++)
        {
            const int inf = 1000000;
            int n = rng.Next(1, 14);
            bool binary = round % 2 == 0;
            var graph = new Graph(n);
            var distance = new int[n, n];
            var hops = new int[n, n];
            var edges = new List<(int U, int V, int Cost)>();
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    hops[i, j] = distance[i, j] = i == j ? 0 : inf;
                    if (rng.Next(5) != 0 || (round % 3 == 0 && i >= j)) continue;
                    int cost = rng.Next(binary ? 2 : 50);
                    graph.AddDirected(i, j, cost);
                    edges.Add((i, j, cost));
                    hops[i, j] = Math.Min(hops[i, j], 1);
                    distance[i, j] = Math.Min(distance[i, j], cost);
                }
            }
            for (int k = 0; k < n; k++)
            for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                distance[i, j] = Math.Min(distance[i, j], distance[i, k] + distance[k, j]);
                hops[i, j] = Math.Min(hops[i, j], hops[i, k] + hops[k, j]);
            }

            int[] ids = graph.StronglyConnectedComponents();
            foreach (var (u, v, _) in edges) Equal(true, ids[u] <= ids[v]);
            Equal(edges.All(e => hops[e.V, e.U] == inf), graph.TryTopologicalSort(out int[] order));
            if (order.Length > 0)
            {
                Items(Enumerable.Range(0, n), order.Order());
                foreach (var (u, v, _) in edges) Equal(true, Array.IndexOf(order, u) < Array.IndexOf(order, v));
            }
            for (int i = 0; i < n; i++)
            {
                long[] d = graph.Dijkstra(i, out int[] previous);
                int[] bfs = graph.Bfs(i);
                int[] multi = graph.Bfs(0, i, 0);
                if (binary) Items(d, graph.ZeroOneBfs(i).Select(x => (long)x));
                for (int j = 0; j < n; j++)
                {
                    Equal(distance[i, j] == inf ? -1L : distance[i, j], d[j]);
                    Equal(hops[i, j] == inf ? -1 : hops[i, j], bfs[j]);
                    int best = Math.Min(hops[i, j], hops[0, j]);
                    Equal(best == inf ? -1 : best, multi[j]);
                    Equal(hops[i, j] < inf && hops[j, i] < inf, ids[i] == ids[j]);
                    if (j == i || d[j] < 0) Equal(-1, previous[j]);
                    else Equal(true, edges.Any(e => e.U == previous[j] && e.V == j && d[e.U] + e.Cost == d[j]));
                }
            }
        }
        var large = new Graph(3);
        large.AddUndirected(0, 1, long.MaxValue);
        large.AddDirected(1, 2, 1);
        Throws<OverflowException>(() => large.Dijkstra(0));
        large.AddDirected(0, 2, 9);
        Items(new long[] { 0, long.MaxValue, 9 }, large.Dijkstra(0));
        Throws<InvalidOperationException>(() => large.ZeroOneBfs(0));
        large.AddDirected(0, 2, -1);
        Throws<InvalidOperationException>(() => large.Dijkstra(0));

        // Prim's algorithm gives an independent reference for disconnected and negative-cost inputs.
        for (int test = 0; test < 100; test++)
        {
            int n = rng.Next(1, 15);
            var edges = new List<(int U, int V, long Cost)>();
            for (int i = 0; i < n; i++)
                for (int j = i; j < n; j++)
                    if (rng.Next(3) == 0) edges.Add((i, j, rng.Next(-30, 31)));
            var used = new bool[n];
            long sum = 0;
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (used[i]) continue;
                used[i] = true;
                while (true)
                {
                    var crossing = edges.Where(e => used[e.U] != used[e.V]).ToArray();
                    if (crossing.Length == 0) break;
                    var (u, v, cost) = crossing.MinBy(e => e.Cost);
                    used[u] = used[v] = true;
                    sum += cost;
                    count++;
                }
            }
            var forest = Kruskal.MinimumSpanningForest(n, edges);
            Equal(sum, forest.Cost);
            Equal(count, forest.Edges.Length);
        }
        Throws<ArgumentException>(() => new LcaTree(3, [(0, 1), (1, 0)]));
        for (int n = 1; n < 70; n++)
        {
            var parent = new int[n];
            var edges = new List<(int, int)>();
            int root = n - 1;
            for (int i = 0; i < root; i++) edges.Add((i, parent[i] = rng.Next(i + 1, n)));
            var tree = new LcaTree(n, edges, root);
            for (int k = 0; k < n; k++)
            {
                int a = rng.Next(n), b = rng.Next(n);
                var path = new List<int>();
                for (int v = a; v != root; v = parent[v]) path.Add(v);
                path.Add(root);
                int common = b, up = 0;
                while (!path.Contains(common)) { common = parent[common]; up++; }
                Equal(common, tree.Lca(a, b));
                Equal(up + path.IndexOf(common), tree.Distance(a, b));
                Equal(root, tree.Ancestor(a, path.Count - 1));
                Equal(-1, tree.Ancestor(a, path.Count));
            }
        }

        const int size = 100000;
        var chain = new Graph(size);
        for (int i = 1; i < size; i++) chain.AddDirected(i - 1, i);
        Equal(size - 1, chain.StronglyConnectedComponents()[^1]);
        var pathTree = new LcaTree(size, Enumerable.Range(1, size - 1).Select(i => (i - 1, i)));
        Equal(size - 1, pathTree.Distance(0, size - 1));
    }
}
