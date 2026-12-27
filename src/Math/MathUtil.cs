namespace Competitive;

public static class MathUtil
{
    public static long Gcd(long a, long b)
    {
        Int128 u = Int128.Abs(a), v = Int128.Abs(b);
        while (v != 0) (u, v) = (v, u % v);
        return checked((long)u);
    }

    public static long Lcm(long a, long b)
    {
        if (a == 0 || b == 0) return 0;
        return checked((long)Int128.Abs((Int128)a / Gcd(a, b) * b));
    }

    public static long ISqrt(long n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "n must be non-negative.");
        if (n == 0) return 0;
        long x0 = (long)Math.Sqrt(n);
        while ((Int128)(x0 + 1) * (x0 + 1) <= n) x0++;
        while ((Int128)x0 * x0 > n) x0--;
        return x0;
    }

    public static long Mod(long a, long m)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(m);
        long res = a % m;
        if (res < 0) res += m;
        return res;
    }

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

    public static long ExtGcd(long a, long b, out long x, out long y)
    {
        Int128 u = a, v = b, ux = 1, vx = 0, uy = 0, vy = 1;
        while (v != 0)
        {
            Int128 q = u / v;
            (u, v) = (v, u % v);
            (ux, vx) = (vx, ux - q * vx);
            (uy, vy) = (vy, uy - q * vy);
        }
        x = checked((long)(u < 0 ? -ux : ux));
        y = checked((long)(u < 0 ? -uy : uy));
        return checked((long)Int128.Abs(u));
    }

    public static long ModInv(long a, long mod)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mod);
        long g = ExtGcd(a, mod, out long x, out _);
        if (g != 1)
        {
            throw new InvalidOperationException($"Modular inverse does not exist for {a} modulo {mod} (gcd = {g}).");
        }
        return Mod(x, mod);
    }

    public static long ModDiv(long a, long b, long mod)
    {
        return (long)((Int128)Mod(a, mod) * ModInv(b, mod) % mod);
    }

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

    public static List<(long Prime, int Count)> Factorize(long n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n must be positive.");
        var res = new List<(long Prime, int Count)>();
        if (IsPrime(n)) { res.Add((n, 1)); return res; }
        for (long p = 2; p <= n / p; p += (p == 2 ? 1 : 2))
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

    public static List<long> GetDivisors(long n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n must be positive.");
        var divs = new List<long> { 1 };
        foreach (var (p, count) in Factorize(n))
        {
            int size = divs.Count;
            long power = 1;
            for (int c = 1; c <= count; c++)
            {
                power *= p;
                for (int i = 0; i < size; i++) divs.Add(divs[i] * power);
            }
        }
        divs.Sort();
        return divs;
    }

    public static long EulerPhi(long n)
    {
        long answer = n;
        foreach (var (p, _) in Factorize(n)) answer -= answer / p;
        return answer;
    }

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

    public static long FloorSum(long n, long m, long a, long b)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(m);
        ArgumentOutOfRangeException.ThrowIfNegative(a);
        ArgumentOutOfRangeException.ThrowIfNegative(b);
        Int128 sum = 0;
        while (n > 0)
        {
            // Extract whole multiples, then count the remaining terms by column.
            checked
            {
                sum += (Int128)n * (n - 1) / 2 * (a / m) + (Int128)n * (b / m);
            }
            a %= m;
            b %= m;
            Int128 top = (Int128)a * n + b;
            if (top < m) break;
            n = (long)(top / m);
            b = (long)(top % m);
            (a, m) = (m, a);
        }
        return checked((long)sum);
    }

    public static bool Crt(long[] r, long[] m, out long rem, out long mod)
    {
        ArgumentNullException.ThrowIfNull(r);
        ArgumentNullException.ThrowIfNull(m);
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
            r0 = checked(r0 + x * m0);
            m0 = checked(m0 * u1);
        }
        rem = r0;
        mod = m0;
        return true;
    }
}
