using Aoc2026;

var input = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "input.txt"))
    .Where(line => !string.IsNullOrWhiteSpace(line))
    .Select(int.Parse)
    .ToList();

Console.WriteLine($"Day 1 - Part 1: {Day01.Part1(input)}");
Console.WriteLine($"Day 1 - Part 2: {Day01.Part2(input)}");
