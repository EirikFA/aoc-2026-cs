namespace Aoc2026.Solvers;

public class Day5 : Solver<int, int>
{
  protected override int ExpectedTest1 => 4268;

  protected override int ExpectedTest2 => 35332647;

  protected override int Part1(string input) => Reachable(Parse(input), 3, int.MaxValue).Sum();

  protected override int Part2(string input) => Reachable(Parse(input), int.MaxValue, 9999).Sum();

  private static HashSet<IOperation> Parse(string input)
  {
    HashSet<IOperation> operations = [];
    foreach (var op in input.Replace("[", "").Replace("]", "").Split(' '))
    {
      if (op.Length == 1)
      {
        operations.Add(new Concatenation(op[0] - '0'));
      }
      if (op[0] == '*')
      {
        operations.Add(new Multiplication(op[1] - '0'));
      }
      if (op[0] == '/')
      {
        operations.Add(new Division(op[1] - '0'));
      }
      if (op.Length == 4 && op[1] == '-')
      {
        operations.Add(new Replacement(op[0], op[3]));
      }
      if (op[0] == 'o')
      {
        operations.Add(new OctalConversion());
      }
      if (op[0] == 'b')
      {
        operations.Add(new Backspace());
      }
    }
    return operations;
  }

  private static HashSet<int> Reachable(HashSet<IOperation> operations, int maxPresses, int maxValue)
  {
    HashSet<int> results = [0];
    Queue<(int Number, int Presses)> queue = new([(0, 0)]);
    while (queue.Count != 0)
    {
      var (number, presses) = queue.Dequeue();
      if (presses == maxPresses)
      {
        continue;
      }

      foreach (var operation in operations)
      {
        var result = operation.Execute(number);
        if (result <= maxValue && results.Add(result))
        {
          queue.Enqueue((result, presses + 1));
        }
      }
    }
    return results;
  }

  private interface IOperation
  {
    int Execute(int number);
  }

  private record Concatenation(int Digit) : IOperation
  {
    public int Execute(int number) => number * 10 + Digit;
  }

  private record Multiplication(int Factor) : IOperation
  {
    public int Execute(int number) => number * Factor;
  }

  private record Division(int Divisor) : IOperation
  {
    public int Execute(int number) => number / Divisor;
  }

  private record Replacement(char Old, char New) : IOperation
  {
    public int Execute(int number) => int.Parse(number.ToString().Replace(Old, New));
  }

  private record OctalConversion() : IOperation
  {
    public int Execute(int number) => int.Parse(Convert.ToString(number, 8));
  }

  private record Backspace() : IOperation
  {
    public int Execute(int number) => number / 10;
  }
}
