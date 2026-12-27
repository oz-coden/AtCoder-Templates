namespace Competitive;

/// <summary>Linear-time string algorithms. All lengths and offsets count UTF-16 code units.</summary>
public static class StringAlgorithms
{
    public static int[] Z(ReadOnlySpan<char> text)
    {
        int n = text.Length;
        if (n == 0) return [];
        var z = new int[n];
        z[0] = n;
        for (int i = 1, left = 0, right = 0; i < n; i++)
        {
            if (i < right) z[i] = Math.Min(right - i, z[i - left]);
            while (i + z[i] < n && text[z[i]] == text[i + z[i]]) z[i]++;
            if (i + z[i] > right) (left, right) = (i, i + z[i]);
        }
        return z;
    }

    public static int[] PrefixFunction(ReadOnlySpan<char> text)
    {
        var prefix = new int[text.Length];
        for (int i = 1; i < text.Length; i++)
        {
            int j = prefix[i - 1];
            while (j > 0 && text[i] != text[j]) j = prefix[j - 1];
            if (text[i] == text[j]) j++;
            prefix[i] = j;
        }
        return prefix;
    }

    /// <summary>All matches, including overlaps. The empty pattern matches at all n+1 boundaries.</summary>
    public static int[] Kmp(ReadOnlySpan<char> text, ReadOnlySpan<char> pattern)
    {
        if (pattern.IsEmpty) return Enumerable.Range(0, text.Length + 1).ToArray();
        int[] prefix = PrefixFunction(pattern);
        var matches = new List<int>();
        for (int i = 0, j = 0; i < text.Length; i++)
        {
            while (j > 0 && text[i] != pattern[j]) j = prefix[j - 1];
            if (text[i] == pattern[j]) j++;
            if (j == pattern.Length)
            {
                matches.Add(i - j + 1);
                j = prefix[j - 1];
            }
        }
        return matches.ToArray();
    }
}
