using System.Diagnostics;

namespace Aoc2026.Solvers;

public abstract class Solver
{
  public abstract void Run(string testInputPart1, string testInputPart2, string input);
}

public abstract class Solver<T1, T2> : Solver where T1 : notnull where T2 : notnull
{
  protected abstract T1 ExpectedTest1 { get; }
  protected abstract T2 ExpectedTest2 { get; }

  protected abstract T1 Part1(string input);
  protected abstract T2 Part2(string input);

  public override void Run(string testInputPart1, string testInputPart2, string input)
  {
    Check("Test part 1", Part1(testInputPart1), ExpectedTest1);
    long start1 = Stopwatch.GetTimestamp();
    Console.WriteLine($"Part 1: {Part1(input)} ({Stopwatch.GetElapsedTime(start1).TotalMilliseconds:F2} ms)");

    Check("Test part 2", Part2(testInputPart2), ExpectedTest2);
    long start2 = Stopwatch.GetTimestamp();
    Console.WriteLine($"Part 2: {Part2(input)} ({Stopwatch.GetElapsedTime(start2).TotalMilliseconds:F2} ms)");
  }

  private static void Check<T>(string name, T actual, T expected) where T : notnull
  {
    if (!actual.Equals(expected))
    {
      throw new Exception($"{name}: actual {actual}, expected {expected}");
    }
  }
}
