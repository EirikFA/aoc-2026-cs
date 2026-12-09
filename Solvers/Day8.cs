using System.Text;

namespace Aoc2026.Solvers;

public class Day8 : Solver<string, string>
{
  protected override string ExpectedTest1 => "dceacbed";

  protected override string ExpectedTest2 => "edebcaac";

  protected override string Part1(string input)
  {
    var (seed, start, length) = Parse(input);
    var sb = new StringBuilder(seed);
    for (var n = 1; sb.Length < start + length - 1; n++)
    {
      var extension = sb.ToString(n - 1, n).ToCharArray();
      Array.Reverse(extension);
      sb.Append(extension);
    }
    return sb.ToString(start - 1, length);
  }

  protected override string Part2(string input)
  {
    (var seed, long start, var length) = Parse(input);
    start += 100_000_000_000_000;
    return string.Concat(Enumerable.Range(0, length).Select(i => LetterAt(seed, start + i)));
  }

  private static (string Seed, int PasswordStart, int PasswordLength) Parse(string input)
  {
    var linesParts = input.Split('\n').Select(x => x.Split(": ")).ToArray();
    return (linesParts[0][1], int.Parse(linesParts[1][1]), int.Parse(linesParts[2][1]));
  }

  private static char LetterAt(string seed, long position)
  {
    if (position <= seed.Length)
    {
      return seed[(int)(position - 1)];
    }

    // Need n such that length of generated part = n(n + 1) / 2 >= position - seed,
    // i.e. n^2 + n - 2(position - seed) >= 0.
    var n = (long)Math.Ceiling((-1 + Math.Sqrt(1 + 8 * (position - seed.Length))) / 2);
    var blockIndex = position - seed.Length - (n - 1) * n / 2;
    return LetterAt(seed, 2 * n - blockIndex);
  }
}
