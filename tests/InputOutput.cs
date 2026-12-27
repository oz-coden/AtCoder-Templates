using System.Globalization;
using System.Text;

internal static partial class Checks
{
    private static FastScanner Reader(string s, int size = 4) =>
        new(new MemoryStream(Encoding.UTF8.GetBytes(s)), size);

    private static void InputOutput()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        // Exercise a comma decimal separator even when the runtime has no named cultures.
        var comma = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        comma.NumberFormat.NumberDecimalSeparator = ",";
        CultureInfo.CurrentCulture = comma;
        try
        {
            for (int size = 1; size <= 17; size++)
            {
                var input = Reader("\uFEFF+1 -2147483648 2147483647 -9223372036854775808 9223372036854775807"
                    + " 2.5e-3 いろは 😀a\r\n\r\n  end\rB\nC", size);
                Equal(true, input.HasNext());
                Equal(true, input.HasNext());
                Equal(true, input.TryNextInt(out int n));
                Equal(1, n);
                Equal(int.MinValue, input.NextInt());
                Equal(int.MaxValue, input.NextInt());
                Equal(long.MinValue, input.NextLong());
                Equal(true, input.TryNextLong(out long max));
                Equal(long.MaxValue, max);
                Equal(true, input.TryNextDouble(out double d));
                Equal(.0025, d);
                Equal(true, input.TryNextStr(out var token));
                Equal("いろは", token);
                Equal(new Rune(0x1F600), input.NextRune());
                Equal('a', input.NextChar());
                Equal("", input.NextLine());
                Equal("", input.NextLine());
                Equal("  end", input.NextLine());
                Equal("B", input.NextLine());
                Equal("C", input.NextLine());
                Equal(false, input.TryNextLine(out _));
                Equal(false, input.TryNextInt(out _));
                Equal(false, input.TryNextLong(out _));
                Equal(false, input.TryNextDouble(out _));
                Equal(false, input.TryNextStr(out _));
                Throws<EndOfStreamException>(() => input.NextLine());
                Throws<EndOfStreamException>(() => input.NextInt());
                Throws<EndOfStreamException>(() => input.NextChar());

                input = Reader("2147483648 -9223372036854775809 2.5xyz nope + 2 3\nab\ncd", size);
                Throws<OverflowException>(() => input.NextInt());
                Throws<OverflowException>(() => input.NextLong());
                Throws<FormatException>(() => input.NextDouble());
                Throws<FormatException>(() => input.TryNextInt(out _));
                Throws<FormatException>(() => input.NextInt());
                Items(new[] { 2, 3 }, input.NextIntArray(2));
                Equal("", input.NextLine());
                Items("abcd", input.NextCharGrid(2, 2).Cast<char>());
            }
            var rng = new Random(789);
            long[] numbers = Enumerable.Range(0, 20000)
                .Select(_ => rng.NextInt64(long.MinValue, long.MaxValue)).ToArray();
            var digits = Reader(string.Join("\t", numbers.Select(x => x.ToString(CultureInfo.InvariantCulture))), 19);
            Items(numbers, digits.NextLongArray(numbers.Length));
            Equal(false, digits.HasNext());
            foreach (int width in new[] { 1, 3, 1024 })
            {
                var mixed = Reader("-2147483649 9223372036854775808 9999999999999999999999999 12a 0 +0009 -0 -", width);
                Throws<OverflowException>(() => mixed.NextInt());
                Throws<OverflowException>(() => mixed.NextLong());
                Throws<OverflowException>(() => mixed.NextLong());
                Throws<FormatException>(() => mixed.NextLong());
                Equal(0, mixed.NextInt());
                Equal(9, mixed.NextInt());
                Equal(0, mixed.NextInt());
                Throws<FormatException>(() => mixed.NextLong());
                Equal(false, mixed.HasNext());
            }
            Throws<FormatException>(() => Reader("😀").NextChar());
            Throws<EndOfStreamException>(() => Reader("1").NextIntArray(2));
            Throws<DecoderFallbackException>(() => new FastScanner(new MemoryStream([0xff])).NextStr());
            string large = new('字', 70001);
            var scanner = Reader(large + "  rest\n-5 7 .5 -1e2 hello world", 32);
            Equal(large, scanner.NextStr());
            Equal("  rest", scanner.NextLine());
            Items(new[] { -5L, 7L }, scanner.NextLongArray(2));
            Items(new[] { .5, -100 }, scanner.NextDoubleArray(2));
            Items(new[] { "hello", "world" }, scanner.NextStrArray(2));

            using var stream = new MemoryStream();
            using (var output = new FastWriter(stream, 128))
            {
                output.WriteLineYesNo(true);
                output.WriteLineYesNo(false, uppercase: true);
                output.WriteJoin(' ', new[] { long.MinValue, long.MaxValue });
                output.WriteJoin("::", new List<double> { 1.5, .25 });
                output.WriteJoin('/', Enumerable.Range(1, 3), false);
                output.WriteLine('!');
                output.WriteJoin(',', new[] { 1, 2 }.AsSpan());
                output.WriteJoin(" ", ReadOnlySpan<int>.Empty);
                output.WriteLine(1.25, 3);
                output.WriteLine(double.MaxValue, 99);
                output.Write(large);
                output.Write("😀");
                Throws<ArgumentOutOfRangeException>(() => output.Write(1.5, 100));
            }
            Equal(true, stream.CanWrite);
            Equal("Yes\nNO\n-9223372036854775808 9223372036854775807\n1.5::0.25\n1/2/3!\n1,2\n\n1.250\n"
                + double.MaxValue.ToString("F99", CultureInfo.InvariantCulture) + "\n" + large + "😀",
                Encoding.UTF8.GetString(stream.ToArray()));

            using var tiny = new MemoryStream();
            var buffered = new FastWriter(tiny, 32);
            var expected = new StringBuilder();
            for (int i = 0; i < 3000; i++)
            {
                buffered.Write(i);
                buffered.Write('\uD83D');
                buffered.Write('\uDE00');
                buffered.Write("あXYZ");
                buffered.WriteLine(ulong.MaxValue);
                expected.Append(i).Append("😀あXYZ18446744073709551615\n");
            }
            buffered.Write((byte)0xC3);
            buffered.Write((byte)0xA9);
            buffered.Dispose();
            buffered.Dispose();
            Throws<ObjectDisposedException>(() => buffered.Write(1));
            Equal(expected.Append('é').ToString(), Encoding.UTF8.GetString(tiny.ToArray()));

            using var sink = new MemoryStream();
            using var immediate = new FastWriter(sink, autoFlush: true);
            immediate.WriteLine(123);
            Equal("123\n", Encoding.UTF8.GetString(sink.ToArray()));
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }
}
