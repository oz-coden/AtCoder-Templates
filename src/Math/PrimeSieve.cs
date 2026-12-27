namespace Competitive;

public sealed class PrimeSieve
{
    private readonly int[] _minFactor;
    private readonly List<int> _primes;

    public int MaxN { get; }

    public IReadOnlyList<int> Primes { get; }

    public PrimeSieve(int maxN)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxN);
        MaxN = maxN;
        _minFactor = new int[checked(MaxN + 1)];
        _primes = new List<int>();
        Primes = _primes.AsReadOnly();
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

    public bool IsPrime(int x)
    {
        if (x > MaxN) throw new ArgumentOutOfRangeException(nameof(x));
        if (x < 2) return false;
        return _minFactor[x] == x;
    }

    public int GetMinFactor(int x)
    {
        if (x < 2 || x > MaxN) throw new ArgumentOutOfRangeException(nameof(x));
        return _minFactor[x];
    }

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
