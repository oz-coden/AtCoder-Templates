using System.Runtime.CompilerServices;

internal static partial class Checks
{
    private static int _checks;

    public static void Main(string[] args)
    {
        if (args.Length != 0)
        {
            bool strict = args[0] switch
            {
                "normal" => false,
                "invariant-checked" => true,
                _ => throw new ArgumentException("Unknown test profile.")
            };
            AppContext.TryGetSwitch("System.Globalization.Invariant", out bool invariant);
            int limit = int.MaxValue;
            bool overflow = false;
            try { _ = limit + 1; }
            catch (OverflowException) { overflow = true; }
            if (strict != invariant || strict != overflow)
                throw new InvalidOperationException($"Unexpected profile: invariant={invariant}, checked={overflow}");
        }
        Run(nameof(Compatibility), Compatibility);
        Run(nameof(InputOutput), InputOutput);
        Run(nameof(Collections), Collections);
        Run(nameof(Arithmetic), Arithmetic);
        Run(nameof(DisjointSets), DisjointSets);
        Run(nameof(Ranges), Ranges);
        Run(nameof(Graphs), Graphs);
        Run(nameof(Sequences), Sequences);
        Console.WriteLine($"PASS {_checks} assertions");
    }

    private static void Run(string name, Action check)
    {
        int before = _checks;
        check();
        Console.WriteLine($"{name}: {_checks - before}");
    }

    private static void Equal<T>(T expected, T actual, [CallerArgumentExpression(nameof(actual))] string? where = null)
    {
        _checks++;
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"{where}: expected {expected}, got {actual}");
    }

    private static void Items<T>(IEnumerable<T> expected, IEnumerable<T> actual,
        [CallerArgumentExpression(nameof(actual))] string? where = null)
    {
        _checks++;
        if (!expected.SequenceEqual(actual)) throw new Exception($"{where}: different sequences");
    }

    private static void Throws<T>(Action action, [CallerArgumentExpression(nameof(action))] string? where = null)
        where T : Exception
    {
        _checks++;
        try { action(); }
        catch (T) { return; }
        throw new Exception($"{where}: expected {typeof(T).Name}");
    }
}
