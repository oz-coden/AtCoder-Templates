using System;
using System.IO;
using System.IO.Enumeration;
using System.Buffers;
using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Linq;
using System.Xml;
using System.Xml.Schema;
using System.ComponentModel.DataAnnotations;

class Program
{
    static void Main()
    {
        var runtimeTimer = Stopwatch.StartNew(); // To get elapsed time, Use "runtimeTimer.ElapsedMilliseconds".
        var fsc = new FastScanner();
        using var fwr = new FastWriter();

        /* Solution Area Start */
        /*
            問題文
        */
        // var sieve = new PrimeSieve(100000); // For multi-timed prime-related math function
        // var combination = new ModCombination(100000); // For multi-timed advanced math function / combination funtion
        int n = fsc.NextInt();



        fwr.WriteLine();
        /* Solution Area Finish */

        fwr.Flush();
    }
}

#region FastScanner
/// <summary>
/// 競技プログラミング向けに最適化した高速入力スキャナークラス。
/// </summary>
/// <remarks>
/// <para>
/// <b>【主な特徴・最適化】</b><br/>
/// 1. <b>大容量バッファ (64KB):</b> <see cref="Console.OpenStandardInput(int)"/> からまとめて読み出すことで I/O システムコールのオーバーヘッドを低減。<br/>
/// 2. <b>ゼロアロケーション指向:</b> <see cref="NextChar"/> やバッファ内切り出しによる <see cref="NextStr"/> により、GC（ガベージコレクション）による TLE / 実行遅延を防ぎます。<br/>
/// 3. <b>堅牢な数値パース:</b> <see cref="int.MinValue"/> / <see cref="long.MinValue"/> の境界値オーバーフロー対策、正負符号 (<c>+</c>, <c>-</c>) 対応。<br/>
/// 4. <b>正確な浮動小数点:</b> 指数表記（<c>1e-9</c> 等）や累積誤差のない高精度な <see cref="NextDouble"/>。<br/>
/// 5. <b>行・文字・EOF対応:</b> <see cref="NextLine"/>, <see cref="NextChar"/>, <see cref="HasNext"/> を完備。<br/>
/// </para>
/// <para>
/// <b>【注意（インタラクティブ問題）】</b><br/>
/// 本クラスはストリームを先読みしてバッファリングするため、ジャッジとリアルタイムに対話するインタラクティブ問題ではハング（TLE）する恐れがあります。
/// インタラクティブ問題では <see cref="Console.ReadLine()"/> と <see cref="Console.Out.Flush()"/> を使用してください。
/// </para>
/// </remarks>
public class FastScanner
{
    private readonly Stream _stream;
    private readonly byte[] _buffer = new byte[65536];
    private readonly MemoryStream _byteMs = new MemoryStream();
    private int _head;
    private int _tail;

    /// <summary>
    /// 標準入力 (<see cref="Console.OpenStandardInput(int)"/>) を対象とする新しいインスタンスを初期化します。
    /// </summary>
    public FastScanner() : this(Console.OpenStandardInput(65536)) { }

    /// <summary>
    /// 指定された <see cref="Stream"/> を対象とする新しいインスタンスを初期化します（テスト時やファイル読み込み時に利用）。
    /// </summary>
    /// <param name="stream">読み込み元のストリーム</param>
    public FastScanner(Stream stream)
    {
        _stream = stream;
    }

    /// <summary>
    /// 内部バッファから 1 バイトを読み込みます。バッファが空になった場合はストリームから再充填します。
    /// </summary>
    /// <returns>読み込んだバイト値。ストリーム終端（EOF）の場合は 0 を返します。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private byte ReadByte()
    {
        if (_head >= _tail)
        {
            _head = 0;
            _tail = _stream.Read(_buffer, 0, _buffer.Length);
            if (_tail <= 0) return 0;
        }
        return _buffer[_head++];
    }

    /// <summary>
    /// 次に読み込み可能な非空白トークン（文字・数値など）が存在するか（EOFでないか）を判定します。
    /// </summary>
    /// <remarks>
    /// 入力末尾の空白文字をスキップし、有効なデータが残っているかを確認します。判定のために先読みしたバイトは内部で復元されます。
    /// 複数テストケースや入力終了（EOF）まで処理を続ける問題で使用します。
    /// </remarks>
    /// <returns>次に読めるトークンが存在する場合は <c>true</c>、ストリーム終端に達した場合は <c>false</c>。</returns>
    public bool HasNext()
    {
        while (_head < _tail && _buffer[_head] <= ' ') _head++;
        if (_head < _tail) return true;

        byte b;
        while ((b = ReadByte()) <= ' ' && b != 0) { }
        if (b == 0) return false;

        _head--; // 先読みした 1 文字をバッファに戻す
        return true;
    }

    /// <summary>
    /// 先行する空白文字（スペース・改行・タブ等）をスキップし、最初に見つかった 1 文字を読み込みます。
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>【推奨用途】</b><br/>
    /// グリッド探索（<c>'.'</c> や <c>'#'</c>）や 1 文字クエリ（<c>'L'</c>, <c>'R'</c>, <c>'+'</c> 等）の読み込みに最適です。<br/>
    /// <see cref="NextStr"/> のように <see cref="string"/> インスタンスをヒープに生成しないため、
    /// $1000 \times 1000$ などの大量のグリッドでも GC 負荷ゼロで最速動作します。
    /// </para>
    /// </remarks>
    /// <returns>読み込んだ文字 (<see cref="char"/>)。EOF の場合は <c>'\0'</c> を返します。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public char NextChar()
    {
        var b = ReadByte();
        while (b <= ' ' && b != 0) b = ReadByte();
        if (b == 0) return '\0';
        if (b < 128) return (char)b;

        // UTF-8 マルチバイト文字のデコード
        Span<byte> bytes = stackalloc byte[4];
        bytes[0] = b;
        int len = 1;
        if ((b & 0xE0) == 0xC0) len = 2;
        else if ((b & 0xF0) == 0xE0) len = 3;
        else if ((b & 0xF8) == 0xF0) len = 4;

        for (int i = 1; i < len; i++)
        {
            byte nb = ReadByte();
            if (nb == 0) break;
            bytes[i] = nb;
        }
        Span<char> chars = stackalloc char[2];
        int charCount = Encoding.UTF8.GetChars(bytes.Slice(0, len), chars);
        return charCount > 0 ? chars[0] : '\0';
    }

    /// <summary>
    /// 空白区切りの次のトークンを 32bit 符号付き整数 (<see cref="int"/>) として読み込みます。
    /// </summary>
    /// <remarks>
    /// 正負符号 (<c>+</c>, <c>-</c>) に対応しており、<see cref="int.MinValue"/> (<c>-2147483648</c>) もオーバーフローなく安全に読み込めます。
    /// 数値直後の文字はバッファに戻されるため、後続の読み込みで欠落しません。
    /// </remarks>
    /// <returns>読み込んだ整数値。EOF の場合は 0 を返します。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int NextInt()
    {
        var b = ReadByte();
        while (b <= ' ' && b != 0) b = ReadByte();
        if (b == 0) return 0;

        var negative = false;
        if (b == '-')
        {
            negative = true;
            b = ReadByte();
        }
        else if (b == '+')
        {
            b = ReadByte();
        }

        var res = 0;
        while ((uint)(b - '0') <= 9)
        {
            // 負数として減算蓄積することで int.MinValue のオーバーフローを防止
            res = unchecked(res * 10 - (b - '0'));
            b = ReadByte();
        }
        if (b != 0) _head--; // 読んだ非数字文字をバッファに戻す

        return negative ? res : -res;
    }

    /// <summary>
    /// 空白区切りの次のトークンを 64bit 符号付き整数 (<see cref="long"/>) として読み込みます。
    /// </summary>
    /// <remarks>
    /// 正負符号 (<c>+</c>, <c>-</c>) に対応しており、<see cref="long.MinValue"/> (<c>-9223372036854775808</c>) もオーバーフローなく安全に読み込めます。
    /// 数値直後の文字はバッファに戻されるため、後続の読み込みで欠落しません。
    /// </remarks>
    /// <returns>読み込んだ整数値。EOF の場合は 0 を返します。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public long NextLong()
    {
        var b = ReadByte();
        while (b <= ' ' && b != 0) b = ReadByte();
        if (b == 0) return 0;

        var negative = false;
        if (b == '-')
        {
            negative = true;
            b = ReadByte();
        }
        else if (b == '+')
        {
            b = ReadByte();
        }

        var res = 0L;
        while ((uint)(b - '0') <= 9)
        {
            // 負数として減算蓄積することで long.MinValue のオーバーフローを防止
            res = unchecked(res * 10 - (b - '0'));
            b = ReadByte();
        }
        if (b != 0) _head--; // 読んだ非数字文字をバッファに戻す

        return negative ? res : -res;
    }

