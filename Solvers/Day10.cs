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
      var shelters = FindSymbol(region, 'S');
      var shelterDistances = Distances(region, shelters);
      var robots = FindSymbol(region, '@');
      product *= robots.Sum(x => shelterDistances[x]);
    }
    return product;
  }

  protected override long Part2(string input)
  {
    var regions = Parse(input);
    long product = 1;
    foreach (var region in regions)
    {
      var shelters = FindSymbol(region, 'S');
      var shelterDistances = Distances(region, shelters);
      var robots = FindSymbol(region, '@');
      product *= ShortestBroadcast(region, [.. robots], shelterDistances);
    }
    return product;
  }

  private static string[][] Parse(string input)
  {
    return [.. input.Split("\n\n").Select(x => x.Split('\n'))];
  }

  private static IEnumerable<Coordinates> FindSymbol(string[] grid, char symbol) =>
    from y in Enumerable.Range(0, grid.Length)
    from x in Enumerable.Range(0, grid[y].Length)
    where grid[y][x] == symbol
    select new Coordinates(x, y);

  private static Dictionary<Coordinates, int> Distances(
    string[] grid,
    IEnumerable<Coordinates> starts)
  {
    var distances = starts.ToDictionary(x => x, _ => 0);
    Queue<Coordinates> queue = new(starts);
    while (queue.TryDequeue(out var current))
    {
      foreach (var offset in NeighbourOffsets)
      {
        var next = current + offset;
        if (grid[next.Y][next.X] != '#' && distances.TryAdd(next, distances[current] + 1))
        {
          queue.Enqueue(next);
        }
      }
    }
    return distances;
  }

  // No, I did not come up with the idea of using A* myself (but I wrote the implementation)
  private static int ShortestBroadcast(
    string[] grid,
    Coordinates[] starts,
    Dictionary<Coordinates, int> shelterDistances)
  {
    static string Key(Coordinates[] positions) => string.Join(':', positions);
    int Heuristic(Coordinates[] positions) => positions.Max(x => shelterDistances[x]);

    Dictionary<string, int> distances = new() { [Key(starts)] = 0 };
    PriorityQueue<(Coordinates[] Positions, int Distance), int> queue = new();
    queue.Enqueue((starts, 0), Heuristic(starts));
    while (queue.TryDequeue(out var current, out var heuristic))
    {
      if (current.Positions.All(x => grid[x.Y][x.X] == 'S'))
      {
        return current.Distance;
      }

      var nextDistance = current.Distance + 1;
      foreach (var offset in NeighbourOffsets)
      {
        var next = current.Positions
          .Select(x => x + offset)
          .Select((x, i) => grid[x.Y][x.X] == '#' ? current.Positions[i] : x)
          .ToArray();
        var key = Key(next);
        if (distances.TryGetValue(key, out var best) && best <= nextDistance)
        {
          continue;
        }

        distances[key] = nextDistance;
        queue.Enqueue((next, nextDistance), nextDistance + Heuristic(next));
      }
    }
    throw new UnreachableException();
  }

  private readonly record struct Coordinates(int X, int Y)
  {
    public override string ToString() => $"{X},{Y}";

    public static Coordinates operator +(Coordinates a, Coordinates b) => new(a.X + b.X, a.Y + b.Y);
  }

  private static readonly Coordinates[] NeighbourOffsets =
  [
    new(0, -1), new(1, 0), new(0, 1), new(-1, 0)
  ];
}
