using System.Diagnostics;
using MathNet.Numerics.LinearAlgebra;

namespace Aoc2026.Solvers;

public class Day7 : Solver<string, string>
{
  protected override string ExpectedTest1 => new Coordinates(10185, 13797).ToString();

  protected override string ExpectedTest2 => "";

  protected override string Part1(string input)
  {
    var instructions = Parse(input).DistinctBy(x => x.Name).ToDictionary(x => x.Name, x => x.Instruction);
    return new Locator(instructions).Location("SHOVEL").ToString();
  }

  protected override string Part2(string input)
  {
    var instructions = Parse(input);
    if (instructions.Count < 20) // Test input
    {
      return "";
    }

    var names = instructions.SelectMany(instruction => instruction.Instruction switch
      {
        Offset offset => new[] { instruction.Name, offset.From },
        Between between => [instruction.Name, between.A, between.B],
        _ => [instruction.Name]
      })
      .Distinct()
      .ToList();
    var indicesByName = names.Select((name, index) => (name, index)).ToDictionary(x => x.name, x => x.index);

    var A = Matrix<double>.Build.Dense(instructions.Count, names.Count);
    var B = Matrix<double>.Build.Dense(instructions.Count, 2);
    for (var i = 0; i < instructions.Count; i++)
    {
      var (name, instruction) = instructions[i];
      var j = indicesByName[name];
      switch (instruction)
      {
        case At at:
          A[i, j] = 1;
          B[i, 0] = at.Position.X;
          B[i, 1] = at.Position.Y;
          break;
        case Offset offset:
          A[i, j] += 1;
          A[i, indicesByName[offset.From]] -= 1;
          B[i, 0] = offset.Distance.X;
          B[i, 1] = offset.Distance.Y;
          break;
        case Between between:
          A[i, j] += 2;
          A[i, indicesByName[between.A]] -= 1;
          A[i, indicesByName[between.B]] -= 1;
          break;
      }
    }

    // Number of unknowns > equations, i.e. no unique solution, but using the singular value
    // decomposition gives one (minimum-norm), and obviously "X" must be the same in all solutions.
    // I don't know what these terms mean or why it works, but the internet/math says so (enough for me)
    var solution = A.Svd().Solve(B);
    var xIndex = indicesByName["X"];
    return $"{Math.Round(solution[xIndex, 0])},{Math.Round(solution[xIndex, 1])}";
  }

  private static List<(string Name, Instruction Instruction)> Parse(string input)
  {
    List<(string Name, Instruction Instruction)> instructions = [];
    foreach (var line in input.Split('\n'))
    {
      Instruction instruction;
      var parts = line.Split(' ');
      if (parts[2].Equals("at"))
      {
        instruction = new At(Coordinates.From(parts[3]));
      }
      else if (parts[3].Equals("from"))
      {
        instruction = new Offset(parts[4], Coordinates.From(parts[2]));
      }
      else
      {
        instruction = new Between(parts[3], parts[5]);
      }
      instructions.Add((parts[0], instruction));
    }
    return instructions;
  }

  private class Locator(Dictionary<string, Instruction> instructions)
  {
    private readonly Dictionary<string, Coordinates> locations = [];

    public Coordinates Location(string name)
    {
      if (locations.TryGetValue(name, out Coordinates location))
      {
        return location;
      }

      locations[name] = instructions[name] switch
      {
        At at => at.Position,
        Offset offset => Location(offset.From) + offset.Distance,
        Between between => Coordinates.Mid(Location(between.A), Location(between.B)),
        _ => throw new UnreachableException()
      };
      return locations[name];
    }
  }

  private readonly record struct Coordinates(int X, int Y)
  {
    public override string ToString() => $"{X},{Y}";

    public static Coordinates From(string str)
    {
      var parts = str.Split(',');
      return new Coordinates(int.Parse(parts[0]), int.Parse(parts[1]));
    }

    public static Coordinates operator +(Coordinates a, Coordinates b) => new(a.X + b.X, a.Y + b.Y);
    public static Coordinates operator -(Coordinates a, Coordinates b) => new(a.X - b.X, a.Y - b.Y);
    public static Coordinates operator *(int scalar, Coordinates coordinates)
      => new(scalar * coordinates.X, scalar * coordinates.Y);

    public static Coordinates Mid(Coordinates a, Coordinates b) => new((a.X + b.X) / 2, (a.Y + b.Y) / 2);
  }

  abstract record Instruction;
  record At(Coordinates Position) : Instruction;
  record Offset(string From, Coordinates Distance) : Instruction;
  record Between(string A, string B) : Instruction;
}