    /// <summary>
    /// 空白区切りの次のトークンを倍精度浮動小数点数 (<see cref="double"/>) として読み込みます。
    /// </summary>
    /// <remarks>
    /// <see cref="Utf8Parser"/> によるゼロアロケーションパースを行い、GC プレッシャーを排除します。
    /// 指数表記（例: <c>1e-9</c>, <c>2.5e+4</c>）にも正確に対応します。
    /// </remarks>
    /// <returns>読み込んだ浮動小数点数値。EOF の場合は 0.0 を返します。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double NextDouble()
    {
        var b = ReadByte();
        while (b <= ' ' && b != 0) b = ReadByte();
        if (b == 0) return 0.0;

        var start = _head - 1;
        while (_head < _tail && _buffer[_head] > ' ')
        {
            _head++;
        }

        if (_head < _tail)
        {
            ReadOnlySpan<byte> span = _buffer.AsSpan(start, _head - start);
            _head++; // 区切りの空白を消費
            if (Utf8Parser.TryParse(span, out double val, out _))
            {
                return val;
            }
            return double.Parse(Encoding.UTF8.GetString(span), CultureInfo.InvariantCulture);
        }

        // バッファ境界を跨ぐ場合
        _byteMs.SetLength(0);
        _byteMs.Write(_buffer, start, _tail - start);
        b = ReadByte();
        while (b > ' ')
        {
            _byteMs.WriteByte(b);
            b = ReadByte();
        }

        ReadOnlySpan<byte> crossSpan = _byteMs.GetBuffer().AsSpan(0, (int)_byteMs.Length);
        if (Utf8Parser.TryParse(crossSpan, out double crossVal, out _))
        {
            return crossVal;
        }
        return double.Parse(Encoding.UTF8.GetString(crossSpan), CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 空白区切りの次の単語（文字列）を読み込みます。
    /// </summary>
    /// <remarks>
    /// バッファ内に収まる文字列は <see cref="Encoding.UTF8"/> により高速に切り出されます。
    /// バッファ境界を跨ぐ場合も UTF-8 バイト列を正確にデコードし、文字化けを防ぎます。
    /// </remarks>
    /// <returns>読み込んだ文字列。EOF の場合は空文字列 (<c>""</c>) を返します。</returns>
    public string NextStr()
    {
        var b = ReadByte();
        while (b <= ' ' && b != 0) b = ReadByte();
        if (b == 0) return string.Empty;

        var start = _head - 1;
        while (_head < _tail && _buffer[_head] > ' ')
        {
            _head++;
        }

        // バッファ内に文字列が収まっている場合（大半のケース）
        if (_head < _tail)
        {
            var str = Encoding.UTF8.GetString(_buffer, start, _head - start);
            _head++; // 区切りの空白文字を消費
            return str;
        }

        // バッファ境界を跨ぐ場合、または EOF に到達した場合
        _byteMs.SetLength(0);
        _byteMs.Write(_buffer, start, _tail - start);
        b = ReadByte();
        while (b > ' ')
        {
            _byteMs.WriteByte(b);
            b = ReadByte();
        }
        return Encoding.UTF8.GetString(_byteMs.GetBuffer(), 0, (int)_byteMs.Length);
    }

    /// <summary>
    /// 次の改行までの 1 行を読み込みます（スペースを含む行に対応）。
    /// </summary>
    /// <remarks>
    /// 直前の入力で残った改行文字（<c>\r</c>, <c>\n</c>）は自動的にスキップされ、次の行の内容を読み込みます。
    /// Windows (CRLF) および Linux (LF) の両方の改行コードに対応し、マルチバイト文字も正確にデコードします。
    /// </remarks>
    /// <returns>改行文字を除いた 1 行の文字列。EOF の場合は空文字列 (<c>""</c>) を返します。</returns>
    public string NextLine()
    {
        var b = ReadByte();
        while (b != 0 && (b == '\r' || b == '\n')) b = ReadByte();
        if (b == 0) return string.Empty;

        var start = _head - 1;
        while (_head < _tail && _buffer[_head] != '\r' && _buffer[_head] != '\n')
        {
            _head++;
        }

        if (_head < _tail)
        {
            var str = Encoding.UTF8.GetString(_buffer, start, _head - start);
            if (_buffer[_head] == '\r')
            {
                _head++;
                if (_head < _tail && _buffer[_head] == '\n') _head++;
            }
            else if (_buffer[_head] == '\n')
            {
                _head++;
            }
            return str;
        }

        _byteMs.SetLength(0);
        _byteMs.Write(_buffer, start, _tail - start);
        b = ReadByte();
        while (b != 0 && b != '\r' && b != '\n')
        {
            _byteMs.WriteByte(b);
            b = ReadByte();
        }
        if (b == '\r')
        {
            if (_head < _tail && _buffer[_head] == '\n')
            {
                _head++;
            }
            else
            {
                var next = ReadByte();
                if (next != '\n' && next != 0) _head--;
            }
        }
        return Encoding.UTF8.GetString(_byteMs.GetBuffer(), 0, (int)_byteMs.Length);
    }

    /// <summary>
    /// 要素数 <paramref name="n"/> 個の <see cref="int"/> 配列を一括で読み込みます。
    /// </summary>
    /// <param name="n">配列の要素数</param>
    /// <returns>読み込んだ整数の配列</returns>
    public int[] NextIntArray(int n)
    {
        var a = new int[n];
        for (var i = 0; i < n; i++) a[i] = NextInt();
        return a;
    }

    /// <summary>
    /// 要素数 <paramref name="n"/> 個の <see cref="long"/> 配列を一括で読み込みます。
    /// </summary>
    /// <param name="n">配列の要素数</param>
    /// <returns>読み込んだ 64bit 整数の配列</returns>
    public long[] NextLongArray(int n)
    {
        var a = new long[n];
        for (var i = 0; i < n; i++) a[i] = NextLong();
        return a;
    }

    /// <summary>
    /// 要素数 <paramref name="n"/> 個の <see cref="double"/> 配列を一括で読み込みます。
    /// </summary>
    /// <param name="n">配列の要素数</param>
    /// <returns>読み込んだ浮動小数点数の配列</returns>
    public double[] NextDoubleArray(int n)
    {
        var a = new double[n];
        for (var i = 0; i < n; i++) a[i] = NextDouble();
        return a;
    }

    /// <summary>
    /// 要素数 <paramref name="n"/> 個の <see cref="string"/> 配列を一括で読み込みます。
    /// </summary>
    /// <param name="n">配列の要素数</param>
    /// <returns>読み込んだ文字列の配列</returns>
    public string[] NextStrArray(int n)
    {
        var a = new string[n];
        for (var i = 0; i < n; i++) a[i] = NextStr();
        return a;
    }

    /// <summary>
    /// $H \times W$ の文字グリッド（迷路や盤面など）を 2 次元配列として一括で読み込みます。
    /// </summary>
    /// <param name="h">行数 (Height)</param>
    /// <param name="w">列数 (Width)</param>
    /// <returns>読み込んだ $H \times W$ の char 2次元配列</returns>
    public char[,] NextCharGrid(int h, int w)
    {
        var grid = new char[h, w];
        for (var i = 0; i < h; i++)
        {
            for (var j = 0; j < w; j++)
            {
                grid[i, j] = NextChar();
            }
        }
        return grid;
    }
}
#endregion
#region FastWriter
/// <summary>
/// 競技プログラミング（AtCoder等）向けに最適化された超高速出力クラスです。
/// <para>
/// 内部の byte 配列バッファに UTF-8 形式で直接書き込みを行うため、
/// 文字列オブジェクトのアロケーション（GC 発生）を最小限に抑え、
/// 標準の <see cref="Console.WriteLine"/> や <see cref="StreamWriter"/> よりも高速に動作します。
/// </para>
/// </summary>
/// <remarks>
/// <para>【特徴と最適化ポイント】</para>
/// <list type="bullet">
///   <item>
///     <description><b>ゼロアロケーション整数出力:</b> <see cref="Utf8Formatter"/> を利用し、<see cref="long"/> や <see cref="int"/> を文字列化せずに直接 UTF-8 バイト列へ変換します。</description>
///   </item>
///   <item>
///     <description><b>高精度・高速浮動小数点出力:</b> <see cref="double"/> の桁数指定出力にも対応し、手動計算による丸め誤差や桁ズレを防ぎます。</description>
///   </item>
///   <item>
///     <description><b>UTF-8 対応:</b> ASCII だけでなく、日本語等のマルチバイト文字も正しく出力できます。</description>
///   </item>
///   <item>
///     <description><b>一括バッファ境界チェック:</b> 事前書き込み容量確保（<c>EnsureCapacity</c>）により、1バイトごとのフラッシュ判定オーバーヘッドを削減しています。</description>
///   </item>
/// </list>
/// <para>【注意点】</para>
/// <list type="bullet">
///   <item>
///     <description>バッファリングされているため、プログラム終了時に必ず <see cref="Dispose"/>（<c>using</c> 構文）または <see cref="Flush"/> を呼び出してください。</description>
///   </item>
///   <item>
///     <description>インタラクティブ問題では、出力を即座にジャッジへ届ける必要があるため、<c>autoFlush: true</c> を指定するか毎回 <see cref="Flush"/> を呼んでください。</description>
///   </item>
/// </list>
/// </remarks>
/// <example>
/// 基本的な使用例:
/// <code>
/// using var writer = new FastWriter();
/// int n = 5;
/// writer.WriteLine(n);
/// int[] a = [1, 2, 3, 4, 5];
/// writer.WriteJoin(' ', a); // 1 2 3 4 5
/// writer.WriteLineYesNo(true); // Yes
/// </code>
/// </example>
public class FastWriter : IDisposable
{
    private readonly Stream _stream;
    private readonly byte[] _buffer;
    private int _tail;
    private readonly bool _autoFlush;

    /// <summary>
    /// 標準出力（<see cref="Console.OpenStandardOutput()"/>）を対象とする <see cref="FastWriter"/> の新しいインスタンスを初期化します。
    /// バッファサイズはデフォルトで 64KB (65,536 バイト) です。
    /// </summary>
    /// <example>
    /// <code>
    /// using var writer = new FastWriter();
    /// writer.WriteLine("Hello, World!");
    /// </code>
    /// </example>
    public FastWriter() : this(Console.OpenStandardOutput(), 65536, false) { }

    /// <summary>
    /// 指定したストリームとバッファ設定で <see cref="FastWriter"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="stream">出力先のストリーム。</param>
    /// <param name="bufferSize">内部バッファのサイズ（バイト単位）。デフォルトは 65,536 バイト (64KB)。</param>
    /// <param name="autoFlush">書き込みごとに自動で <see cref="Flush"/> を行うかどうか。インタラクティブ問題などで true に設定します。</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> が null の場合にスローされます。</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="bufferSize"/> が 256 未満の場合にスローされます。</exception>
    /// <example>
    /// <code>
    /// // インタラクティブ問題用
    /// using var writer = new FastWriter(Console.OpenStandardOutput(), autoFlush: true);
    /// 
    /// // テスト用（MemoryStream）
    /// using var ms = new MemoryStream();
    /// using var writer2 = new FastWriter(ms);
    /// </code>
    /// </example>
    public FastWriter(Stream stream, int bufferSize = 65536, bool autoFlush = false)
    {
        _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        if (bufferSize < 256) throw new ArgumentOutOfRangeException(nameof(bufferSize), "Buffer size must be at least 256 bytes.");
        _buffer = new byte[bufferSize];
        _autoFlush = autoFlush;
    }

    /// <summary>
    /// 内部バッファに蓄積されたすべてのデータをストリームへフラッシュ（同期出力）し、バッファをクリアします。
    /// </summary>
    /// <example>
    /// <code>
    /// writer.Write("Part 1");
    /// writer.Flush(); // 即座に出力ストリームへ書き込み
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Flush()
    {
        if (_tail > 0)
        {
            _stream.Write(_buffer, 0, _tail);
            _tail = 0;
        }
    }

    /// <summary>
    /// 指定されたバイト数を書き込めるだけのバッファ容量があるかを検証し、不足している場合はバッファをフラッシュします。
    /// </summary>
    /// <param name="requiredBytes">書き込みに必要なバイト数。</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void EnsureCapacity(int requiredBytes)
    {
        if (_tail + requiredBytes > _buffer.Length)
        {
            Flush();
        }
    }

    /// <summary>
    /// 1バイトの生データを出力バッファに書き込みます。
    /// </summary>
    /// <param name="b">書き込むバイト値。</param>
    /// <example>
    /// <code>
    /// writer.Write((byte)'\n');
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(byte b)
    {
        EnsureCapacity(1);
        _buffer[_tail++] = b;
        if (_autoFlush) Flush();
    }

    /// <summary>
    /// 単一の文字（<see cref="char"/>）を出力バッファに書き込みます。
    /// ASCII文字の場合は高速に1バイト書き込みを行い、非ASCII文字の場合はUTF-8エンコードして書き込みます。
    /// </summary>
    /// <param name="c">書き込む文字。</param>
    /// <example>
    /// <code>
    /// writer.Write('A');
    /// writer.Write(' ');
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(char c)
    {
        if (c < 128)
        {
            EnsureCapacity(1);
            _buffer[_tail++] = (byte)c;
        }
        else
        {
            Span<char> charSpan = stackalloc char[1] { c };
            Write((ReadOnlySpan<char>)charSpan);
            return;
        }
        if (_autoFlush) Flush();
    }

    /// <summary>
    /// 文字列（<see cref="string"/>）を UTF-8 形式で出力バッファに書き込みます。
    /// </summary>
    /// <param name="s">書き込む文字列。null の場合は何も出力しません。</param>
    /// <example>
    /// <code>
    /// writer.Write("Hello");
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(string? s)
    {
        if (string.IsNullOrEmpty(s)) return;
        Write(s.AsSpan());
    }

    /// <summary>
    /// 読み取り専用の文字スパン（<see cref="ReadOnlySpan{Char}"/>）を UTF-8 形式で出力バッファに書き込みます。
    /// バッファサイズを超える長い文字列も安全に分割書き込みされます。
    /// </summary>
    /// <param name="chars">書き込む文字スパン。</param>
    /// <example>
    /// <code>
    /// ReadOnlySpan&lt;char&gt; span = "SampleText".AsSpan(0, 6);
    /// writer.Write(span); // "Sample" を出力
    /// </code>
    /// </example>
    public void Write(ReadOnlySpan<char> chars)
    {
        while (!chars.IsEmpty)
        {
            EnsureCapacity(Math.Min(chars.Length * 3, _buffer.Length));
            int available = _buffer.Length - _tail;

            var status = System.Text.Unicode.Utf8.FromUtf16(
                chars,
                _buffer.AsSpan(_tail),
                out int charsConsumed,
                out int bytesWritten,
                replaceInvalidSequences: false,
                isFinalBlock: true);

            _tail += bytesWritten;
            chars = chars.Slice(charsConsumed);

            if (status == OperationStatus.DestinationTooSmall || _tail >= _buffer.Length)
            {
                Flush();
            }
            else if (status != OperationStatus.Done)
            {
                // 万一不正なシーケンス等があった場合のフォールバック
                int maxBytes = Encoding.UTF8.GetMaxByteCount(chars.Length);
                Span<byte> temp = maxBytes <= 512 ? stackalloc byte[maxBytes] : new byte[maxBytes];
                int encoded = Encoding.UTF8.GetBytes(chars, temp);
                for (int i = 0; i < encoded; i++) Write(temp[i]);
                break;
            }
        }
        if (_autoFlush) Flush();
    }

    /// <summary>
    /// 32ビット符号付き整数（<see cref="int"/>）を 10 進数テキストとして出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む整数値。</param>
    /// <example>
    /// <code>
    /// writer.Write(12345);
    /// writer.Write(-987);
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(int value)
    {
        EnsureCapacity(12); // int.MinValue は "-2147483648" (11文字) + 予備
        if (Utf8Formatter.TryFormat(value, _buffer.AsSpan(_tail), out int written))
        {
            _tail += written;
        }
        if (_autoFlush) Flush();
    }

    /// <summary>
    /// 32ビット符号なし整数（<see cref="uint"/>）を 10 進数テキストとして出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む符号なし整数値。</param>
    /// <example>
    /// <code>
    /// writer.Write(4000000000U);
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(uint value)
    {
        EnsureCapacity(11); // uint.MaxValue は 10文字 + 予備
        if (Utf8Formatter.TryFormat(value, _buffer.AsSpan(_tail), out int written))
        {
            _tail += written;
        }
        if (_autoFlush) Flush();
    }

    /// <summary>
    /// 64ビット符号付き整数（<see cref="long"/>）を 10 進数テキストとして出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む整数値。</param>
    /// <example>
    /// <code>
    /// writer.Write(1000000000000000000L);
    /// writer.Write(long.MinValue);
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(long value)
    {
        EnsureCapacity(22); // long.MinValue は "-9223372036854775808" (20文字) + 予備
        if (Utf8Formatter.TryFormat(value, _buffer.AsSpan(_tail), out int written))
        {
            _tail += written;
        }
        if (_autoFlush) Flush();
    }

    /// <summary>
    /// 64ビット符号なし整数（<see cref="ulong"/>）を 10 進数テキストとして出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む符号なし整数値。</param>
    /// <example>
    /// <code>
    /// writer.Write(18446744073709551615UL);
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(ulong value)
    {
        EnsureCapacity(21); // ulong.MaxValue は 20文字 + 予備
        if (Utf8Formatter.TryFormat(value, _buffer.AsSpan(_tail), out int written))
        {
            _tail += written;
        }
        if (_autoFlush) Flush();
    }

    /// <summary>
    /// 倍精度浮動小数点数（<see cref="double"/>）を出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む浮動小数点数値。</param>
    /// <param name="decimalPlaces">
    /// 小数点以下の固定桁数（0〜15等）。
    /// <c>-1</c> を指定した場合は標準の最短表現（有効桁数を保つ最短形式）で出力します。
    /// </param>
    /// <remarks>
    /// <see cref="Utf8Formatter"/> による高精度な丸め処理（Dragonbox / Grisu アルゴリズム準拠）を行うため、
    /// 浮動小数点の減算ループ等で生じる累積丸め誤差の心配がありません。
    /// </remarks>
    /// <example>
    /// <code>
    /// writer.Write(3.1415926535, 6);  // "3.141593"
    /// writer.Write(12.345, -1);       // "12.345"
    /// writer.Write(double.NaN);       // "NaN"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(double value, int decimalPlaces = -1)
    {
        EnsureCapacity(40);
        StandardFormat format = decimalPlaces >= 0
            ? new StandardFormat('f', (byte)Math.Min(decimalPlaces, 99))
            : default;

        if (Utf8Formatter.TryFormat(value, _buffer.AsSpan(_tail), out int written, format))
        {
            _tail += written;
        }
        else
        {
            // フォールバック
            string s = decimalPlaces >= 0
                ? value.ToString($"F{decimalPlaces}", System.Globalization.CultureInfo.InvariantCulture)
                : value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Write(s);
            return;
        }
        if (_autoFlush) Flush();
    }

    /// <summary>
    /// 単精度浮動小数点数（<see cref="float"/>）を出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む浮動小数点数値。</param>
    /// <param name="decimalPlaces">
    /// 小数点以下の固定桁数。
    /// <c>-1</c> を指定した場合は標準の最短表現で出力します。
    /// </param>
    /// <example>
    /// <code>
    /// writer.Write(1.23f, 2); // "1.23"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(float value, int decimalPlaces = -1)
    {
        Write((double)value, decimalPlaces);
    }

    /// <summary>
    /// 真偽値（<see cref="bool"/>）を出力バッファに書き込みます（"True" または "False"）。
    /// </summary>
    /// <param name="value">書き込む真偽値。</param>
    /// <example>
    /// <code>
    /// writer.Write(true);  // "True"
    /// writer.Write(false); // "False"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(bool value)
    {
        Write(value ? "True" : "False");
    }

    /// <summary>
    /// 真偽値（<see cref="bool"/>）を AtCoder で頻出する "Yes" / "No"（または "YES" / "NO"）として書き込みます。
    /// </summary>
    /// <param name="value">真偽値（trueならYes/YES、falseならNo/NO）。</param>
    /// <param name="uppercase">大文字 ("YES"/"NO") にする場合は true。</param>
    /// <example>
    /// <code>
    /// writer.WriteYesNo(true);         // "Yes"
    /// writer.WriteYesNo(false, true);  // "NO"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteYesNo(bool value, bool uppercase = false)
    {
        if (uppercase)
        {
            Write(value ? "YES" : "NO");
        }
        else
        {
            Write(value ? "Yes" : "No");
        }
    }

    /// <summary>
    /// 改行文字（<c>'\n'</c>）を出力バッファに書き込みます。
    /// </summary>
    /// <remarks>
    /// 競技プログラミングの高速化のため、環境依存の CRLF ではなく <c>'\n'</c> (LF) を出力します。
    /// </remarks>
    /// <example>
    /// <code>
    /// writer.Write("ABC");
    /// writer.WriteLine();
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine() => Write((byte)'\n');

    /// <summary>
    /// 32ビット符号付き整数（<see cref="int"/>）と改行を出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む整数値。</param>
    /// <example>
    /// <code>
    /// writer.WriteLine(42);
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine(int value)
    {
        Write(value);
        WriteLine();
    }

    /// <summary>
    /// 32ビット符号なし整数（<see cref="uint"/>）と改行を出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む整数値。</param>
    /// <example>
    /// <code>
    /// writer.WriteLine(100U);
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine(uint value)
    {
        Write(value);
        WriteLine();
    }

    /// <summary>
    /// 64ビット符号付き整数（<see cref="long"/>）と改行を出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む整数値。</param>
    /// <example>
    /// <code>
    /// writer.WriteLine(999999999999L);
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine(long value)
    {
        Write(value);
        WriteLine();
    }

    /// <summary>
    /// 64ビット符号なし整数（<see cref="ulong"/>）と改行を出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む整数値。</param>
    /// <example>
    /// <code>
    /// writer.WriteLine(18446744073709551615UL);
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine(ulong value)
    {
        Write(value);
        WriteLine();
    }

    /// <summary>
    /// 倍精度浮動小数点数（<see cref="double"/>）と改行を出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む浮動小数点数値。</param>
    /// <param name="decimalPlaces">小数点以下の固定桁数（-1で最短表現）。</param>
    /// <example>
    /// <code>
    /// writer.WriteLine(3.14159265, 4); // "3.1416\n"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine(double value, int decimalPlaces = -1)
    {
        Write(value, decimalPlaces);
        WriteLine();
    }

    /// <summary>
    /// 単精度浮動小数点数（<see cref="float"/>）と改行を出力バッファに書き込みます。
    /// </summary>
    /// <param name="value">書き込む浮動小数点数値。</param>
    /// <param name="decimalPlaces">小数点以下の固定桁数（-1で最短表現）。</param>
    /// <example>
    /// <code>
    /// writer.WriteLine(2.5f, 1);
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine(float value, int decimalPlaces = -1)
    {
        Write(value, decimalPlaces);
        WriteLine();
    }

    /// <summary>
    /// 文字列（<see cref="string"/>）と改行を出力バッファに書き込みます。
    /// </summary>
    /// <param name="s">書き込む文字列。</param>
    /// <example>
    /// <code>
    /// writer.WriteLine("Answer");
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine(string? s)
    {
        Write(s);
        WriteLine();
    }

    /// <summary>
    /// 読み取り専用文字スパン（<see cref="ReadOnlySpan{Char}"/>）と改行を出力バッファに書き込みます。
    /// </summary>
    /// <param name="chars">書き込む文字スパン。</param>
    /// <example>
    /// <code>
    /// writer.WriteLine("Line".AsSpan());
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine(ReadOnlySpan<char> chars)
    {
        Write(chars);
        WriteLine();
    }

    /// <summary>
    /// 単一文字（<see cref="char"/>）と改行を出力バッファに書き込みます。
    /// </summary>
    /// <param name="c">書き込む文字。</param>
    /// <example>
    /// <code>
    /// writer.WriteLine('X');
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine(char c)
    {
        Write(c);
        WriteLine();
    }

    /// <summary>
    /// 真偽値（<see cref="bool"/>）と改行を出力バッファに書き込みます（"True\n" または "False\n"）。
    /// </summary>
    /// <param name="value">書き込む真偽値。</param>
    /// <example>
    /// <code>
    /// writer.WriteLine(true); // "True\n"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLine(bool value)
    {
        Write(value);
        WriteLine();
    }

    /// <summary>
    /// 真偽値（<see cref="bool"/>）を "Yes\n" / "No\n"（または "YES\n" / "NO\n"）として書き込みます。
    /// </summary>
    /// <param name="value">真偽値（trueならYes/YES、falseならNo/NO）。</param>
    /// <param name="uppercase">大文字 ("YES"/"NO") にする場合は true。</param>
    /// <example>
    /// <code>
    /// writer.WriteLineYesNo(isOk); // "Yes\n" または "No\n"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteLineYesNo(bool value, bool uppercase = false)
    {
        WriteYesNo(value, uppercase);
        WriteLine();
    }

    /// <summary>
    /// スパン（<see cref="ReadOnlySpan{T}"/>）の各要素を指定した区切り文字（separator）で連結して出力します。
    /// </summary>
    /// <typeparam name="T">要素の型。</typeparam>
    /// <param name="separator">要素間の区切り文字（例: <c>' '</c>, <c>','</c>）。</param>
    /// <param name="values">出力するスパン。</param>
    /// <param name="writeLine">末尾に改行を出力するかどうか（デフォルト: true）。</param>
    /// <remarks>
    /// <see cref="int"/>, <see cref="long"/>, <see cref="string"/> などの主要な型についてはボックス化なしで高速に出力されます。
    /// </remarks>
    /// <example>
    /// <code>
    /// ReadOnlySpan&lt;int&gt; span = stackalloc int[] { 10, 20, 30 };
    /// writer.WriteJoin(' ', span); // 出力: "10 20 30\n"
    /// </code>
    /// </example>
    public void WriteJoin<T>(char separator, ReadOnlySpan<T> values, bool writeLine = true)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (i > 0) Write(separator);
            WriteElement(values[i]);
        }
        if (writeLine) WriteLine();
    }

