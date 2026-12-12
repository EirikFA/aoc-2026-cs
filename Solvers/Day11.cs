using System.Diagnostics;
using System.Net;

namespace Aoc2026.Solvers;

public class Day11 : Solver<long, long>
{
  protected override long ExpectedTest1 => 3545;

  protected override long ExpectedTest2 => 40;

  protected override long Part1(string input)
  {
    return Parse(input).Aggregate(2026L, (acc, i) => i.Execute(acc));
  }

  protected override long Part2(string input)
  {
    var instructions = Parse(input);
    List<Interval> valid = [new(2026, 2026)];
    instructions.Reverse();
    foreach (var instruction in instructions)
    {
      valid = Merge(ValidBefore(instruction, valid));
    }
    return valid.Sum(x => x.High - x.Low + 1);
  }

  private static List<Instruction> Parse(string input)
  {
    var lines = input.Split('\n');
    List<Instruction> instructions = [];
    foreach (var line in lines)
    {
      var parts = line.Split(' ');
      Condition? condition = null;
      if (parts.Length > 5)
      {
        condition = new(
          parts[7] == "<" ? Comparison.LessThan : Comparison.GreaterThan,
          long.Parse(parts[8]));
      }
      if (parts[3] == "+")
      {
        instructions.Add(new(Operation.Add, long.Parse(parts[4]), condition));
      }
      else
      {
        instructions.Add(new(Operation.Subtract, long.Parse(parts[2]), condition));
      }
    }
    return instructions;
  }

  private static List<Interval> ValidBefore(
    Instruction instruction,
    List<Interval> validAfter)
  {
    Interval executed;
    Interval? skipped = null;
    if (instruction.Condition == null)
    {
      executed = new(long.MinValue, long.MaxValue);
    }
    else if (instruction.Condition.Comparison == Comparison.LessThan)
    {
      executed = new(long.MinValue, instruction.Condition.Rhs - 1);
      skipped = new(instruction.Condition.Rhs, long.MaxValue);
    }
    else
    {
      executed = new(instruction.Condition.Rhs + 1, long.MaxValue);
      skipped = new(long.MinValue, instruction.Condition.Rhs);
    }

    List<Interval> validBefore = [];
    foreach (var interval in validAfter)
    {
      if (skipped != null)
      {
        var skippedOverlap = Overlap(skipped, interval);
        if (skippedOverlap != null)
        {
          validBefore.Add(skippedOverlap);
        }
      }

      Interval beforeInstruction;
      if (instruction.Operation == Operation.Add)
      {
        beforeInstruction = new(
          interval.Low - instruction.Operand,
          interval.High - instruction.Operand);
      }
      else
      {
        beforeInstruction = new(
          instruction.Operand - interval.High,
          instruction.Operand - interval.Low);
      }

      var executedOverlap = Overlap(beforeInstruction, executed);
      if (executedOverlap != null)
      {
        validBefore.Add(executedOverlap);
      }
    }
    return validBefore;
  }

  private static Interval? Overlap(Interval a, Interval b)
  {
    var low = Math.Max(a.Low, b.Low);
    var high = Math.Min(a.High, b.High);
    return low <= high ? new(low, high) : null;
  }

  private static List<Interval> Merge(List<Interval> intervals)
  {
    List<Interval> merged = [];
    foreach (var interval in intervals.OrderBy(i => i.Low))
    {
      if (merged.Count > 0 && interval.Low <= merged[^1].High + 1)
      {
        merged[^1] = merged[^1] with { High = Math.Max(merged[^1].High, interval.High) };
      }
      else
      {
        merged.Add(interval);
      }
    }
    return merged;
  }

  private enum Operation
  {
    Add,
    Subtract,
  }

  private enum Comparison
  {
    LessThan,
    GreaterThan,
  }

  private record Condition(Comparison Comparison, long Rhs)
  {
    public bool IsTrue(long acc) =>
      Comparison == Comparison.LessThan ? acc < Rhs : acc > Rhs;
  }

  private record Instruction(Operation Operation, long Operand, Condition? Condition)
  {
    public long Execute(long acc)
    {
      if (Condition != null && !Condition.IsTrue(acc))
      {
        return acc;
      }
      return Operation == Operation.Add ? acc + Operand : Operand - acc;
    }
  }

  private record Interval(long Low, long High);
}
