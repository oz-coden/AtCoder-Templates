internal static partial class Checks
{
    private static void Sequences()
    {
        var rng = new Random(901);
        for (int round = 0; round < 600; round++)
        {
            int n = rng.Next(41);
            int[] a = Enumerable.Range(0, n).Select(_ => rng.Next(-5, 6)).ToArray();
            int[] sorted = a.Order().ToArray();
            var ranks = new CoordinateCompression<int>(a);
            Equal(a.Distinct().Count(), ranks.Count);
            Items(a, ranks.Encode(a).Select(i => ranks[i]));
            for (int x = -6; x <= 6; x++)
            {
                Equal(sorted.Count(v => v < x), Bounds.LowerBound(sorted, x));
                Equal(sorted.Count(v => v <= x), Bounds.UpperBound(sorted, x));
            }
            long inversions = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < i; j++)
                    if (a[j] > a[i]) inversions++;
            Equal(inversions, SequenceAlgorithms.Inversions(a));
            foreach (bool strict in new[] { true, false })
            {
                bool Before(int i, int j) => strict ? a[i] < a[j] : a[i] <= a[j];
                int[] dp = Enumerable.Repeat(1, n).ToArray();
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < i; j++)
                        if (Before(j, i)) dp[i] = Math.Max(dp[i], dp[j] + 1);
                int[] lis = SequenceAlgorithms.LisIndices(a, strict);
                Equal(dp.DefaultIfEmpty().Max(), lis.Length);
                for (int i = 1; i < lis.Length; i++)
                    Equal(true, lis[i - 1] < lis[i] && Before(lis[i - 1], lis[i]));
            }
            if (n > 0)
            {
                int width = rng.Next(1, n + 1);
                Items(Enumerable.Range(0, n - width + 1).Select(i => a[i..(i + width)].Min()),
                    SequenceAlgorithms.SlidingMin(a, width));
            }

            string Word(int len) => new(Enumerable.Range(0, len).Select(_ => "abあ"[rng.Next(3)]).ToArray());
            string text = Word(n);
            string pattern = Word(rng.Next(6));
            Items(Enumerable.Range(0, n + 1).Where(i => text.AsSpan(i).StartsWith(pattern)),
                StringAlgorithms.Kmp(text, pattern));
            int[] z = StringAlgorithms.Z(text);
            int[] prefix = StringAlgorithms.PrefixFunction(text);
            for (int i = 0; i < n; i++)
            {
                int len = 0;
                while (i + len < n && text[len] == text[i + len]) len++;
                Equal(len, z[i]);
                int border = i;
                while (!text[..(i + 1)].EndsWith(text[..border], StringComparison.Ordinal)) border--;
                Equal(border, prefix[i]);
            }
        }

        var descending = new CoordinateCompression<int>([5, 1, 5, 3], Comparer<int>.Create((x, y) => y.CompareTo(x)));
        Equal(1, descending.Rank(3));
        Equal(3, descending.UpperBound(1));
        Throws<KeyNotFoundException>(() => descending.Rank(6));
        Items(new[] { 0, 1, 2 }, StringAlgorithms.Kmp("aaaa", "aa"));
        int[] array = [1, 1, 2, 2];
        var permutations = new List<string>();
        do permutations.Add(string.Concat(array));
        while (SequenceAlgorithms.NextPermutation(array));
        Items(new[] { "1122", "1212", "1221", "2112", "2121", "2211" }, permutations);
        Items(new[] { 1, 1, 2, 2 }, array);
        Equal(false, SequenceAlgorithms.NextPermutation(Array.Empty<int>()));
    }
}
