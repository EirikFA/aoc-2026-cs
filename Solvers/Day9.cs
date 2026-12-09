using System.Collections.Immutable;
using System.Diagnostics;

namespace Aoc2026.Solvers;

public class Day9 : Solver<long, long>
{
  protected override long ExpectedTest1 => 1853455;

  protected override long ExpectedTest2 => 2663193;

  protected override long Part1(string input)
  {
    var grid = Parse(input);
    SetDefiniteTraces(grid);
    return BoardCost(grid);
  }

  protected override long Part2(string input)
  {
    var grid = SolvePart2(Parse(input)) ?? throw new UnreachableException();
    return BoardCost(grid);
  }

  private static char[][] Parse(string input)
  {
    return [.. input.Split('\n').Select(x => x.ToCharArray())];
  }

  private static char[][]? SolvePart2(char[][] grid)
  {
    if (!SetDefiniteTraces(grid) || InvalidLoop(grid))
    {
      return null;
    }

    (int, int)? target = null;
    char[] candidates = [];
  rows:
    for (var y = 0; y < grid.Length; y++)
    {
      for (var x = 0; x < grid[0].Length; x++)
      {
        if (grid[y][x] == '.')
        {
          var newCandidates = TraceCandidates(grid, y, x);
          if (!target.HasValue || newCandidates.Length < candidates.Length)
          {
            target = (y, x);
            candidates = newCandidates;
            if (candidates.Length == 2)
            {
              break rows;
            }
          }
        }
      }
    }
    if (!target.HasValue)
    {
      return grid;
    }

    var (targetY, targetX) = target.Value;
    foreach (var candidate in candidates)
    {
      var copy = grid.Select(row => (char[])row.Clone()).ToArray();
      copy[targetY][targetX] = candidate;
      var result = SolvePart2(copy);
      if (result != null)
      {
        return result;
      }
    }

    return null;
  }

  private static bool SetDefiniteTraces(char[][] grid)
  {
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

          var candidates = TraceCandidates(grid, y, x);
          if (candidates.Length == 0)
          {
            return false;
          }
          if (candidates.Length == 1)
          {
            grid[y][x] = candidates[0];
            changed = true;
          }
        }
      }
    }
    return true;
  }

  private static char[] TraceCandidates(char[][] grid, int y, int x)
  {
    var connects = Directions.None;
    var impossible = Directions.None;

    foreach (var (direction, opposite, dy, dx) in Neighbours)
    {
      var tile = Tile(grid, y + dy, x + dx);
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

    return [.. TraceConnections
      .Where(tc => tc.Key != '#' && (tc.Value & connects) == connects && (tc.Value & impossible) == Directions.None)
      .Select(tc => tc.Key)];
  }

  private static char Tile(char[][] grid, int y, int x) =>
    y >= 0 && y < grid.Length && x >= 0 && x < grid[0].Length ? grid[y][x] : '#';

  private static bool InvalidLoop(char[][] grid)
  {
    var totalTraces = grid.Sum(row => row.Count(t => t != '#'));
    var visited = new bool[grid.Length, grid[0].Length];

    for (var startY = 0; startY < grid.Length; startY++)
    {
      for (var startX = 0; startX < grid[0].Length; startX++)
      {
        if (visited[startY, startX] || !Costs.ContainsKey(grid[startY][startX]))
        {
          continue;
        }

        var (y, x) = (startY, startX);
        var from = Directions.None;
        var length = 0;
        do
        {
          visited[y, x] = true;
          length++;
          var connections = TraceConnections[grid[y][x]];
          var (_, opposite, dy, dx) = Neighbours.First(n => connections.HasFlag(n.Direction) && n.Direction != from);
          (y, x) = (y + dy, x + dx);
          from = opposite;

          if ((y, x) == (startY, startX))
          {
            return length != totalTraces;
          }
        } while (Costs.ContainsKey(grid[y][x]) && !visited[y, x]);
      }
    }

    return false;
  }

  private static long BoardCost(char[][] grid)
  {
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
