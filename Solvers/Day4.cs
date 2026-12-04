namespace Aoc2026.Solvers;

public class Day4 : Solver<int, int>
{
  protected override int ExpectedTest1 => 16;

  protected override int ExpectedTest2 => 16;

  protected override int Part1(string input) => input.Split('\n').Sum(MinimumPrefix);

  protected override int Part2(string input) => MinimumPrefix(input.Replace("\n", ""));

  private static int MinimumPrefix(string barcode) =>
    Enumerable.Range(1, barcode.Length).First(n => PrefixLengthValid(barcode, n));

  private static bool PrefixLengthValid(string barcode, int n)
  {
    var prefix = barcode[..n].ToCharArray();
    for (var i = n; i < barcode.Length; i++)
    {
      var letter = barcode[i];
      if (letter == '?')
      {
        continue;
      }

      var prefixIndex = i % n;
      if (prefix[prefixIndex] == '?')
      {
        prefix[prefixIndex] = letter;
      }
      else if (letter != prefix[prefixIndex])
      {
        return false;
      }
    }
    return true;
  }
}
