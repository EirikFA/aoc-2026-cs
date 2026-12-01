namespace Aoc2026.Solvers;

public class Day1 : Solver<long, long>
{
  protected override long ExpectedTest1 => 186276;

  protected override long ExpectedTest2 => 193050;

  protected override long Part1(string input)
  {
    return Count(input)
      .OrderByDescending(x => x.Count)
      .Take(3)
      .Aggregate(1L, (acc, next) => acc * next.Id);
  }

  protected override long Part2(string input)
  {
    return Count(input)
      .OrderBy(x => x.Count)
      .Take(3)
      .Aggregate(1L, (acc, next) => acc * next.Id);
  }

  private static IEnumerable<(int Id, int Count)> Count(string input)
  {
    var counts = new int[1000]; // Only 3-digit IDs
    foreach (var id in input.Split('\n').Select(int.Parse))
    {
      counts[id]++;
    }
    return counts.Index().Where(x => x.Item > 0);
  }
}
