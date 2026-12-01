namespace Aoc2026;

public static class Day01
{
    private const int Take = 3;

    public static long Part1(IReadOnlyList<int> input) => Solve(input, descending: true);

    public static long Part2(IReadOnlyList<int> input) => Solve(input, descending: false);

    /// <summary>
    /// Counts how often each number occurs, picks the three most (part 1) or least (part 2)
    /// frequent numbers and multiplies them together.
    /// </summary>
    private static long Solve(IReadOnlyList<int> input, bool descending)
    {
        var counts = input.CountBy(x => x);

        var ordered = descending
            ? counts.OrderByDescending(c => c.Value)
            : counts.OrderBy(c => c.Value);

        var picked = ordered.Take(Take).ToArray();

        foreach (var (number, count) in picked)
        {
            Console.WriteLine($"{number} {count}");
        }

        return picked.Aggregate(1L, (product, c) => product * c.Key);
    }
}