    /// <summary>
    /// スパン（<see cref="Span{T}"/>）の各要素を指定した区切り文字（separator）で連結して出力します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteJoin<T>(char separator, Span<T> values, bool writeLine = true)
    {
        WriteJoin<T>(separator, (ReadOnlySpan<T>)values, writeLine);
    }

    /// <summary>
    /// 配列（<c>T[]</c>）の各要素を指定した区切り文字（separator）で連結して出力します。
    /// </summary>
    /// <typeparam name="T">要素の型。</typeparam>
    /// <param name="separator">要素間の区切り文字（例: <c>' '</c>, <c>','</c>）。</param>
    /// <param name="values">出力する配列。</param>
    /// <param name="writeLine">末尾に改行を出力するかどうか（デフォルト: true）。</param>
    /// <example>
    /// <code>
    /// int[] arr = new[] { 1, 2, 3, 4, 5 };
    /// writer.WriteJoin(' ', arr); // 出力: "1 2 3 4 5\n"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteJoin<T>(char separator, T[] values, bool writeLine = true)
    {
        if (values == null) return;
        WriteJoin<T>(separator, (ReadOnlySpan<T>)values.AsSpan(), writeLine);
    }

    /// <summary>
    /// リスト（<see cref="List{T}"/>）の各要素を指定した区切り文字（separator）で連結して出力します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteJoin<T>(char separator, List<T> values, bool writeLine = true)
    {
        if (values == null) return;
        WriteJoin<T>(separator, (ReadOnlySpan<T>)System.Runtime.InteropServices.CollectionsMarshal.AsSpan(values), writeLine);
    }

    /// <summary>
    /// コレクション（<see cref="IEnumerable{T}"/>）の各要素を指定した区切り文字（separator）で連結して出力します。
    /// </summary>
    /// <typeparam name="T">要素の型。</typeparam>
    /// <param name="separator">要素間の区切り文字（例: <c>' '</c>, <c>','</c>）。</param>
    /// <param name="values">出力するコレクション（<see cref="IEnumerable{T}"/> など）。</param>
    /// <param name="writeLine">末尾に改行を出力するかどうか（デフォルト: true）。</param>
    /// <example>
    /// <code>
    /// var list = new List&lt;string&gt; { "apple", "banana", "cherry" };
    /// writer.WriteJoin(',', list); // 出力: "apple,banana,cherry\n"
    /// </code>
    /// </example>
    public void WriteJoin<T>(char separator, IEnumerable<T> values, bool writeLine = true)
    {
        if (values == null) return;
        if (values is T[] array)
        {
            WriteJoin<T>(separator, (ReadOnlySpan<T>)array.AsSpan(), writeLine);
            return;
        }
        if (values is List<T> list)
        {
            WriteJoin<T>(separator, (ReadOnlySpan<T>)System.Runtime.InteropServices.CollectionsMarshal.AsSpan(list), writeLine);
            return;
        }

        bool first = true;
        foreach (var v in values)
        {
            if (!first) Write(separator);
            first = false;
            WriteElement(v);
        }
        if (writeLine) WriteLine();
    }

