namespace Aoc2026.Solvers;

public class Day3 : Solver<int, int>
{
  protected override int ExpectedTest1 => 2;

  protected override int ExpectedTest2 => 5;

  protected override int Part1(string input)
  {
    var lines = input.Split('\n');
    var M = lines.Length;
    var N = lines[0].Length;
    var squares = 0;

    for (var y = 0; y < M; y++)
    {
      for (var x = 0; x < N; x++)
      {
        if (lines[y][x] != '#')
        {
          continue;
        }

        for (var d = 1; y + d < M && x + d < N; d++)
        {
          if (lines[y][x + d] == '#' && lines[y + d][x + d] == '#' && lines[y + d][x] == '#')
          {
            squares++;
          }
        }
      }
    }

    return squares;
  }

  protected override int Part2(string input)
  {
    var lines = input.Split('\n');
    var M = lines.Length;
    var N = lines[0].Length;
    var squares = 0;

    for (var y = 0; y < M; y++)
    {
      for (var x = 0; x < N; x++)
      {
        if (lines[y][x] != '#')
        {
          continue;
        }

        for (var dy = 0; y + dy < M; dy++)
        {
          for (var dx = 1; x + dx < N; dx++)
          {
            if (
              y + dy + dx < M && x - dy >= 0 &&
              lines[y + dy][x + dx] == '#' && lines[y + dy + dx][x + dx - dy] == '#' && lines[y + dx][x - dy] == '#')
            {
              squares++;
            }
          }
        }
      }
    }

    return squares;
  }
}
