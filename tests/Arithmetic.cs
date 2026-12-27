using System.Numerics;

internal static partial class Checks
{
    private static void Arithmetic()
    {
        Equal(0L, MathUtil.Gcd(0, 0));
        Equal(1L, MathUtil.ExtGcd(long.MinValue, -1, out _, out _));
        Throws<OverflowException>(() => MathUtil.Gcd(long.MinValue, 0));
        Throws<OverflowException>(() => MathUtil.Lcm(long.MaxValue, 2));
        Throws<ArgumentOutOfRangeException>(() => MathUtil.Mod(1, 0));
        Throws<InvalidOperationException>(() => MathUtil.ModInv(4, 6));
        Equal(3L, MathUtil.ModDiv(1, 2, 5));
        Equal(1L, MathUtil.DigitSum(long.MinValue, 2));
        Equal(3037000499L, MathUtil.ISqrt(long.MaxValue));
        Equal(7999999998000000000L, MathUtil.FloorSum(4000000000, 1, 1, 0));
        Equal(1L, MathUtil.FloorSum(2, long.MaxValue, long.MaxValue - 1, 1));
        Throws<OverflowException>(() => MathUtil.FloorSum(long.MaxValue, 1, long.MaxValue, 0));
        Throws<OverflowException>(() => MathUtil.Crt([0, 0], [long.MaxValue, 2], out _, out _));
        var rng = new Random(328);
        for (int i = 0; i < 4000; i++)
        {
            long a = rng.NextInt64(long.MinValue, long.MaxValue);
            long b = rng.NextInt64(long.MinValue, long.MaxValue);
            long g = (long)BigInteger.GreatestCommonDivisor(a, b);
            Equal(g, MathUtil.Gcd(a, b));
            Equal(g, MathUtil.ExtGcd(a, b, out long x, out long y));
            Equal((BigInteger)g, (BigInteger)a * x + (BigInteger)b * y);
            int n = rng.Next(30), m = rng.Next(1, 30);
            int u = rng.Next(1000), v = rng.Next(1000);
            long expected = Enumerable.Range(0, n).Sum(j => ((long)u * j + v) / m);
            Equal(expected, MathUtil.FloorSum(n, m, u, v));
            long modulus = rng.NextInt64(1, long.MaxValue);
            BigInteger pow = BigInteger.ModPow(a, n, modulus);
            Equal((long)((pow + modulus) % modulus), MathUtil.ModPow(a, n, modulus));
            int p = rng.Next(1, 20), q = rng.Next(1, 20);
            int first = Enumerable.Range(0, p * q).FirstOrDefault(j => (j - u) % p == 0 && (j + v) % q == 0, -1);
            bool ok = MathUtil.Crt([u, -v], [p, q], out long rem, out long mod);
            Equal(first >= 0, ok);
            Equal(ok ? first : 0L, rem);
            Equal(ok ? MathUtil.Lcm(p, q) : 0L, mod);
        }

        var sieve = new PrimeSieve(1500);
        Throws<ArgumentOutOfRangeException>(() => sieve.IsPrime(1501));
        for (int n = 1; n <= sieve.MaxN; n++)
        {
            int[] divisors = Enumerable.Range(1, n).Where(k => n % k == 0).ToArray();
            Equal(divisors.Length == 2, sieve.IsPrime(n));
            Equal(divisors.Length == 2, MathUtil.IsPrime(n));
            Items(divisors, sieve.GetDivisors(n));
            Items(divisors.Select(x => (long)x), MathUtil.GetDivisors(n));
            Items(sieve.Factorize(n).Select(f => ((long)f.Prime, f.Count)), MathUtil.Factorize(n));
            Equal((long)sieve.EulerPhi(n), MathUtil.EulerPhi(n));
            Equal(n == 1 ? 1 : 0, divisors.Sum(sieve.Moebius));
        }
        Equal(1L, new ModCombination(0).Catalan(0));
        Equal(1L, new ModCombination(0).nHr(0, 0));
        Throws<InvalidOperationException>(() => new ModCombination(4, 8));
        var comb = new ModCombination(65, 101);
        for (int n = 0; n <= 60; n++)
        {
            BigInteger c = 1;
            for (int r = 0; r <= n; r++)
            {
                Equal((long)(c % 101), comb.nCr(n, r));
                Equal(comb.nCr(n, r) * comb.Factorial(r) % 101, comb.nPr(n, r));
                c = c * (n - r) / (r + 1);
            }
        }
        Equal(42L, comb.Catalan(5));
        Equal(15L, comb.nHr(3, 4));
    }
}
