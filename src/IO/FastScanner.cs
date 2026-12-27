namespace Competitive;

/// <summary>Buffered UTF-8 input for batch problems. Whitespace is U+0000 through U+0020.</summary>
public sealed class FastScanner
{
    private readonly StreamReader _reader;
    private readonly char[] _buffer;
    private int _pos, _end;
    private ArrayBufferWriter<char>? _scratch;

    public FastScanner() : this(Console.OpenStandardInput()) { }

    public FastScanner(Stream stream, int bufferSize = 16384)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bufferSize);
        _reader = new StreamReader(stream, new UTF8Encoding(true, true), false, bufferSize, leaveOpen: true);
        _buffer = new char[bufferSize];
    }

    private int Peek()
    {
        if (_pos == _end)
        {
            _pos = 0;
            _end = _reader.Read(_buffer);
            if (_end == 0) return -1;
        }
        return _buffer[_pos];
    }

    /// <summary>Skips leading whitespace but leaves the first character of the next token unread.</summary>
    public bool HasNext()
    {
        int c;
        while ((c = Peek()) is >= 0 and <= ' ') _pos++;
        return c >= 0;
    }

    // A token normally lives in the input buffer. Copy only when it crosses a refill.
    private ReadOnlySpan<char> ReadPart(bool line)
    {
        _scratch?.ResetWrittenCount();
        while (Peek() >= 0)
        {
            var rest = _buffer.AsSpan(_pos, _end - _pos);
            int n = line ? rest.IndexOfAny('\r', '\n') : rest.IndexOfAnyInRange('\0', ' ');
            if (n >= 0)
            {
                _pos += n;
                if (_scratch is null || _scratch.WrittenCount == 0) return rest[..n];
                _scratch.Write(rest[..n]);
                break;
            }
            (_scratch ??= new()).Write(rest);
            _pos = _end;
        }
        return _scratch is null ? default : _scratch.WrittenSpan;
    }

    private ReadOnlySpan<char> Token() => HasNext() ? ReadPart(false) : throw new EndOfStreamException();

    public int NextInt() => checked((int)NextLong());

    public long NextLong()
    {
        if (!HasNext()) throw new EndOfStreamException();
        char first = _buffer[_pos];
        bool negative = first == '-';
        if (negative || first == '+') _pos++;
        if (Peek() is < '0' or > '9') throw BadInteger();

        // Accumulating a negative value also represents Int64.MinValue.
        long value = 0;
        do
        {
            var block = _buffer.AsSpan(_pos, _end - _pos);
            for (int i = 0; i < block.Length; i++)
            {
                int digit = block[i] - '0';
                if (digit is < 0 or > 9)
                {
                    _pos += i;
                    if (block[i] > ' ') throw BadInteger();
                    return negative ? value : checked(-value);
                }
                if (value < long.MinValue / 10 || (value == long.MinValue / 10 && digit > 8))
                {
                    _pos += i;
                    ReadPart(false);
                    throw new OverflowException();
                }
                value = value * 10 - digit;
            }
            _pos = _end;
        } while (Peek() >= 0);
        return negative ? value : checked(-value);
    }

    private FormatException BadInteger()
    {
        ReadPart(false);
        return new FormatException("Expected a signed decimal integer.");
    }

    public double NextDouble() => double.Parse(Token(), NumberStyles.Float, CultureInfo.InvariantCulture);
    public string NextStr() => Token().ToString();

    /// <summary>TryNext methods return false only at EOF. Malformed tokens are consumed and throw.</summary>
    public bool TryNextInt(out int value)
    {
        if (!HasNext()) { value = default; return false; }
        value = NextInt();
        return true;
    }

    public bool TryNextLong(out long value)
    {
        if (!HasNext()) { value = default; return false; }
        value = NextLong();
        return true;
    }

    public bool TryNextDouble(out double value)
    {
        if (!HasNext()) { value = default; return false; }
        value = NextDouble();
        return true;
    }

    public bool TryNextStr([NotNullWhen(true)] out string? value)
    {
        value = HasNext() ? NextStr() : null;
        return value is not null;
    }

    public Rune NextRune()
    {
        if (!HasNext()) throw new EndOfStreamException();
        char first = _buffer[_pos++];
        if (!char.IsHighSurrogate(first)) return new Rune(first);
        if (Peek() < 0) throw new EndOfStreamException();
        return new Rune(first, _buffer[_pos++]);
    }

    public char NextChar()
    {
        Rune rune = NextRune();
        if (!rune.IsBmp) throw new FormatException("Use NextRune for characters outside the BMP.");
        return (char)rune.Value;
    }

    /// <summary>Reads the rest of this line, preserving spaces and empty lines. Consumes CR, LF or CRLF.</summary>
    public bool TryNextLine([NotNullWhen(true)] out string? value)
    {
        if (Peek() < 0) { value = null; return false; }
        value = ReadPart(true).ToString();
        if (_pos < _end && _buffer[_pos++] == '\r' && Peek() == '\n') _pos++;
        return true;
    }

    public string NextLine() => TryNextLine(out var value) ? value : throw new EndOfStreamException();

    public T[] ReadArray<T>(int n, Func<FastScanner, T> read)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        ArgumentNullException.ThrowIfNull(read);
        var values = new T[n];
        for (int i = 0; i < n; i++) values[i] = read(this);
        return values;
    }

    public int[] NextIntArray(int n) => ReadArray(n, static s => s.NextInt());
    public long[] NextLongArray(int n) => ReadArray(n, static s => s.NextLong());
    public double[] NextDoubleArray(int n) => ReadArray(n, static s => s.NextDouble());
    public string[] NextStrArray(int n) => ReadArray(n, static s => s.NextStr());

    public char[,] NextCharGrid(int h, int w)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(h);
        ArgumentOutOfRangeException.ThrowIfNegative(w);
        var grid = new char[h, w];
        for (int i = 0; i < h; i++)
            for (int j = 0; j < w; j++)
                grid[i, j] = NextChar();
        return grid;
    }
}
