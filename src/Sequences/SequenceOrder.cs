namespace Competitive;

/// <summary>Keep string order independent of the machine's locale and ICU availability.</summary>
internal static class SequenceOrder<T>
{
    internal static readonly IComparer<T> Default = typeof(T) == typeof(string)
        ? (IComparer<T>)(object)StringComparer.Ordinal
        : Comparer<T>.Default;
}
