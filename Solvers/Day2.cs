namespace Aoc2026.Solvers;

public class Day2 : Solver<int, int>
{
  protected override int ExpectedTest1 => 16;

  protected override int ExpectedTest2 => 32;

  private const string Colors = "roygbv";
  private static readonly int N = Colors.Length;
  private static readonly Dictionary<char, char[]> ColorsByDistance =
    Colors.ToDictionary(from => from, from =>
      Colors.OrderByDescending(to => Distance(from, to)).ToArray());

  protected override int Part1(string input)
  {
    return input.Prepend(Colors[0]).Zip(input, Distance).Sum();
  }

  protected override int Part2(string input)
  {
    Dictionary<char, int> counts = input.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
    var current = Colors[0];
    var sum = 0;
    for (var i = 0; i < input.Length; i++)
    {
      var to = ColorsByDistance[current].First(x => counts.GetValueOrDefault(x) > 0);
      sum += Distance(current, to);
      counts[to]--;
      current = to;
    }
    return sum;
  }

  private static int Distance(char from, char to)
  {
    if (to == from)
    {
      return N;
    }
    return (Colors.IndexOf(to) - Colors.IndexOf(from) + N) % N;
  }
}
