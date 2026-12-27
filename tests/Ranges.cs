internal static partial class Checks
{
    private static void DisjointSets()
    {
        var rng = new Random(951);
        for (int n = 0; n <= 64; n++)
        {
            var sets = new UnionFind(n);
            var labels = Enumerable.Range(0, n).ToArray();
            Equal(n, sets.Length);
            Equal(n, sets.GroupCount);
            Throws<ArgumentOutOfRangeException>(() => sets.Leader(n));
            for (int k = 0; k < n * 4; k++)
            {
                int a = rng.Next(n), b = rng.Next(n);
                int x = labels[a], y = labels[b];
                Equal(x == y, sets.Same(a, b));
                Equal(x != y, sets.Merge(a, b));
                for (int i = 0; i < n; i++)
                    if (labels[i] == y) labels[i] = x;
                Equal(labels.Distinct().Count(), sets.GroupCount);
                Equal(labels.Count(t => t == x), sets.Size(b));
                if (k % 10 == 0)
                {
                    var groups = sets.Groups();
                    Equal(sets.GroupCount, groups.Length);
                    Items(Enumerable.Range(0, n), groups.SelectMany(g => g).Order());
                    foreach (var g in groups) Equal(true, g.All(i => labels[i] == labels[g[0]]));
                }
            }
        }
    }

    private static void Ranges()
    {
        var rng = new Random(703);
        for (int n = 0; n <= 70; n++)
        {
            long[] a = Enumerable.Range(0, n).Select(_ => (long)rng.Next(9)).ToArray();
            var seg = new SegmentTree<long>(a, 0, (x, y) => x + y);
            var bit = new FenwickTree(a);
            var prefix = new PrefixSum(a);
            Equal(a.Sum(), prefix.Sum(0, n));
            Equal(a.Sum(), seg.AllProd);
            Throws<ArgumentOutOfRangeException>(() => seg.Get(n));
            Throws<ArgumentOutOfRangeException>(() => bit.Add(-1, 5));
            Throws<ArgumentOutOfRangeException>(() => prefix.Sum(1, 0));
            Throws<ArgumentException>(() => seg.MaxRight(0, x => x < 0));
            Throws<ArgumentException>(() => seg.MinLeft(n, x => x > 0));
            for (int k = 0; k < 200; k++)
            {
                int l = rng.Next(n + 1), r = rng.Next(l, n + 1);
                if (k == 0) Equal(a[l..r].Sum(), prefix.Sum(l, r));
                if (n > 0 && rng.Next(2) == 0)
                {
                    int i = rng.Next(n), value = rng.Next(16);
                    bit.Add(i, value - a[i]);
                    seg[i] = a[i] = value;
                    Equal(a[i], seg[i]);
                }
                long expected = a[l..r].Sum();
                Equal(expected, seg.Prod(l, r));
                Equal(expected, bit.Sum(l, r));
                Equal(a.Sum(), seg.AllProd);
                long limit = rng.Next(n * 9 + 1);
                long sum = 0;
                int right = l, left = r, index = 0;
                while (right < n && (sum += a[right]) <= limit) right++;
                sum = 0;
                while (left > 0 && (sum += a[left - 1]) <= limit) left--;
                sum = 0;
                while (index < n && (sum += a[index]) < limit) index++;
                Equal(right, seg.MaxRight(l, x => x <= limit));
                Equal(left, seg.MinLeft(r, x => x <= limit));
                Equal(index, bit.LowerBound(limit));
            }

            // Assignments and additions do not commute. The update (a,b) represents x -> ax+b.
            var lazy = new LazySegmentTree<long, (long A, long B)>(a, 0, (x, y) => x + y,
                (f, sum, len) => f.A * sum + f.B * len,
                (f, g) => (f.A * g.A, f.A * g.B + f.B));
            Throws<ArgumentOutOfRangeException>(() => lazy.Apply(1, 0, (0, 0)));
            for (int k = 0; k < 250; k++)
            {
                int l = rng.Next(n + 1), r = rng.Next(l, n + 1);
                if (k % 5 == 0) (l, r) = (0, n);
                if (k % 3 == 0)
                    Equal(a[l..r].Sum(), lazy.Prod(l, r));
                else if (n > 0 && k % 7 == 0)
                {
                    int i = rng.Next(n);
                    lazy[i] = a[i] = rng.Next(21);
                }
                else
                {
                    long mul = rng.Next(2), add = rng.Next(-10, 11);
                    lazy.Apply(l, r, (mul, add));
                    for (int i = l; i < r; i++) a[i] = mul * a[i] + add;
                }
                Equal(a.Sum(), lazy.AllProd);
                if (n > 0) Equal(a[k % n], lazy[k % n]);
            }
        }

        var letters = new SegmentTree<string>(["a", "b", "c", "d", "e"], "", (a, b) => a + b);
        for (int i = 0; i <= 5; i++)
        {
            for (int j = i; j <= 5; j++)
            {
                string expected = "abcde"[i..j];
                Equal(expected, letters.Prod(i, j));
                Equal(j, letters.MaxRight(i, s => expected.StartsWith(s, StringComparison.Ordinal)));
                Equal(i, letters.MinLeft(j, s => expected.EndsWith(s, StringComparison.Ordinal)));
            }
        }
        var grid = new long[9, 13];
        for (int i = 0; i < 9; i++)
            for (int j = 0; j < 13; j++) grid[i, j] = rng.Next(-50, 51);
        var sums = new PrefixSum2D(grid);
        for (int k = 0; k < 2000; k++)
        {
            int t = rng.Next(10), b = rng.Next(t, 10), l = rng.Next(14), r = rng.Next(l, 14);
            long expected = 0;
            for (int i = t; i < b; i++)
                for (int j = l; j < r; j++) expected += grid[i, j];
            Equal(expected, sums.Sum(t, l, b, r));
        }
        Equal(0L, new PrefixSum2D(new long[0, 3]).Sum(0, 0, 0, 3));
        Throws<OverflowException>(() => new PrefixSum([long.MaxValue, 1]));
    }
}