    /// <summary>
    /// 読み取り専用スパン（<see cref="ReadOnlySpan{T}"/>）の各要素を指定した文字列区切りで連結して出力します。
    /// </summary>
    public void WriteJoin<T>(string? separator, ReadOnlySpan<T> values, bool writeLine = true)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (i > 0) Write(separator);
            WriteElement(values[i]);
        }
        if (writeLine) WriteLine();
    }

    /// <summary>
    /// スパン（<see cref="Span{T}"/>）の各要素を指定した文字列区切りで連結して出力します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteJoin<T>(string? separator, Span<T> values, bool writeLine = true)
    {
        WriteJoin<T>(separator, (ReadOnlySpan<T>)values, writeLine);
    }

    /// <summary>
    /// 配列（<c>T[]</c>）の各要素を指定した文字列区切りで連結して出力します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteJoin<T>(string? separator, T[] values, bool writeLine = true)
    {
        if (values == null) return;
        WriteJoin<T>(separator, (ReadOnlySpan<T>)values.AsSpan(), writeLine);
    }

    /// <summary>
    /// リスト（<see cref="List{T}"/>）の各要素を指定した文字列区切りで連結して出力します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteJoin<T>(string? separator, List<T> values, bool writeLine = true)
    {
        if (values == null) return;
        WriteJoin<T>(separator, (ReadOnlySpan<T>)System.Runtime.InteropServices.CollectionsMarshal.AsSpan(values), writeLine);
    }

    /// <summary>
    /// コレクション（<see cref="IEnumerable{T}"/>）の各要素を指定した文字列区切りで連結して出力します。
    /// </summary>
    public void WriteJoin<T>(string? separator, IEnumerable<T> values, bool writeLine = true)
    {
        if (values == null) return;
        if (values is T[] array)
        {
            WriteJoin<T>(separator, (ReadOnlySpan<T>)array.AsSpan(), writeLine);
            return;
        }
        if (values is List<T> list)
        {
            WriteJoin<T>(separator, (ReadOnlySpan<T>)System.Runtime.InteropServices.CollectionsMarshal.AsSpan(list), writeLine);
            return;
        }

        bool first = true;
        foreach (var v in values)
        {
            if (!first) Write(separator);
            first = false;
            WriteElement(v);
        }
        if (writeLine) WriteLine();
    }

    /// <summary>
    /// 汎用要素を適切な型にディスパッチして出力します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void WriteElement<T>(T? value)
    {
        if (value == null) return;

        // JIT最適化（型チェックの定数折りたたみ）＋ Unsafe.As によるゼロアロケーション（ボックス化ゼロ）
        if (typeof(T) == typeof(int))
        {
            Write(Unsafe.As<T, int>(ref Unsafe.AsRef(in value)));
        }
        else if (typeof(T) == typeof(long))
        {
            Write(Unsafe.As<T, long>(ref Unsafe.AsRef(in value)));
        }
        else if (typeof(T) == typeof(uint))
        {
            Write(Unsafe.As<T, uint>(ref Unsafe.AsRef(in value)));
        }
        else if (typeof(T) == typeof(ulong))
        {
            Write(Unsafe.As<T, ulong>(ref Unsafe.AsRef(in value)));
        }
        else if (typeof(T) == typeof(string))
        {
            Write(Unsafe.As<T, string>(ref Unsafe.AsRef(in value)));
        }
        else if (typeof(T) == typeof(char))
        {
            Write(Unsafe.As<T, char>(ref Unsafe.AsRef(in value)));
        }
        else if (typeof(T) == typeof(double))
        {
            Write(Unsafe.As<T, double>(ref Unsafe.AsRef(in value)));
        }
        else if (typeof(T) == typeof(float))
        {
            Write(Unsafe.As<T, float>(ref Unsafe.AsRef(in value)));
        }
        else if (typeof(T) == typeof(bool))
        {
            Write(Unsafe.As<T, bool>(ref Unsafe.AsRef(in value)));
        }
        else
        {
            Write(value.ToString());
        }
    }

    /// <summary>
    /// バッファ内の残存データをすべてフラッシュし、リソースを解放します。
    /// </summary>
    /// <example>
    /// <code>
    /// using (var writer = new FastWriter())
    /// {
    ///     writer.WriteLine("Finished");
    /// } // ここで Dispose() -> Flush() が自動実行されます
    /// </code>
    /// </example>
    public void Dispose()
    {
        Flush();
    }
}
#endregion
#region FastRingBuffer
/// <summary>
/// 固定容量の超高速リングバッファ (Fixed-Capacity Ring Buffer)。
/// 動的拡張を行わず、ビット演算 (&amp; mask) のみで O(1) で極限まで高速に動作します。
/// 満杯時に要素を追加した場合、最も古い要素を自動的に破棄・上書きする「スライディングウィンドウ」動作をサポートします。
/// </summary>
/// <typeparam name="T">格納する要素の型。</typeparam>
/// <remarks>
/// 主な用途:
/// <list type="bullet">
///   <item><description>直近 K 件の履歴管理、移動平均などのスライディングウィンドウ処理</description></item>
///   <item><description>最大要素数が既知の問題における、GC やアロケーションをゼロにするキュー・Deque 代替</description></item>
/// </list>
/// </remarks>
public class FastRingBuffer<T> : IReadOnlyList<T>
{
    private readonly T[] _buf;
    private readonly int _mask;
    private readonly int _capacity;
    private int _head;
    private int _tail;

    /// <summary>
    /// 現在格納されている要素数を取得します。
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    /// バッファの最大収容可能要素数 (Capacity) を取得します。
    /// </summary>
    public int Capacity => _capacity;

    /// <summary>
    /// バッファが満杯（Count == Capacity）であるかどうかを取得します。
    /// </summary>
    public bool IsFull => Count == _capacity;

    /// <summary>
    /// バッファが空であるかどうかを取得します。
    /// </summary>
    public bool IsEmpty => Count == 0;

    /// <summary>
    /// 指定した容量で <see cref="FastRingBuffer{T}"/> クラスの新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="capacity">保持する最大要素数（1 以上）。</param>
    public FastRingBuffer(int capacity)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be positive.");
        _capacity = capacity;
        var size = 1;
        while (size < capacity) size <<= 1;
        _buf = new T[size];
        _mask = size - 1;
    }

    /// <summary>
    /// 指定したインデックスにある要素を取得または設定します（0-indexed、最古/先頭が 0）。
    /// </summary>
    /// <param name="index">取得または設定する要素の 0 から始まるインデックス。</param>
    public T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            if ((uint)index >= (uint)Count) ThrowIndexOutOfRange();
            return _buf[(_head + index) & _mask];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set
        {
            if ((uint)index >= (uint)Count) ThrowIndexOutOfRange();
            _buf[(_head + index) & _mask] = value;
        }
    }

    /// <summary>
    /// 末尾からの相対インデックス（例: ringBuffer[^1] で最新要素）を指定して要素を取得または設定します。
    /// </summary>
    /// <param name="index">C# の Index 構造体。</param>
    public T this[Index index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => this[index.GetOffset(Count)];
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => this[index.GetOffset(Count)] = value;
    }

    /// <summary>
    /// 最も古い（先頭の）要素を取得します。
    /// </summary>
    public T Front => this[0];

    /// <summary>
    /// 最も新しい（末尾の）要素を取得します。
    /// </summary>
    public T Back => this[Count - 1];

    /// <summary>
    /// 末尾に新しい要素を追加します。計算量: O(1)。
    /// バッファが満杯の場合は、最も古い先頭要素が自動的に破棄されて上書きされます。
    /// </summary>
    /// <param name="item">追加する要素。</param>
    /// <returns>満杯で破棄された要素が存在する場合は true、それ以外は false。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool PushBack(T item)
    {
        bool evicted = false;
        if (Count == _capacity)
        {
            _buf[_head] = default!; // GC リーク防止
            _head = (_head + 1) & _mask;
            Count--;
            evicted = true;
        }
        _buf[_tail] = item;
        _tail = (_tail + 1) & _mask;
        Count++;
        return evicted;
    }

    /// <summary>
    /// 先頭に新しい要素を追加します。計算量: O(1)。
    /// バッファが満杯の場合は、最も新しい末尾要素が自動的に破棄されます。
    /// </summary>
    /// <param name="item">追加する要素。</param>
    /// <returns>満杯で破棄された要素が存在する場合は true、それ以外は false。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool PushFront(T item)
    {
        bool evicted = false;
        if (Count == _capacity)
        {
            _tail = (_tail - 1) & _mask;
            _buf[_tail] = default!; // GC リーク防止
            Count--;
            evicted = true;
        }
        _head = (_head - 1) & _mask;
        _buf[_head] = item;
        Count++;
        return evicted;
    }

    /// <summary>
    /// 先頭（最も古い）要素を取り出して削除し、その要素を返します。計算量: O(1)。
    /// </summary>
    /// <returns>先頭にあった要素。</returns>
    /// <exception cref="InvalidOperationException">バッファが空の場合にスローされます。</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T PopFront()
    {
        if (Count == 0) ThrowEmpty();
        var item = _buf[_head];
        _buf[_head] = default!;
        _head = (_head + 1) & _mask;
        Count--;
        return item;
    }

    /// <summary>
    /// 末尾（最も新しい）要素を取り出して削除し、その要素を返します。計算量: O(1)。
    /// </summary>
    /// <returns>末尾にあった要素。</returns>
    /// <exception cref="InvalidOperationException">バッファが空の場合にスローされます。</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T PopBack()
    {
        if (Count == 0) ThrowEmpty();
        _tail = (_tail - 1) & _mask;
        var item = _buf[_tail];
        _buf[_tail] = default!;
        Count--;
        return item;
    }

    /// <summary>
    /// 先頭（最古）の要素を削除せずに取得します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T PeekFront()
    {
        if (Count == 0) ThrowEmpty();
        return _buf[_head];
    }

    /// <summary>
    /// 末尾（最新）の要素を削除せずに取得します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T PeekBack()
    {
        if (Count == 0) ThrowEmpty();
        return _buf[(_tail - 1) & _mask];
    }

    /// <summary>
    /// 先頭からの取り出しを試行します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPopFront(out T item)
    {
        if (Count == 0)
        {
            item = default!;
            return false;
        }
        item = PopFront();
        return true;
    }

    /// <summary>
    /// 末尾からの取り出しを試行します。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPopBack(out T item)
    {
        if (Count == 0)
        {
            item = default!;
            return false;
        }
        item = PopBack();
        return true;
    }

    /// <summary>
    /// すべての要素を削除し、バッファをクリアします。
    /// </summary>
    public void Clear()
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
        {
            Array.Clear(_buf, 0, _buf.Length);
        }
        _head = 0;
        _tail = 0;
        Count = 0;
    }

    /// <summary>
    /// バッファ内の全要素を先頭から順に新しい配列にコピーして返します。
    /// </summary>
    public T[] ToArray()
    {
        var result = new T[Count];
        if (Count == 0) return result;

        int rightChunk = Math.Min(Count, _buf.Length - _head);
        Array.Copy(_buf, _head, result, 0, rightChunk);
        if (Count > rightChunk)
        {
            Array.Copy(_buf, 0, result, rightChunk, Count - rightChunk);
        }
        return result;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowIndexOutOfRange() => throw new IndexOutOfRangeException("Index is out of range.");

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowEmpty() => throw new InvalidOperationException("Ring buffer is empty.");

    /// <summary>
    /// foreach 用の構造体列挙子を取得します。
    /// </summary>
    public Enumerator GetEnumerator() => new Enumerator(this);

    IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// <see cref="FastRingBuffer{T}"/> のアロケーションフリーな構造体列挙子です。
    /// </summary>
    public struct Enumerator : IEnumerator<T>
    {
        private readonly FastRingBuffer<T> _buf;
        private int _index;
        private T _current;

        internal Enumerator(FastRingBuffer<T> buf)
        {
            _buf = buf;
            _index = 0;
            _current = default!;
        }

        /// <summary>
        /// 次の要素へ進めます。
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool MoveNext()
        {
            if (_index < _buf.Count)
            {
                _current = _buf._buf[(_buf._head + _index) & _buf._mask];
                _index++;
                return true;
            }
            _current = default!;
            return false;
        }

        /// <summary>
        /// 現在の要素を取得します。
        /// </summary>
        public T Current => _current;

        object? IEnumerator.Current => Current;

        /// <summary>
        /// リセットします。
        /// </summary>
        public void Reset()
        {
            _index = 0;
            _current = default!;
        }

        /// <summary>
        /// 解放します。
        /// </summary>
        public void Dispose() { }
    }
}
#endregion
#region Deque
/// <summary>
/// 動的配列による高速な両端キュー (Double-Ended Queue)。
/// 先頭・末尾への O(1) 挿入・削除、および O(1) のランダムアクセスをサポートします。
/// 内部バッファサイズは 2 の冪乗で管理され、ビット演算 (&amp; mask) により極めて高速に動作します。
/// </summary>
/// <typeparam name="T">格納する要素の型。</typeparam>
/// <remarks>
/// 主な用途:
/// <list type="bullet">
///   <item><description>0-1 BFS（コスト 0 の辺は PushFront、コスト 1 の辺は PushBack）</description></item>
///   <item><description>スライディングウィンドウ最大値 / 最小値（Monotonic Deque、単調キュー）</description></item>
///   <item><description>先頭・末尾の双方から操作が必要なシミュレーションや探索問題</description></item>
/// </list>
/// メモリリーク防止のため、Pop / Clear 時に参照型要素のスロットは自動的にクリアされます。
/// </remarks>
public class Deque<T> : IReadOnlyList<T>
{
    private const int DefaultCapacity = 8;
    private T[] _buf;
    private int _head;
    private int _tail;
    private int _mask;

    /// <summary>
    /// 現在格納されている要素数を取得します。
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    /// 内部バッファの現在の容量を取得します。
    /// </summary>
    public int Capacity => _buf.Length;

    /// <summary>
    /// Deque が空であるかどうかを取得します。
    /// </summary>
    public bool IsEmpty => Count == 0;

