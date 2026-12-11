using System.Diagnostics;

namespace Aoc2026.Solvers;

public class Day10 : Solver<long, long>
{
  protected override long ExpectedTest1 => 48384;

  protected override long ExpectedTest2 => 11424;

  protected override long Part1(string input)
  {
    var regions = Parse(input);
    long product = 1;
    foreach (var region in regions)
    {
      // Might as well try some LINQ query syntax
      var robots =
        from y in Enumerable.Range(0, region.Length)
        from x in Enumerable.Range(0, region[y].Length)
        where region[y][x] == '@'
        select new Coordinates(x, y);
      product *= robots.Sum(x => ShortestPath(region, x));
    }
    return product;
  }

  protected override long Part2(string input)
  {
    return 0;
  }

  private static string[][] Parse(string input)
  {
    return [.. input.Split("\n\n").Select(x => x.Split('\n'))];
  }

  private static int ShortestPath(string[] grid, Coordinates start)
  {
    Dictionary<Coordinates, int> distances = new() { [start] = 0 };
    Queue<Coordinates> queue = new([start]);
    while (queue.TryDequeue(out var current))
    {
      foreach (var offset in NeighbourOffsets)
      {
        var next = current + offset;
        if (grid[next.Y][next.X] == '#' || !distances.TryAdd(next, distances[current] + 1))
        {
          continue;
        }

        if (grid[next.Y][next.X] == 'S')
        {
          return distances[next];
        }

        queue.Enqueue(next);
      }
    }
    throw new UnreachableException();
  }

  private readonly record struct Coordinates(int X, int Y)
  {
    public static Coordinates operator +(Coordinates a, Coordinates b) => new(a.X + b.X, a.Y + b.Y);
  }

  private static readonly Coordinates[] NeighbourOffsets =
  [
    new(0, -1), new(1, 0), new(0, 1), new(-1, 0)
  ];
}
