internal static partial class Checks
{
    private static void Compatibility()
    {
        // A single positional integer is a value. With two, capacity comes first.
        Equal(0, new DefaultDict<int, int>()[0]);
        Equal(100, new DefaultDict<int, int>(100)[0]);
        Equal(0, new DefaultDict<int, int>(capacity: 100)[0]);
        Equal(1, new DefaultDict<int, int>(100, 1)[0]);
        Equal(-1, new DefaultDict<int, int>(100, -1)[0]);
        Equal(-1, new DefaultDict<int, int>(defaultValue: -1, capacity: 100)[0]);
        Equal("none", new DefaultDict<int, string>(2, "none")[0]);
        Equal(3, new DefaultDict<string, int>(StringComparer.OrdinalIgnoreCase, 3)["x"]);
        var counts = new DefaultDict<string, int>(-1, comparer: StringComparer.OrdinalIgnoreCase);
        Equal(-1, counts["key"]);
        counts["KEY"]++;
        Equal(0, counts["key"]);
        Equal(-1, new DefaultDict<string, int>(comparer: StringComparer.Ordinal, defaultValue: -1)["x"]);
        Equal(5, new DefaultDict<int, int>(100, () => 5)[0]);
        Equal(6, new DefaultDict<int, int>(() => 6, capacity: 100)[0]);
        Equal(7, new DefaultDict<int, int>(capacity: 10, defaultFactory: () => 7)[0]);
        Equal(8, new DefaultDict<int, int>(10, defaultFactory: () => 8)[0]);
        Equal(9, new DefaultDict<int, int>(10, comparer: null, defaultFactory: () => 9)[0]);
        Equal(10, new DefaultDict<int, int>(capacity: 10, comparer: null, defaultFactory: () => 10)[0]);
        var lists = new DefaultDict<string, List<int>>(2, StringComparer.OrdinalIgnoreCase, () => new());
        lists["one"].Add(7);
        Equal(7, lists["ONE"][0]);
        Equal(0, lists["two"].Count);
        Throws<ArgumentNullException>(() => new DefaultDict<int, List<int>>());
        Throws<ArgumentNullException>(() => new DefaultDict<int, string>(defaultValue: null!));
        var badFactory = new DefaultDict<int, string>(() => null!);
        Throws<InvalidOperationException>(() => _ = badFactory[0]);
        Equal(0, badFactory.Count);

        var input = Reader("1 2\t-3\r\n+4 /6 7");
        Items(new[] { 1, 2, -3, 4 }, input.NextIntArray(4));
        Throws<FormatException>(() => input.NextInt());
        Equal(7, input.NextInt());
        Throws<ArgumentOutOfRangeException>(() => new UnionFind(1).Leader(-1));
        Throws<ArgumentOutOfRangeException>(() => _ = new Deque<int>()[-1]);
        Throws<ArgumentOutOfRangeException>(() => new FenwickTree(2).Sum(-1, 1));

        // Results must be identical under ICU and invariant globalization.
        string[] words = ["a", "Z", "A"];
        var ranks = new CoordinateCompression<string>(words);
        Items(new[] { 2, 1, 0 }, ranks.Encode(words));
        Equal(3L, SequenceAlgorithms.Inversions(words));
        Equal(1, SequenceAlgorithms.LisIndices(words).Length);
        Items(new[] { "Z", "A" }, SequenceAlgorithms.SlidingMin(words, 2));
        string[] sorted = ["A", "Z", "a"];
        Equal(2, Bounds.LowerBound(sorted, "a"));
        Equal(1, Bounds.UpperBound(sorted, "A"));
        Equal(false, SequenceAlgorithms.NextPermutation(words));
        Items(sorted, words);

        var ignoreCase = StringComparer.OrdinalIgnoreCase;
        Items(new[] { 0, 1, 0 }, new CoordinateCompression<string>(words, ignoreCase).Encode(words));
        Equal(1L, SequenceAlgorithms.Inversions(words, ignoreCase));
        Equal(2, SequenceAlgorithms.LisIndices(words, comparer: ignoreCase).Length);
        Items(new[] { "A", "a" }, SequenceAlgorithms.SlidingMin(words, 2, ignoreCase));
        string[] mixed = ["A", "Z", "b"];
        Equal(true, SequenceAlgorithms.NextPermutation(mixed, ignoreCase));
        Items(new[] { "b", "A", "Z" }, mixed);
        string[] folded = ["A", "a", "Z"];
        Equal(0, Bounds.LowerBound(folded, "a", ignoreCase));
        Equal(2, Bounds.UpperBound(folded, "A", ignoreCase));
        // UTF-16 ordinal comparison distinguishes canonical variants.
        Equal(2, new CoordinateCompression<string>(["\u00e9", "e\u0301"]).Count);
    }
}