    /// <summary>
    /// 指定した初期容量で <see cref="Deque{T}"/> クラスの新しいインスタンスを初期化します。
    /// 内部バッファのサイズは capacity 以上の最小の 2 の冪乗に切り上げられます。
    /// </summary>
    /// <param name="capacity">初期容量の見積もり（デフォルトは 8）。</param>
    public Deque(int capacity = DefaultCapacity)
    {
        var size = 1;
        capacity = Math.Max(1, capacity);
        while (size < capacity) size <<= 1;
        _buf = new T[size];
        _mask = size - 1;
    }

    /// <summary>
    /// 指定したコレクションの要素を含む <see cref="Deque{T}"/> クラスの新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="collection">初期要素のコレクション。</param>
    public Deque(IEnumerable<T> collection) : this(collection is IReadOnlyCollection<T> c ? c.Count : DefaultCapacity)
    {
        if (collection == null) throw new ArgumentNullException(nameof(collection));
        if (collection is ICollection<T> col)
        {
            col.CopyTo(_buf, 0);
            Count = col.Count;
            _head = 0;
            _tail = Count & _mask;
        }
        else
        {
            foreach (var item in collection)
            {
                PushBack(item);
            }
        }
    }

    /// <summary>
    /// 指定したインデックスにある要素を取得または設定します（0-indexed、先頭が 0）。
    /// </summary>
    /// <param name="index">取得または設定する要素の 0 から始まるインデックス。</param>
    /// <exception cref="IndexOutOfRangeException">index が 0 未満または Count 以上の場合にスローされます。</exception>
    public T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            if ((uint)index >= (uint)Count) ThrowIndexOutOfRange();
            return _buf[(_head + index) & _mask];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set
        {
            if ((uint)index >= (uint)Count) ThrowIndexOutOfRange();
            _buf[(_head + index) & _mask] = value;
        }
    }

    /// <summary>
    /// 末尾からの相対インデックス（例: deque[^1] で末尾要素）を指定して要素を取得または設定します。
    /// </summary>
    /// <param name="index">C# の Index 構造体（^1 で末尾など）。</param>
    public T this[Index index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => this[index.GetOffset(Count)];
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => this[index.GetOffset(Count)] = value;
    }

    /// <summary>
    /// 先頭（インデックス 0）の要素を取得します。
    /// </summary>
    public T Front => this[0];

    /// <summary>
    /// 末尾（インデックス Count - 1）の要素を取得します。
    /// </summary>
    public T Back => this[Count - 1];

    /// <summary>
    /// 先頭に要素を追加します。計算量: ならし O(1)。
    /// </summary>
    /// <param name="item">追加する要素。</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PushFront(T item)
    {
        if (Count == _buf.Length) Extend();
        _head = (_head - 1) & _mask;
        _buf[_head] = item;
        Count++;
    }

    /// <summary>
    /// 末尾に要素を追加します。計算量: ならし O(1)。
    /// </summary>
    /// <param name="item">追加する要素。</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PushBack(T item)
    {
        if (Count == _buf.Length) Extend();
        _buf[_tail] = item;
        _tail = (_tail + 1) & _mask;
        Count++;
    }

    /// <summary>
    /// 先頭から要素を取り出して削除し、その要素を返します。計算量: O(1)。
    /// </summary>
    /// <returns>先頭にあった要素。</returns>
    /// <exception cref="InvalidOperationException">Deque が空の場合にスローされます。</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T PopFront()
    {
        if (Count == 0) ThrowEmpty();
        var item = _buf[_head];
        _buf[_head] = default!; // 参照型の場合の GC リーク防止
        _head = (_head + 1) & _mask;
        Count--;
        return item;
    }

    /// <summary>
    /// 末尾から要素を取り出して削除し、その要素を返します。計算量: O(1)。
    /// </summary>
    /// <returns>末尾にあった要素。</returns>
    /// <exception cref="InvalidOperationException">Deque が空の場合にスローされます。</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T PopBack()
    {
        if (Count == 0) ThrowEmpty();
        _tail = (_tail - 1) & _mask;
        var item = _buf[_tail];
        _buf[_tail] = default!; // 参照型の場合の GC リーク防止
        Count--;
        return item;
    }

    /// <summary>
    /// 先頭の要素を削除せずに取得します。計算量: O(1)。
    /// </summary>
    /// <returns>先頭の要素。</returns>
    /// <exception cref="InvalidOperationException">Deque が空の場合にスローされます。</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T PeekFront()
    {
        if (Count == 0) ThrowEmpty();
        return _buf[_head];
    }

    /// <summary>
    /// 末尾の要素を削除せずに取得します。計算量: O(1)。
    /// </summary>
    /// <returns>末尾の要素。</returns>
    /// <exception cref="InvalidOperationException">Deque が空の場合にスローされます。</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T PeekBack()
    {
        if (Count == 0) ThrowEmpty();
        return _buf[(_tail - 1) & _mask];
    }

    /// <summary>
    /// 先頭から要素の取得と削除を試みます。空の場合は false を返します。
    /// </summary>
    /// <param name="item">取り出された要素。</param>
    /// <returns>要素が取り出せた場合は true、空だった場合は false。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPopFront(out T item)
    {
        if (Count == 0)
        {
            item = default!;
            return false;
        }
        item = PopFront();
        return true;
    }

    /// <summary>
    /// 末尾から要素の取得と削除を試みます。空の場合は false を返します。
    /// </summary>
    /// <param name="item">取り出された要素。</param>
    /// <returns>要素が取り出せた場合は true、空だった場合は false。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPopBack(out T item)
    {
        if (Count == 0)
        {
            item = default!;
            return false;
        }
        item = PopBack();
        return true;
    }

    /// <summary>
    /// 先頭の要素の参照を試行します。空の場合は false を返します。
    /// </summary>
    /// <param name="item">先頭の要素。</param>
    /// <returns>要素が参照できた場合は true、空だった場合は false。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPeekFront(out T item)
    {
        if (Count == 0)
        {
            item = default!;
            return false;
        }
        item = _buf[_head];
        return true;
    }

    /// <summary>
    /// 末尾の要素の参照を試行します。空の場合は false を返します。
    /// </summary>
    /// <param name="item">末尾の要素。</param>
    /// <returns>要素が参照できた場合は true、空だった場合は false。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPeekBack(out T item)
    {
        if (Count == 0)
        {
            item = default!;
            return false;
        }
        item = _buf[(_tail - 1) & _mask];
        return true;
    }

    /// <summary>
    /// すべての要素を削除し、内部参照をクリアします。
    /// </summary>
    public void Clear()
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
        {
            Array.Clear(_buf, 0, _buf.Length);
        }
        _head = 0;
        _tail = 0;
        Count = 0;
    }

    /// <summary>
    /// 要素を新しい配列にコピーして返します。
    /// </summary>
    /// <returns>Deque の要素が先頭から順に格納された配列。</returns>
    public T[] ToArray()
    {
        var result = new T[Count];
        if (Count == 0) return result;

        if (_head < _tail)
        {
            Array.Copy(_buf, _head, result, 0, Count);
        }
        else
        {
            int rightChunk = _buf.Length - _head;
            Array.Copy(_buf, _head, result, 0, rightChunk);
            Array.Copy(_buf, 0, result, rightChunk, _tail);
        }
        return result;
    }

    /// <summary>
    /// 内部配列のサイズを 2 倍に拡張します。
    /// Array.Copy を利用して最大 2 回のブロックコピーで高速に一括転送します。
    /// </summary>
    private void Extend()
    {
        var newCapacity = _buf.Length << 1;
        var newBuf = new T[newCapacity];

        // 満杯時 (Count == _buf.Length) のコピー
        int rightChunk = _buf.Length - _head;
        Array.Copy(_buf, _head, newBuf, 0, rightChunk);
        Array.Copy(_buf, 0, newBuf, rightChunk, _head);

        _head = 0;
        _tail = Count;
        _mask = newCapacity - 1;
        _buf = newBuf;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowIndexOutOfRange() => throw new IndexOutOfRangeException("Index is out of range.");

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowEmpty() => throw new InvalidOperationException("Deque is empty.");

    /// <summary>
    /// foreach による反復処理のための列挙子（アロケーションフリーの構造体）を取得します。
    /// </summary>
    public Enumerator GetEnumerator() => new Enumerator(this);

    IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// <see cref="Deque{T}"/> の要素を列挙するアロケーションフリーな構造体列挙子です。
    /// </summary>
    public struct Enumerator : IEnumerator<T>
    {
        private readonly Deque<T> _deque;
        private int _index;
        private T _current;

        internal Enumerator(Deque<T> deque)
        {
            _deque = deque;
            _index = 0;
            _current = default!;
        }

        /// <summary>
        /// 列挙子をコレクションの次の要素に進めます。
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool MoveNext()
        {
            if (_index < _deque.Count)
            {
                _current = _deque._buf[(_deque._head + _index) & _deque._mask];
                _index++;
                return true;
            }
            _current = default!;
            return false;
        }

        /// <summary>
        /// 現在の要素を取得します。
        /// </summary>
        public T Current => _current;

        object? IEnumerator.Current => Current;

        /// <summary>
        /// 列挙子を初期位置にリセットします。
        /// </summary>
        public void Reset()
        {
            _index = 0;
            _current = default!;
        }

        /// <summary>
        /// リソースを解放します。
        /// </summary>
        public void Dispose() { }
    }
}
#endregion
#region MathUtil
/// <summary>
/// 競技プログラミング（AtCoder等）向けに設計された汎用数学ユーティリティクラス。
/// 基本的な整数論、モジュラ演算、素数判定、約数・素因数分解、Floor Sum、中国剰余定理（CRT）などを提供します。
/// </summary>
public static class MathUtil
{
    #region Basic Math Functions
    /// <summary>
    /// 2つの整数 <paramref name="a"/> と <paramref name="b"/> の最大公約数 (Greatest Common Divisor, GCD) を返します。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(log(min(|a|, |b|)))</c></para>
    /// <para>負の数が渡された場合でも、数学的定義に従い常に非負の整数（<c>&gt;= 0</c>）を返します。</para>
    /// <para><c>long.MinValue</c> が渡された場合でもオーバーフローせずに正確に処理します。</para>
    /// </remarks>
    /// <param name="a">1つ目の整数</param>
    /// <param name="b">2つ目の整数</param>
    /// <returns><paramref name="a"/> と <paramref name="b"/> の最大公約数（常に非負）</returns>
    /// <example>
    /// <code>
    /// long g = MathUtil.Gcd(12, 18); // 6
    /// long gNeg = MathUtil.Gcd(-12, 18); // 6
    /// </code>
    /// </example>
    public static long Gcd(long a, long b)
    {
        ulong ua = a < 0 ? (ulong)(-(a + 1)) + 1 : (ulong)a;
        ulong ub = b < 0 ? (ulong)(-(b + 1)) + 1 : (ulong)b;
        while (ub != 0)
        {
            ulong t = ua % ub;
            ua = ub;
            ub = t;
        }
        return (long)ua;
    }

    /// <summary>
    /// 2つの整数 <paramref name="a"/> と <paramref name="b"/> の最小公倍数 (Least Common Multiple, LCM) を返します。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(log(min(|a|, |b|)))</c></para>
    /// <para><paramref name="a"/> または <paramref name="b"/> が 0 の場合は 0 を返します。</para>
    /// <para>乗算時のオーバーフローを抑制するため内部で <see cref="Int128"/> を使用していますが、結果が <see cref="long.MaxValue"/> を超える場合はオーバーフローに注意してください。</para>
    /// </remarks>
    /// <param name="a">1つ目の整数</param>
    /// <param name="b">2つ目の整数</param>
    /// <returns><paramref name="a"/> と <paramref name="b"/> の最小公倍数（常に非負）</returns>
    /// <example>
    /// <code>
    /// long l = MathUtil.Lcm(12, 18); // 36
    /// </code>
    /// </example>
    public static long Lcm(long a, long b)
    {
        if (a == 0 || b == 0) return 0;
        long g = Gcd(a, b);
        ulong ua = a < 0 ? (ulong)(-(a + 1)) + 1 : (ulong)a;
        ulong ub = b < 0 ? (ulong)(-(b + 1)) + 1 : (ulong)b;
        return (long)((Int128)(ua / (ulong)g) * ub);
    }

