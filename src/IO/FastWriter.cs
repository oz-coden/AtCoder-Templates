namespace Competitive;

/// <summary>Buffered UTF-8 output. Numbers use invariant culture. Dispose leaves the stream open.</summary>
public sealed class FastWriter : IDisposable
{
    private readonly Stream _stream;
    private readonly byte[] _buffer;
    private readonly bool _autoFlush;
    private readonly Encoder _encoder = new UTF8Encoding(false, true).GetEncoder();
    private int _used;
    private bool _pendingSurrogate, _disposed;

    public FastWriter() : this(Console.OpenStandardOutput()) { }

    public FastWriter(Stream stream, int bufferSize = 65536, bool autoFlush = false)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanWrite) throw new ArgumentException("Expected a writable stream.", nameof(stream));
        ArgumentOutOfRangeException.ThrowIfLessThan(bufferSize, 32);
        _stream = stream;
        _buffer = new byte[bufferSize];
        _autoFlush = autoFlush;
    }

    private void Drain()
    {
        if (_used == 0) return;
        _stream.Write(_buffer, 0, _used);
        _used = 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Reserve(int bytes)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_pendingSurrogate) throw new EncoderFallbackException("Incomplete surrogate pair.");
        if (_buffer.Length - _used < bytes) Drain();
    }

    public void Flush()
    {
        Reserve(0);
        Drain();
        _stream.Flush();
    }

    public void Dispose()
    {
        if (_disposed) return;
        Flush();
        _disposed = true;
    }

    public void Write(string? s) => Write(s.AsSpan());

    public void Write(ReadOnlySpan<char> chars)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (chars.IsEmpty) return;
        bool pending = char.IsHighSurrogate(chars[^1]);
        while (!chars.IsEmpty)
        {
            if (_buffer.Length - _used < 4) Drain();
            // Keep the encoder across calls so a surrogate pair may span two writes.
            _encoder.Convert(chars, _buffer.AsSpan(_used), false, out int read, out int written, out _);
            chars = chars[read..];
            _used += written;
        }
        _pendingSurrogate = pending;
        if (_autoFlush && !pending) Flush();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(char c)
    {
        if (c < 128) Write((byte)c);
        else Write([c]);
    }

    public void Write(bool value) => Write(value ? "True" : "False");

    /// <summary>Writes one raw byte. Cast to int to print its numeric value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(byte b)
    {
        Reserve(1);
        _buffer[_used++] = b;
        if (_autoFlush) Flush();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Integer<T>(T value) where T : IUtf8SpanFormattable
    {
        Reserve(20);
        if (!value.TryFormat(_buffer.AsSpan(_used), out int written, default, CultureInfo.InvariantCulture))
            throw new FormatException();
        _used += written;
        if (_autoFlush) Flush();
    }

    private void Number<T>(T value, int decimalPlaces = -1) where T : ISpanFormattable
    {
        if (decimalPlaces is < -1 or > 99) throw new ArgumentOutOfRangeException(nameof(decimalPlaces));
        Span<char> format = stackalloc char[3];
        int length = 0;
        if (decimalPlaces >= 0)
        {
            format[0] = 'F';
            decimalPlaces.TryFormat(format[1..], out length, provider: CultureInfo.InvariantCulture);
            length++;
        }
        Span<char> buffer = stackalloc char[64];
        if (value.TryFormat(buffer, out int written, format[..length], CultureInfo.InvariantCulture))
            Write(buffer[..written]);
        else
            Write(value.ToString(format[..length].ToString(), CultureInfo.InvariantCulture));
    }

    public void Write(int value) => Integer(value);
    public void Write(uint value) => Integer(value);
    public void Write(long value) => Integer(value);
    public void Write(ulong value) => Integer(value);
    public void Write(double value, int decimalPlaces = -1) => Number(value, decimalPlaces);
    public void Write(float value, int decimalPlaces = -1) => Number(value, decimalPlaces);

    public void WriteYesNo(bool value, bool uppercase = false) =>
        Write(uppercase ? (value ? "YES" : "NO") : (value ? "Yes" : "No"));

    public void WriteLine() => Write('\n');
    public void WriteLine(string? s) { Write(s); WriteLine(); }
    public void WriteLine(ReadOnlySpan<char> chars) { Write(chars); WriteLine(); }
    public void WriteLine(char c) { Write(c); WriteLine(); }
    public void WriteLine(bool value) { Write(value); WriteLine(); }
    public void WriteLine(int value) { Write(value); WriteLine(); }
    public void WriteLine(uint value) { Write(value); WriteLine(); }
    public void WriteLine(long value) { Write(value); WriteLine(); }
    public void WriteLine(ulong value) { Write(value); WriteLine(); }
    public void WriteLine(double value, int decimalPlaces = -1) { Write(value, decimalPlaces); WriteLine(); }
    public void WriteLine(float value, int decimalPlaces = -1) { Write(value, decimalPlaces); WriteLine(); }
    public void WriteLineYesNo(bool value, bool uppercase = false) { WriteYesNo(value, uppercase); WriteLine(); }

    private void Element<T>(T value)
    {
        switch (value)
        {
            case int i: Write(i); break;
            case long l: Write(l); break;
            case double d: Write(d); break;
            case float f: Write(f); break;
            case uint u: Write(u); break;
            case ulong ul: Write(ul); break;
            case char c: Write(c); break;
            case IFormattable formattable: Write(formattable.ToString(null, CultureInfo.InvariantCulture)); break;
            default: Write(value?.ToString()); break;
        }
    }

    public void WriteJoin<T>(ReadOnlySpan<char> separator, ReadOnlySpan<T> values, bool writeLine = true)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (i != 0) Write(separator);
            Element(values[i]);
        }
        if (writeLine) WriteLine();
    }

    public void WriteJoin<T>(ReadOnlySpan<char> separator, IEnumerable<T> values, bool writeLine = true)
    {
        ArgumentNullException.ThrowIfNull(values);
        bool first = true;
        foreach (var value in values)
        {
            if (!first) Write(separator);
            first = false;
            Element(value);
        }
        if (writeLine) WriteLine();
    }

    public void WriteJoin<T>(ReadOnlySpan<char> separator, Span<T> values, bool writeLine = true) =>
        WriteJoin<T>(separator, (ReadOnlySpan<T>)values, writeLine);
    public void WriteJoin<T>(ReadOnlySpan<char> separator, T[] values, bool writeLine = true) =>
        WriteJoin<T>(separator, values.AsSpan(), writeLine);
    public void WriteJoin<T>(ReadOnlySpan<char> separator, List<T> values, bool writeLine = true) =>
        WriteJoin<T>(separator, CollectionsMarshal.AsSpan(values), writeLine);
    public void WriteJoin<T>(char separator, ReadOnlySpan<T> values, bool writeLine = true) =>
        WriteJoin<T>([separator], values, writeLine);
    public void WriteJoin<T>(char separator, Span<T> values, bool writeLine = true) =>
        WriteJoin<T>([separator], values, writeLine);
    public void WriteJoin<T>(char separator, T[] values, bool writeLine = true) =>
        WriteJoin<T>([separator], values, writeLine);
    public void WriteJoin<T>(char separator, List<T> values, bool writeLine = true) =>
        WriteJoin<T>([separator], values, writeLine);
    public void WriteJoin<T>(char separator, IEnumerable<T> values, bool writeLine = true) =>
        WriteJoin<T>([separator], values, writeLine);
}
