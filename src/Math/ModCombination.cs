// Requires: MathUtil
namespace Competitive;

public sealed class ModCombination
{
    private readonly long[] _fact;
    private readonly long[] _invFact;

    public int MaxN { get; }

    public long Mod { get; }

    public ModCombination(int maxN, long mod = 998244353)
    {
        if (maxN < 0) throw new ArgumentOutOfRangeException(nameof(maxN));
        if (mod <= 1) throw new ArgumentOutOfRangeException(nameof(mod));
        if (maxN >= mod) throw new ArgumentOutOfRangeException(nameof(maxN), $"maxN ({maxN}) must be less than mod ({mod}).");
        MaxN = maxN;
        Mod = mod;
        _fact = new long[checked(maxN + 1)];
        _invFact = new long[checked(maxN + 1)];
        _fact[0] = 1;
        for (int i = 1; i <= maxN; i++)
        {
            _fact[i] = (long)((Int128)_fact[i - 1] * i % mod);
        }
        _invFact[maxN] = MathUtil.ModInv(_fact[maxN], mod);
        for (int i = maxN - 1; i >= 0; i--)
        {
            _invFact[i] = (long)((Int128)_invFact[i + 1] * (i + 1) % mod);
        }
    }

    public long Factorial(int n)
    {
        if (n < 0 || n > MaxN) throw new ArgumentOutOfRangeException(nameof(n));
        return _fact[n];
    }

    public long InvFactorial(int n)
    {
        if (n < 0 || n > MaxN) throw new ArgumentOutOfRangeException(nameof(n));
        return _invFact[n];
    }

    public long Inv(int n)
    {
        if (n <= 0 || n > MaxN) throw new ArgumentOutOfRangeException(nameof(n));
        return (long)((Int128)_invFact[n] * _fact[n - 1] % Mod);
    }

    public long nCr(int n, int r)
    {
        if (r < 0 || r > n) return 0;
        if (n > MaxN) throw new ArgumentOutOfRangeException(nameof(n), $"n exceeds MaxN ({MaxN}).");
        long num = _fact[n];
        long den = (long)((Int128)_invFact[r] * _invFact[n - r] % Mod);
        return (long)((Int128)num * den % Mod);
    }

    public long nPr(int n, int r)
    {
        if (r < 0 || r > n) return 0;
        if (n > MaxN) throw new ArgumentOutOfRangeException(nameof(n), $"n exceeds MaxN ({MaxN}).");
        return (long)((Int128)_fact[n] * _invFact[n - r] % Mod);
    }

    public long nHr(int n, int r)
    {
        if (n < 0 || r < 0) return 0;
        if (n == 0) return r == 0 ? 1 : 0;
        return nCr(checked(n - 1 + r), r);
    }

    public long Catalan(int n)
    {
        if (n == 0) return 1;
        if (n < 0 || n > MaxN / 2) throw new ArgumentOutOfRangeException(nameof(n));
        return (long)((Int128)nCr(2 * n, n) * Inv(n + 1) % Mod);
    }
}
