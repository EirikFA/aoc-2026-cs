using System.Collections.Immutable;

namespace Aoc2026.Solvers;

public class Day9 : Solver<long, long>
{
  protected override long ExpectedTest1 => 1853455;

  protected override long ExpectedTest2 => 2663193;

  protected override long Part1(string input)
  {
    var grid = Parse(input);
    char Tile(int y, int x) =>
      y >= 0 && y < grid.Length && x >= 0 && x < grid[0].Length ? grid[y][x] : '#';

    var changed = true;
    while (changed)
    {
      changed = false;
      for (var y = 0; y < grid.Length; y++)
      {
        for (var x = 0; x < grid[0].Length; x++)
        {
          if (grid[y][x] != '.')
          {
            continue;
          }

          var connects = Directions.None;
          var impossible = Directions.None;

          foreach (var (direction, opposite, dy, dx) in Neighbours)
          {
            var tile = Tile(y + dy, x + dx);
            if (tile == '.')
            {
              continue;
            }

            if (TraceConnections[tile].HasFlag(opposite))
            {
              connects |= direction;
            }
            else
            {
              impossible |= direction;
            }
          }

          var candidates = TraceConnections
            .Where(tc => tc.Key != '#' && (tc.Value & connects) == connects && (tc.Value & impossible) == Directions.None)
            .ToArray();
          if (candidates.Length == 1)
          {
            grid[y][x] = candidates[0].Key;
            changed = true;
          }
        }
      }
    }

    long sum = 0;
    for (var y = 0; y < grid.Length; y++)
    {
      for (var x = 0; x < grid[0].Length; x++)
      {
        if (Costs.TryGetValue(grid[y][x], out var cost))
        {
          sum += cost * (1 + y + 1000 * x);
        }
      }
    }

    return sum;
  }

  protected override long Part2(string input)
  {
    return 0;
  }

  private static char[][] Parse(string input)
  {
    return [.. input.Split('\n').Select(x => x.ToCharArray())];
  }

  [Flags] // TIL I learned C# has this attribute
  private enum Directions : short
  {
    None = 0,
    North = 1,
    East = 2,
    South = 4,
    West = 8,
  }

  private static readonly (Directions Direction, Directions Opposite, int Dy, int Dx)[] Neighbours =
  [
    (Directions.North, Directions.South, -1, 0),
    (Directions.East, Directions.West, 0, 1),
    (Directions.South, Directions.North, 1, 0),
    (Directions.West, Directions.East, 0, -1),
  ];

  private static readonly Dictionary<char, Directions> TraceConnections = new()
  {
    ['#'] = Directions.None,
    ['|'] = Directions.North | Directions.South,
    ['-'] = Directions.East | Directions.West,
    ['F'] = Directions.East | Directions.South,
    ['7'] = Directions.South | Directions.West,
    ['L'] = Directions.North | Directions.East,
    ['J'] = Directions.North | Directions.West,
  };

  private static readonly Dictionary<char, int> Costs = new()
  {
    ['|'] = 2,
    ['-'] = 3,
    ['F'] = 5,
    ['7'] = 7,
    ['L'] = 11,
    ['J'] = 13,
  };
}