    /// <summary>
    /// 非負整数 <paramref name="n"/> の整数平方根 <c>floor(sqrt(n))</c> を返します。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(1)</c></para>
    /// <para>浮動小数点数（<see cref="double"/>）の精度限界（53bit）による誤差を完全に排除した正確な値を返します。</para>
    /// </remarks>
    /// <param name="n">非負整数 (<c>n &gt;= 0</c>)</param>
    /// <returns><c>k * k &lt;= n</c> を満たす最大の非負整数 <c>k</c></returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n"/> が負の場合にスローされます。</exception>
    public static long ISqrt(long n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "n must be non-negative.");
        if (n == 0) return 0;
        long x0 = (long)Math.Sqrt(n);
        while ((Int128)(x0 + 1) * (x0 + 1) <= n) x0++;
        while ((Int128)x0 * x0 > n) x0--;
        return x0;
    }

    /// <summary>
    /// 負の数にも安全な正の剰余 <c>(a mod m + m) mod m</c> を計算します。
    /// </summary>
    /// <param name="a">割られる数</param>
    /// <param name="m">法 (<c>m &gt; 0</c>)</param>
    /// <returns><c>0 &lt;= result &lt; m</c> の範囲にある整数</returns>
    public static long Mod(long a, long m)
    {
        long res = a % m;
        if (res < 0) res += m;
        return res;
    }

    /// <summary>
    /// 繰り返し二乗法により <c>(a^b) mod mod</c> を高速に計算します。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(log b)</c></para>
    /// <para>負の底 <paramref name="a"/> や <paramref name="mod"/> = 1 の境界条件にも対応しています。</para>
    /// <para>内部で <see cref="Int128"/> による乗算を行っているため、<c>mod &lt;= 10^18</c> の巨大な法でも 64bit 整数のオーバーフローなしに安全に計算できます。</para>
    /// </remarks>
    /// <param name="a">底</param>
    /// <param name="b">指数 (<c>b &gt;= 0</c>)</param>
    /// <param name="mod">法 (<c>mod &gt;= 1</c>)</param>
    /// <returns><c>(a^b) mod mod</c></returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="b"/> が負、または <paramref name="mod"/> が 1 未満の場合にスローされます。</exception>
    public static long ModPow(long a, long b, long mod)
    {
        if (mod <= 0) throw new ArgumentOutOfRangeException(nameof(mod), "mod must be positive.");
        if (b < 0) throw new ArgumentOutOfRangeException(nameof(b), "exponent b must be non-negative.");
        if (mod == 1) return 0;

        long res = 1;
        a = Mod(a, mod);
        while (b > 0)
        {
            if ((b & 1) == 1) res = (long)((Int128)res * a % mod);
            a = (long)((Int128)a * a % mod);
            b >>= 1;
        }
        return res;
    }

    /// <summary>
    /// 拡張ユークリッド互除法を用いて、一次不定方程式 <c>a * x + b * y = gcd(a, b)</c> を満たす整数解 <c>(x, y)</c> を求めます。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(log(min(|a|, |b|)))</c></para>
    /// <para>戻り値として常に非負の最大公約数 <c>gcd(a, b)</c> を返します。</para>
    /// </remarks>
    /// <param name="a">整数 a</param>
    /// <param name="b">整数 b</param>
    /// <param name="x">求めた整数解 x</param>
    /// <param name="y">求めた整数解 y</param>
    /// <returns><paramref name="a"/> と <paramref name="b"/> の最大公約数 <c>gcd(a, b)</c></returns>
    public static long ExtGcd(long a, long b, out long x, out long y)
    {
        if (b == 0)
        {
            x = a < 0 ? -1 : 1;
            y = 0;
            return a < 0 ? unchecked(-a) : a;
        }

        long x0 = 1, y0 = 0;
        long x1 = 0, y1 = 1;
        long a0 = a, b0 = b;

        while (b0 != 0)
        {
            long q = a0 / b0;
            long r = a0 % b0;
            a0 = b0;
            b0 = r;

            long tx = x0 - q * x1;
            x0 = x1;
            x1 = tx;

            long ty = y0 - q * y1;
            y0 = y1;
            y1 = ty;
        }

        if (a0 < 0)
        {
            a0 = unchecked(-a0);
            x0 = -x0;
            y0 = -y0;
        }

        x = x0;
        y = y0;
        return a0;
    }

    /// <summary>
    /// 法 <paramref name="mod"/> における <paramref name="a"/> のモジュラ逆数 <c>a^(-1) mod mod</c> を返します。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(log mod)</c></para>
    /// <para><paramref name="a"/> と <paramref name="mod"/> が互いに素（<c>gcd(a, mod) == 1</c>）である必要があります。<paramref name="mod"/> が素数である必要はありません。</para>
    /// </remarks>
    /// <param name="a">逆数を求める整数</param>
    /// <param name="mod">法 (<c>mod &gt;= 2</c>)</param>
    /// <returns><c>0 &lt;= x &lt; mod</c> かつ <c>(a * x) % mod == 1</c> を満たす整数 <c>x</c></returns>
    /// <exception cref="InvalidOperationException"><paramref name="a"/> と <paramref name="mod"/> が互いに素でない場合にスローされます。</exception>
    public static long ModInv(long a, long mod)
    {
        long g = ExtGcd(a, mod, out long x, out _);
        if (g != 1)
        {
            throw new InvalidOperationException($"Modular inverse does not exist for {a} modulo {mod} (gcd = {g}).");
        }
        return Mod(x, mod);
    }

    /// <summary>
    /// 法 <paramref name="mod"/> における除算 <c>(a / b) mod mod</c> （すなわち <c>(a * b^(-1)) mod mod</c>）を計算します。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(log mod)</c></para>
    /// </remarks>
    /// <param name="a">分子</param>
    /// <param name="b">分母 (<c>gcd(b, mod) == 1</c>)</param>
    /// <param name="mod">法</param>
    /// <returns><c>(a / b) mod mod</c></returns>
    public static long ModDiv(long a, long b, long mod)
    {
        return (long)((Int128)Mod(a, mod) * ModInv(b, mod) % mod);
    }

    /// <summary>
    /// Miller-Rabin 素数判定法を用いて、整数 <paramref name="n"/> が素数であるかを判定します。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(k log^3 n)</c> （実質的に数マイクロ秒以内）</para>
    /// <para><c>n &lt; 2^64</c> の範囲において決定論的に正確な判定を行います（確率的ではなく 100% 正しい判定を返します）。</para>
    /// </remarks>
    /// <param name="n">判定対象の整数</param>
    /// <returns><paramref name="n"/> が素数であれば <c>true</c>、それ以外は <c>false</c></returns>
    public static bool IsPrime(long n)
    {
        if (n <= 1) return false;
        if (n == 2 || n == 3 || n == 5 || n == 7) return true;
        if (n % 2 == 0 || n % 3 == 0 || n % 5 == 0 || n % 7 == 0) return false;
        if (n < 121) return n > 1;

        long d = n - 1;
        int s = 0;
        while ((d & 1) == 0)
        {
            d >>= 1;
            s++;
        }

        // 2^64 未満で決定的に判定可能な底の集合
        ReadOnlySpan<long> bases = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37];
        foreach (long a in bases)
        {
            if (n <= a) break;
            long x = ModPow(a, d, n);
            if (x == 1 || x == n - 1) continue;

            bool composite = true;
            for (int r = 1; r < s; r++)
            {
                x = (long)((Int128)x * x % n);
                if (x == n - 1)
                {
                    composite = false;
                    break;
                }
            }
            if (composite) return false;
        }
        return true;
    }

    /// <summary>
    /// 整数 <paramref name="n"/> を素因数分解し、(素因数, 指数) のペアを素因数の昇順で返します。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(sqrt(n))</c></para>
    /// <para>例: <c>n = 12</c> のとき <c>[(2, 2), (3, 1)]</c> を返します。</para>
    /// </remarks>
    /// <param name="n">素因数分解する正整数 (<c>n &gt;= 1</c>)</param>
    /// <returns>素因数とその個数のリスト</returns>
    public static List<(long Prime, int Count)> Factorize(long n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n must be positive.");
        var res = new List<(long Prime, int Count)>();

        for (long p = 2; p * p <= n; p += (p == 2 ? 1 : 2))
        {
            if (n % p == 0)
            {
                int cnt = 0;
                while (n % p == 0)
                {
                    cnt++;
                    n /= p;
                }
                res.Add((p, cnt));
            }
        }
        if (n > 1) res.Add((n, 1));
        return res;
    }

    /// <summary>
    /// 整数 <paramref name="n"/> の正の約数をすべて列挙し、昇順にソートして返します。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(sqrt(n) + d(n) log(d(n)))</c> ここで <c>d(n)</c> は約数の個数</para>
    /// </remarks>
    /// <param name="n">約数を求める正整数 (<c>n &gt;= 1</c>)</param>
    /// <returns>正の約数の昇順リスト</returns>
    public static List<long> GetDivisors(long n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n must be positive.");
        var divs = new List<long>();
        for (long i = 1; i * i <= n; i++)
        {
            if (n % i == 0)
            {
                divs.Add(i);
                if (i * i != n) divs.Add(n / i);
            }
        }
        divs.Sort();
        return divs;
    }

    /// <summary>
    /// オイラーのトーシェント関数 <c>phi(n)</c>（<paramref name="n"/> 以下で <paramref name="n"/> と互いに素な 1 以上の整数の個数）を計算します。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(sqrt(n))</c></para>
    /// </remarks>
    /// <param name="n">正整数 (<c>n &gt;= 1</c>)</param>
    /// <returns><paramref name="n"/> と互いに素な整数の個数</returns>
    public static long EulerPhi(long n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n must be positive.");
        long res = n;
        for (long p = 2; p * p <= n; p += (p == 2 ? 1 : 2))
        {
            if (n % p == 0)
            {
                while (n % p == 0) n /= p;
                res -= res / p;
            }
        }
        if (n > 1) res -= res / n;
        return res;
    }

    /// <summary>
    /// 整数 <paramref name="n"/> の各桁の総和（Digit Sum）を計算します。
    /// </summary>
    /// <param name="n">対象の整数</param>
    /// <param name="radix">基数 (デフォルト 10)</param>
    /// <returns>各桁の総和</returns>
    public static long DigitSum(long n, int radix = 10)
    {
        if (radix < 2) throw new ArgumentOutOfRangeException(nameof(radix), "radix must be >= 2.");
        ulong un = n < 0 ? (ulong)(-(n + 1)) + 1 : (ulong)n;
        long sum = 0;
        while (un > 0)
        {
            sum += (long)(un % (ulong)radix);
            un /= (ulong)radix;
        }
        return sum;
    }
    #endregion
    #region Advanced Math Algorithm Functions
    /// <summary>
    /// <c>sum_{i=0}^{n-1} floor((a * i + b) / m)</c> を高速に計算します (AtCoder Library 準拠)。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(log(n + m + a + b))</c></para>
    /// <para>直線 <c>y = (a/m)x + (b/m)</c> の下側にある格子点の個数を求める問題などに適用できます。</para>
    /// </remarks>
    /// <param name="n">項数 (<c>n &gt;= 0</c>)</param>
    /// <param name="m">法・分母 (<c>m &gt;= 1</c>)</param>
    /// <param name="a">傾きの分子 (<c>a &gt;= 0</c>)</param>
    /// <param name="b">切片の分子 (<c>b &gt;= 0</c>)</param>
    /// <returns><c>sum_{i=0}^{n-1} floor((a * i + b) / m)</c> の値</returns>
    public static long FloorSum(long n, long m, long a, long b)
    {
        if (n <= 0) return 0;
        if (m <= 0) throw new ArgumentOutOfRangeException(nameof(m), "m must be positive.");
        if (a < 0 || b < 0) throw new ArgumentOutOfRangeException("a and b must be non-negative.");

        long ans = 0;
        if (a >= m)
        {
            ans += (n - 1) * n / 2 * (a / m);
            a %= m;
        }
        if (b >= m)
        {
            ans += n * (b / m);
            b %= m;
        }

        long yMax = (a * n + b) / m;
        long xMax = yMax * m - b;
        if (yMax == 0) return ans;

        ans += (n - (xMax + a - 1) / a) * yMax;
        ans += FloorSum(yMax, a, m, (a - xMax % a) % a);
        return ans;
    }

    /// <summary>
    /// 中国剰余定理 (Chinese Remainder Theorem, CRT) を用いて連立合同式 <c>x = r[i] (mod m[i])</c> の最小非負解を求めます (ACL 準拠)。
    /// </summary>
    /// <remarks>
    /// <para>計算量: <c>O(n log(lcm(m)))</c></para>
    /// <para><paramref name="m"/> の各要素が互いに素でない場合でも正しく動作します。解が存在しない場合は <c>false</c> を返します。</para>
    /// <para>空の配列が渡された場合は <c>x = 0 (mod 1)</c> を返します。</para>
    /// </remarks>
    /// <param name="r">余りの配列</param>
    /// <param name="m">法の配列 (<c>m[i] &gt;= 1</c>)</param>
    /// <param name="rem">求めた解 <c>x</c> (<c>0 &lt;= rem &lt; mod</c>)</param>
    /// <param name="mod">全体の法 <c>lcm(m_0, m_1, ...)</c></param>
    /// <returns>連立合同式を満たす解が存在すれば <c>true</c>、存在しなければ <c>false</c></returns>
    public static bool Crt(long[] r, long[] m, out long rem, out long mod)
    {
        if (r.Length != m.Length) throw new ArgumentException("Arrays r and m must have the same length.");
        int n = r.Length;
        long r0 = 0, m0 = 1;

        for (int i = 0; i < n; i++)
        {
            if (m[i] <= 0) throw new ArgumentOutOfRangeException(nameof(m), "Moduli must be positive.");
            long r1 = Mod(r[i], m[i]);
            long m1 = m[i];

            if (m0 < m1)
            {
                (r0, r1) = (r1, r0);
                (m0, m1) = (m1, m0);
            }

            if (m0 % m1 == 0)
            {
                if (r0 % m1 != r1)
                {
                    rem = 0;
                    mod = 0;
                    return false;
                }
                continue;
            }

            long g = ExtGcd(m0, m1, out long im, out _);
            long u1 = m1 / g;
            if ((r1 - r0) % g != 0)
            {
                rem = 0;
                mod = 0;
                return false;
            }

            long diff = (r1 - r0) / g;
            long x = (long)((Int128)diff % u1 * (im % u1) % u1);
            if (x < 0) x += u1;
            r0 = (long)((Int128)r0 + (Int128)x * m0);
            m0 *= u1;
            if (r0 < 0) r0 += m0;
        }

        rem = r0;
        mod = m0;
        return true;
    }
    #endregion
}
#endregion
#region PrimeSieve
/// <summary>
/// エラトステネスの篩および最小素因数（SPF: Smallest Prime Factor）配列を用いた高速素数ユーティリティクラス。
/// 前計算 <c>O(N)</c> により、<c>N</c> 以下の素数判定・素数列挙およびクエリ <c>O(log X)</c> での超高速素因数分解・約数列挙を提供します。
/// </summary>
/// <example>
/// <code>
/// var sieve = new PrimeSieve(1_000_000);
/// bool isP = sieve.IsPrime(999983); // O(1)
/// var factors = sieve.Factorize(123456); // O(log X)
/// var divisors = sieve.GetDivisors(123456); // 高速約数列挙
/// </code>
/// </example>
public class PrimeSieve
{
    private readonly int[] _minFactor;
    private readonly List<int> _primes;

