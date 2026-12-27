internal static partial class Checks
{
    private static void Collections()
    {
        var random = new Random(371);
        Throws<ArgumentOutOfRangeException>(() => new Deque<int>(int.MaxValue));
        Throws<ArgumentOutOfRangeException>(() => new FastRingBuffer<int>(0));
        var deque = new Deque<int>(0);
        var list = new List<int>();
        for (int k = 0; k < 15000; k++)
        {
            int op = random.Next(list.Count == 0 ? 2 : 5);
            switch (op)
            {
                case 0: list.Add(k); deque.PushBack(k); break;
                case 1: list.Insert(0, k); deque.PushFront(k); break;
                case 2: Equal(list[0], deque.PopFront()); list.RemoveAt(0); break;
                case 3: Equal(list[^1], deque.PopBack()); list.RemoveAt(list.Count - 1); break;
                case 4: list[^1] = deque[^1] = -k; break;
            }
            Equal(list.Count, deque.Count);
            if (k % 23 == 0) Items(list, deque.ToArray());
        }
        Items(list, deque);
        var enumerator = deque.GetEnumerator();
        deque.Clear();
        Throws<InvalidOperationException>(() => enumerator.MoveNext());
        Equal(false, deque.TryPopBack(out _));
        Throws<InvalidOperationException>(() => deque.PopFront());
        Items(Enumerable.Range(0, 50), new Deque<int>(Enumerable.Range(0, 50)));
        for (int capacity = 1; capacity <= 17; capacity++)
        {
            var ring = new FastRingBuffer<int>(capacity);
            list.Clear();
            for (int i = 0; i < 500; i++)
            {
                bool full = list.Count == capacity;
                if (random.Next(2) == 0)
                {
                    Equal(full, ring.PushBack(i));
                    if (full) list.RemoveAt(0);
                    list.Add(i);
                }
                else
                {
                    Equal(full, ring.PushFront(i));
                    if (full) list.RemoveAt(list.Count - 1);
                    list.Insert(0, i);
                }
                if (random.Next(3) == 0) { Equal(list[0], ring.PopFront()); list.RemoveAt(0); }
                Items(list, ring);
            }
            ring.Clear();
            Equal(false, ring.TryPeekBack(out _));
        }
        var fail = new DefaultDict<int, int>(() => throw new FormatException());
        Throws<FormatException>(() => _ = fail[0]);
        Equal(0, fail.Count);
        var map = new DefaultDict<string, List<int>>(() => new(), comparer: StringComparer.OrdinalIgnoreCase);
        map["a"].Add(2);
        Equal(2, map["A"][0]);
        Equal(0, map["b"].Count);
        Equal(null, map.GetOrDefault("c"));
        Equal(2, map.Count);
        var negatives = new DefaultDict<int, int>(-1);
        Equal(-1, negatives[55]);
        var counts = new Counter<char>("aba");
        Equal(0L, counts['x']);
        Equal(2, counts.Count);
        Equal(3L, counts.Total);
        counts.Add('a', -6);
        counts.Add('b', -2);
        Equal(-4L, counts.MinCount);
        Equal(-1L, counts.MaxCount);
        Items("b", counts.GetAllMostCommon());
        Items("ba", counts.MostCommon().Select(p => p.Key));
        Items("a", counts.ToCountGroups()[-4]);
        counts['x'] = long.MaxValue;
        Throws<OverflowException>(() => counts.Add('x'));
        Equal(long.MaxValue, counts['x']);
        counts['y'] = long.MaxValue;
        Throws<OverflowException>(() => _ = counts.Total);
    }
}