    /// <summary>
    /// 構築された素数の最大値 <c>N</c> を取得します。
    /// </summary>
    public int MaxN { get; }

    /// <summary>
    /// <c>MaxN</c> 以下の素数の昇順リストを取得します。
    /// </summary>
    public IReadOnlyList<int> Primes => _primes;

    /// <summary>
    /// 指定した上限 <paramref name="maxN"/> までの篩テーブルを構築します。
    /// </summary>
    /// <remarks>
    /// <para>時間計算量: <c>O(N log(log N))</c> または線形篩相当</para>
    /// <para>空間計算量: <c>O(N)</c></para>
    /// </remarks>
    /// <param name="maxN">前計算を行う最大値 (<c>maxN &gt;= 1</c>)</param>
    public PrimeSieve(int maxN)
    {
        MaxN = Math.Max(1, maxN);
        _minFactor = new int[MaxN + 1];
        _primes = new List<int>();

        for (int i = 2; i <= MaxN; i++)
        {
            if (_minFactor[i] == 0)
            {
                _minFactor[i] = i;
                _primes.Add(i);
            }
            foreach (int p in _primes)
            {
                if (p > _minFactor[i] || (long)i * p > MaxN) break;
                _minFactor[i * p] = p;
            }
        }
    }

    /// <summary>
    /// <paramref name="x"/> が素数かどうかを <c>O(1)</c> で判定します。
    /// </summary>
    /// <param name="x">判定対象の整数 (<c>0 &lt;= x &lt;= MaxN</c>)</param>
    /// <returns>素数であれば <c>true</c></returns>
    public bool IsPrime(int x)
    {
        if (x < 2 || x > MaxN) return false;
        return _minFactor[x] == x;
    }

    /// <summary>
    /// <paramref name="x"/> の最小素因数 (Smallest Prime Factor, SPF) を <c>O(1)</c> で取得します。
    /// </summary>
    /// <param name="x">整数 (<c>2 &lt;= x &lt;= MaxN</c>)</param>
    /// <returns><paramref name="x"/> を割り切る最小の素数</returns>
    public int GetMinFactor(int x)
    {
        if (x < 2 || x > MaxN) throw new ArgumentOutOfRangeException(nameof(x));
        return _minFactor[x];
    }

    /// <summary>
    /// <paramref name="x"/> を <c>O(log x)</c> で高速に素因数分解します。
    /// </summary>
    /// <param name="x">素因数分解する正整数 (<c>1 &lt;= x &lt;= MaxN</c>)</param>
    /// <returns>(素因数, 指数) の昇順ペアリスト</returns>
    public List<(int Prime, int Count)> Factorize(int x)
    {
        if (x < 1 || x > MaxN) throw new ArgumentOutOfRangeException(nameof(x));
        var factors = new List<(int Prime, int Count)>();
        while (x > 1)
        {
            int p = _minFactor[x];
            int cnt = 0;
            while (x % p == 0)
            {
                cnt++;
                x /= p;
            }
            factors.Add((p, cnt));
        }
        return factors;
    }

    /// <summary>
    /// <paramref name="x"/> の正の約数を高速に列挙し、昇順ソートして返します。
    /// </summary>
    /// <param name="x">約数を求める正整数 (<c>1 &lt;= x &lt;= MaxN</c>)</param>
    /// <returns>正の約数の昇順リスト</returns>
    public List<int> GetDivisors(int x)
    {
        var factors = Factorize(x);
        var divs = new List<int> { 1 };

        foreach (var (p, count) in factors)
        {
            int curSize = divs.Count;
            int pPow = 1;
            for (int c = 1; c <= count; c++)
            {
                pPow *= p;
                for (int i = 0; i < curSize; i++)
                {
                    divs.Add(divs[i] * pPow);
                }
            }
        }
        divs.Sort();
        return divs;
    }

    /// <summary>
    /// オイラーのトーシェント関数 <c>phi(x)</c> を <c>O(log x)</c> で計算します。
    /// </summary>
    /// <param name="x">正整数 (<c>1 &lt;= x &lt;= MaxN</c>)</param>
    /// <returns><paramref name="x"/> と互いに素な整数の個数</returns>
    public int EulerPhi(int x)
    {
        var factors = Factorize(x);
        int res = x;
        foreach (var (p, _) in factors)
        {
            res -= res / p;
        }
        return res;
    }

    /// <summary>
    /// メビウス関数値 <c>mu(x)</c> を <c>O(log x)</c> で計算します。
    /// </summary>
    /// <remarks>
    /// <para><c>x</c> が平方因子を持つ場合: 0</para>
    /// <para><c>x</c> が相異なる <c>k</c> 個の素数の積の場合: <c>(-1)^k</c></para>
    /// </remarks>
    /// <param name="x">正整数 (<c>1 &lt;= x &lt;= MaxN</c>)</param>
    /// <returns>メビウス関数値 (-1, 0, 1)</returns>
    public int Moebius(int x)
    {
        var factors = Factorize(x);
        foreach (var (_, count) in factors)
        {
            if (count > 1) return 0;
        }
        return (factors.Count % 2 == 0) ? 1 : -1;
    }
}
#endregion
#region ModCombination
/// <summary>
/// 素数 <c>Mod</c> に対する階乗および逆元階乗テーブルを前計算し、二項係数・順列・重複組み合わせ・カタラン数を <c>O(1)</c> で計算するクラス。
/// </summary>
/// <example>
/// <code>
/// var comb = new ModCombination(1_000_000, 998244353);
/// long c = comb.nCr(10, 3); // 10C3 mod 998244353
/// long p = comb.nPr(10, 3); // 10P3 mod 998244353
/// long h = comb.nHr(10, 3); // 10H3 mod 998244353
/// </code>
/// </example>
public class ModCombination
{
    private readonly long[] _fact;
    private readonly long[] _invFact;

    /// <summary>
    /// サポートする最大値 <c>N</c>
    /// </summary>
    public int MaxN { get; }

    /// <summary>
    /// 法とする素数
    /// </summary>
    public long Mod { get; }

    /// <summary>
    /// 指定した最大値 <paramref name="maxN"/> および素数 <paramref name="mod"/> で二項係数テーブルを初期化します。
    /// </summary>
    /// <remarks>
    /// <para>時間計算量: <c>O(N)</c>（乗算のみ、除算ゼロで最速）</para>
    /// <para>空間計算量: <c>O(N)</c>（単体逆元配列を廃止しメモリ 33% 削減）</para>
    /// <para><paramref name="mod"/> は素数である必要があります（デフォルト: 998244353）。</para>
    /// </remarks>
    /// <param name="maxN">計算可能な最大値 (<c>0 &lt;= maxN &lt; mod</c>)</param>
    /// <param name="mod">法とする素数（例: 998244353, 1000000007）</param>
    public ModCombination(int maxN, long mod = 998244353)
    {
        if (maxN < 0) throw new ArgumentOutOfRangeException(nameof(maxN));
        if (mod <= 1) throw new ArgumentOutOfRangeException(nameof(mod));
        if (maxN >= mod) throw new ArgumentOutOfRangeException(nameof(maxN), $"maxN ({maxN}) must be less than mod ({mod}).");

        MaxN = maxN;
        Mod = mod;

        _fact = new long[maxN + 1];
        _invFact = new long[maxN + 1];

        _fact[0] = 1;
        for (int i = 1; i <= maxN; i++)
        {
            _fact[i] = (long)((Int128)_fact[i - 1] * i % mod);
        }

        // 末尾の階乗逆元を 1 回だけ ModInv で計算
        _invFact[maxN] = MathUtil.ModInv(_fact[maxN], mod);

        // 末尾から先頭へ乗算のみで逆元階乗テーブルを O(N) 構築
        for (int i = maxN - 1; i >= 0; i--)
        {
            _invFact[i] = (long)((Int128)_invFact[i + 1] * (i + 1) % mod);
        }
    }

    /// <summary>
    /// <c>n!</c> を <c>O(1)</c> で返します。
    /// </summary>
    public long Factorial(int n)
    {
        if (n < 0 || n > MaxN) throw new ArgumentOutOfRangeException(nameof(n));
        return _fact[n];
    }

    /// <summary>
    /// <c>(n!)^(-1) mod mod</c> を <c>O(1)</c> で返します。
    /// </summary>
    public long InvFactorial(int n)
    {
        if (n < 0 || n > MaxN) throw new ArgumentOutOfRangeException(nameof(n));
        return _invFact[n];
    }

    /// <summary>
    /// <c>n^(-1) mod mod</c> を <c>O(1)</c> で返します。
    /// </summary>
    public long Inv(int n)
    {
        if (n <= 0 || n > MaxN) throw new ArgumentOutOfRangeException(nameof(n));
        return (long)((Int128)_invFact[n] * _fact[n - 1] % Mod);
    }

    /// <summary>
    /// 組み合わせの数 <c>nCr = n! / (r! * (n-r)!)</c> を <c>O(1)</c> で計算します。
    /// </summary>
    /// <param name="n">全体の個数 (<c>0 &lt;= n &lt;= MaxN</c>)</param>
    /// <param name="r">選ぶ個数</param>
    /// <returns><c>nCr mod Mod</c>（<c>r &lt; 0</c> または <c>r &gt; n</c> のときは 0）</returns>
    public long nCr(int n, int r)
    {
        if (r < 0 || r > n) return 0;
        if (n > MaxN) throw new ArgumentOutOfRangeException(nameof(n), $"n exceeds MaxN ({MaxN}).");
        long num = _fact[n];
        long den = (long)((Int128)_invFact[r] * _invFact[n - r] % Mod);
        return (long)((Int128)num * den % Mod);
    }

    /// <summary>
    /// 順列の数 <c>nPr = n! / (n-r)!</c> を <c>O(1)</c> で計算します。
    /// </summary>
    public long nPr(int n, int r)
    {
        if (r < 0 || r > n) return 0;
        if (n > MaxN) throw new ArgumentOutOfRangeException(nameof(n), $"n exceeds MaxN ({MaxN}).");
        return (long)((Int128)_fact[n] * _invFact[n - r] % Mod);
    }

    /// <summary>
    /// 重複組み合わせの数 <c>nHr = (n+r-1)Cr</c> を <c>O(1)</c> で計算します。
    /// </summary>
    public long nHr(int n, int r)
    {
        if (n < 0 || r < 0) return 0;
        if (n == 0 && r == 0) return 1;
        return nCr(n + r - 1, r);
    }

    /// <summary>
    /// 第 <paramref name="n"/> カタラン数 <c>C_n = (2n)! / ((n+1)! * n!)</c> を <c>O(1)</c> で計算します。
    /// </summary>
    /// <param name="n">インデックス (<c>0 &lt;= 2n &lt;= MaxN</c>)</param>
    /// <returns><c>C_n mod Mod</c></returns>
    public long Catalan(int n)
    {
        if (n < 0 || 2 * n > MaxN) throw new ArgumentOutOfRangeException(nameof(n));
        return (long)((Int128)nCr(2 * n, n) * Inv(n + 1) % Mod);
    }
}
#endregion
#region DefaultDict
/// <summary>
/// キーが存在しない場合に自動でデフォルト値を生成・登録・返却する辞書クラス (Python の defaultdict に相当)。
/// 出現回数のカウント (<c>dict[key]++</c>) や、グラフの隣接リスト構築 (<c>graph[u].Add(v)</c>) を簡潔かつ安全に記述できます。
/// </summary>
/// <typeparam name="TKey">辞書のキーの型。null 非許容型である必要があります。</typeparam>
/// <typeparam name="TValue">辞書の値の型。</typeparam>
/// <remarks>
/// <para>
/// 通常の <see cref="Dictionary{TKey, TValue}"/> では、存在しないキーにアクセスすると <see cref="KeyNotFoundException"/> が発生しますが、
/// 本クラスでは指定されたファクトリ関数またはデフォルト値を用いて自動的にキーと値を登録し、その値を返します。
/// </para>
/// <para>
/// <b>注意点 (重要):</b>
/// <c>var val = dict[key];</c> のようにインデクサで値を読み取るだけでもキーが辞書に追加され <see cref="Dictionary{TKey, TValue}.Count"/> が増加します。
/// キーを追加せずに値のみを確認したい場合は <see cref="GetOrDefault(TKey, TValue)"/> または <see cref="Dictionary{TKey, TValue}.TryGetValue(TKey, out TValue)"/> を使用してください。
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // 1. 出現回数のカウント (値型のデフォルト: 0)
/// var counts = new DefaultDict&lt;int, int&gt;();
/// counts[10]++; // counts[10] は 1 になる
/// 
/// // 2. グラフの隣接リスト (参照型はファクトリ関数を渡す)
/// var graph = new DefaultDict&lt;int, List&lt;int&gt;&gt;(() =&gt; new List&lt;int&gt;());
/// graph[1].Add(2);
/// graph[1].Add(3);
/// </code>
/// </example>
public class DefaultDict<TKey, TValue> : Dictionary<TKey, TValue> where TKey : notnull
{
    private readonly Func<TValue>? _defaultFactory;
    private readonly TValue _defaultValue;

    /// <summary>
    /// デフォルト値を生成するファクトリ関数を指定して、<see cref="DefaultDict{TKey, TValue}"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="defaultFactory">キーが存在しない場合に呼び出されるデフォルト値生成ファクトリ。</param>
    public DefaultDict(Func<TValue> defaultFactory) : base()
    {
        _defaultFactory = defaultFactory ?? throw new ArgumentNullException(nameof(defaultFactory));
        _defaultValue = default!;
    }

    /// <summary>
    /// 固定のデフォルト値を指定して、<see cref="DefaultDict{TKey, TValue}"/> の新しいインスタンスを初期化します。
    /// 値型 (int, long など) の場合は引数なしで呼び出すと <c>default(TValue)</c> (0 など) が使用されます。
    /// </summary>
    /// <param name="defaultValue">キーが存在しない場合に設定されるデフォルト値。</param>
    public DefaultDict(TValue defaultValue = default!) : base()
    {
        _defaultFactory = null;
        _defaultValue = defaultValue;
    }

    /// <summary>
    /// 初期容量とデフォルト値生成ファクトリを指定して、<see cref="DefaultDict{TKey, TValue}"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="capacity">辞書の初期容量。</param>
    /// <param name="defaultFactory">キーが存在しない場合に呼び出されるデフォルト値生成ファクトリ。</param>
    public DefaultDict(int capacity, Func<TValue> defaultFactory) : base(capacity)
    {
        _defaultFactory = defaultFactory ?? throw new ArgumentNullException(nameof(defaultFactory));
        _defaultValue = default!;
    }

    /// <summary>
    /// 初期容量とデフォルト値を指定して、<see cref="DefaultDict{TKey, TValue}"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="capacity">辞書の初期容量。</param>
    /// <param name="defaultValue">キーが存在しない場合に設定されるデフォルト値。</param>
    public DefaultDict(int capacity, TValue defaultValue = default!) : base(capacity)
    {
        _defaultFactory = null;
        _defaultValue = defaultValue;
    }

    /// <summary>
    /// 等値比較子とデフォルト値生成ファクトリを指定して、<see cref="DefaultDict{TKey, TValue}"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="comparer">キーの比較に使用する <see cref="IEqualityComparer{TKey}"/>。</param>
    /// <param name="defaultFactory">キーが存在しない場合に呼び出されるデフォルト値生成ファクトリ。</param>
    public DefaultDict(IEqualityComparer<TKey>? comparer, Func<TValue> defaultFactory) : base(comparer)
    {
        _defaultFactory = defaultFactory ?? throw new ArgumentNullException(nameof(defaultFactory));
        _defaultValue = default!;
    }

    /// <summary>
    /// 等値比較子とデフォルト値を指定して、<see cref="DefaultDict{TKey, TValue}"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="comparer">キーの比較に使用する <see cref="IEqualityComparer{TKey}"/>。</param>
    /// <param name="defaultValue">キーが存在しない場合に設定されるデフォルト値。</param>
    public DefaultDict(IEqualityComparer<TKey>? comparer, TValue defaultValue = default!) : base(comparer)
    {
        _defaultFactory = null;
        _defaultValue = defaultValue;
    }

    /// <summary>
    /// 初期容量、等値比較子、デフォルト値生成ファクトリを指定して、<see cref="DefaultDict{TKey, TValue}"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="capacity">辞書の初期容量。</param>
    /// <param name="comparer">キーの比較に使用する <see cref="IEqualityComparer{TKey}"/>。</param>
    /// <param name="defaultFactory">キーが存在しない場合に呼び出されるデフォルト値生成ファクトリ。</param>
    public DefaultDict(int capacity, IEqualityComparer<TKey>? comparer, Func<TValue> defaultFactory) : base(capacity, comparer)
    {
        _defaultFactory = defaultFactory ?? throw new ArgumentNullException(nameof(defaultFactory));
        _defaultValue = default!;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private TValue CreateDefault() => _defaultFactory != null ? _defaultFactory() : _defaultValue;

    /// <summary>
    /// 指定したキーに関連付けられている値を取得または設定します。
    /// 取得時にキーが存在しない場合、自動的にデフォルト値を登録して返します。
    /// </summary>
    /// <param name="key">取得または設定するキー。</param>
    /// <returns>指定したキーに関連付けられている値。キーが存在しなかった場合は生成されたデフォルト値。</returns>
    public new TValue this[TKey key]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ref var valRef = ref CollectionsMarshal.GetValueRefOrAddDefault(this, key, out var exists);
            if (!exists)
            {
                valRef = CreateDefault();
            }
            return valRef!;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => base[key] = value;
    }

    /// <summary>
    /// キーが存在しない場合に辞書へ追加することなく、指定したフォールバック値（または型のデフォルト値）を取得します。
    /// </summary>
    /// <param name="key">検索するキー。</param>
    /// <param name="fallback">キーが見つからなかった場合に返すフォールバック値。</param>
    /// <returns>キーが存在すればその値、存在しなければ <paramref name="fallback"/>。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [return: NotNullIfNotNull(nameof(fallback))]
    public TValue? GetOrDefault(TKey key, TValue? fallback = default)
    {
        return TryGetValue(key, out var val) ? val : fallback;
    }

    /// <summary>
    /// 内部テーブルへの 1 回のハッシュ探索で、指定したキーに対応する値の参照を取得（存在しなければデフォルト値を登録）します。
    /// 大量のインクリメントや値更新を極限まで高速に行いたい場合に使用します。
    /// </summary>
    /// <param name="key">対象のキー。</param>
    /// <param name="exists">キーが呼び出し前に既に存在していたかどうか。</param>
    /// <returns>値への参照 (ref)。</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue? GetValueRefOrAddDefault(TKey key, out bool exists)
    {
        ref var valRef = ref CollectionsMarshal.GetValueRefOrAddDefault(this, key, out exists);
        if (!exists)
        {
            valRef = CreateDefault();
        }
        return ref valRef;
    }
}
#endregion
#region Counter

/// <summary>
/// 要素の出現頻度カウントに特化したクラス (Python の collections.Counter に相当)。
/// <c>long</c> 単位でのカウント加算、最頻値・Top-K の取得、同率首位の全列挙、特定回数出現要素の抽出などを高速かつ直感的に行えます。
/// </summary>
/// <typeparam name="TKey">カウント対象の要素の型。</typeparam>
public class Counter<TKey> : DefaultDict<TKey, long> where TKey : notnull
{
    /// <summary>
    /// 空の <see cref="Counter{TKey}"/> インスタンスを初期化します。
    /// </summary>
    public Counter() : base(0L) { }

    /// <summary>
    /// 初期容量を指定して <see cref="Counter{TKey}"/> インスタンスを初期化します。
    /// </summary>
    /// <param name="capacity">初期容量。</param>
    public Counter(int capacity) : base(capacity, 0L) { }

    /// <summary>
    /// 指定したコレクションの各要素をカウントして <see cref="Counter{TKey}"/> インスタンスを初期化します。
    /// </summary>
    /// <param name="collection">集計対象のコレクション。</param>
    public Counter(IEnumerable<TKey> collection) : base(0L)
    {
        if (collection == null) throw new ArgumentNullException(nameof(collection));
        foreach (var item in collection)
        {
            Add(item, 1);
        }
    }

    /// <summary>
    /// 指定したキーの出現回数をインクリメント (1 加算) または指定量加算します。
    /// </summary>
    /// <param name="key">カウント対象のキー。</param>
    /// <param name="count">加算するカウント数 (デフォルト: 1)。</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public new void Add(TKey key, long count = 1)
    {
        ref var valRef = ref CollectionsMarshal.GetValueRefOrAddDefault(this, key, out _);
        valRef += count;
    }

    /// <summary>
    /// 全要素のカウント合計値を取得します。
    /// </summary>
    public long Total
    {
        get
        {
            long sum = 0;
            foreach (var val in Values) sum += val;
            return sum;
        }
    }

    /// <summary>
    /// 登録されている要素の中での最大出現回数を取得します。要素が 1 つも存在しない場合は 0 を返します。
    /// </summary>
    public long MaxCount
    {
        get
        {
            long max = 0;
            foreach (var val in Values)
            {
                if (val > max) max = val;
            }
            return max;
        }
    }

    /// <summary>
    /// 登録されている要素の中での最小出現回数 (0 より大きいもの) を取得します。該当要素が存在しない場合は 0 を返します。
    /// </summary>
    public long MinCount
    {
        get
        {
            long min = long.MaxValue;
            bool found = false;
            foreach (var val in Values)
            {
                if (val > 0 && val < min)
                {
                    min = val;
                    found = true;
                }
            }
            return found ? min : 0;
        }
    }

    /// <summary>
    /// 出現回数の多い順にソートされたキーと値のペアの配列を取得します (Python の Counter.most_common() に相当)。
    /// </summary>
    /// <param name="n">取得する最大件数 (Top-N)。null の場合は全要素を降順で返します。</param>
    /// <returns>出現回数の降順でソートされたペアの配列。</returns>
    public KeyValuePair<TKey, long>[] MostCommon(int? n = null)
    {
        var list = new KeyValuePair<TKey, long>[Count];
        int i = 0;
        foreach (var kvp in this)
        {
            list[i++] = kvp;
        }
        Array.Sort(list, (a, b) => b.Value.CompareTo(a.Value));

        if (n.HasValue && n.Value < list.Length)
        {
            var take = Math.Max(0, n.Value);
            var sub = new KeyValuePair<TKey, long>[take];
            Array.Copy(list, 0, sub, 0, take);
            return sub;
        }
        return list;
    }

    /// <summary>
    /// 最も出現回数の多いすべてのキーを取得します (同率1位が複数ある場合にすべて列挙)。
    /// </summary>
    /// <returns>最大頻度を持つキーのリスト。</returns>
    public List<TKey> GetAllMostCommon()
    {
        var result = new List<TKey>();
        long max = 0;
        foreach (var kvp in this)
        {
            if (kvp.Value > max)
            {
                max = kvp.Value;
                result.Clear();
                result.Add(kvp.Key);
            }
            else if (kvp.Value == max && max > 0)
            {
                result.Add(kvp.Key);
            }
        }
        return result;
    }

    /// <summary>
    /// 指定した出現回数と一致するすべてのキーを取得します。
    /// 例: 最頻値 - 1 の要素を探したい場合は <c>GetKeysByCount(counter.MaxCount - 1)</c> と指定します。
    /// </summary>
    /// <param name="targetCount">検索する出現回数。</param>
    /// <returns>出現回数が <paramref name="targetCount"/> に一致するキーのリスト。</returns>
    public List<TKey> GetKeysByCount(long targetCount)
    {
        var result = new List<TKey>();
        foreach (var kvp in this)
        {
            if (kvp.Value == targetCount)
            {
                result.Add(kvp.Key);
            }
        }
        return result;
    }

    /// <summary>
    /// 出現回数をキーとし、その出現回数を持つ要素のリストを値とする逆引き辞書 (出現回数ごとのグループ化) を作成します。
    /// </summary>
    /// <returns>出現回数からキーのリストへのマップ。</returns>
    public DefaultDict<long, List<TKey>> ToCountGroups()
    {
        var groups = new DefaultDict<long, List<TKey>>(() => new List<TKey>());
        foreach (var kvp in this)
        {
            groups[kvp.Value].Add(kvp.Key);
        }
        return groups;
    }
}
#endregion
