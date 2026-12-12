using Aoc2026.Solvers;

if (args.Length < 1)
{
  throw new ArgumentException("Must provide a day");
}

var day = int.Parse(args[0]);

Solver solver = day switch
{
  1 => new Day1(),
  2 => new Day2(),
  3 => new Day3(),
  4 => new Day4(),
  5 => new Day5(),
  6 => new Day6(),
  7 => new Day7(),
  8 => new Day8(),
  9 => new Day9(),
  10 => new Day10(),
  11 => new Day11(),
  _ => throw new ArgumentException("That day is not implemented")
};

var testInputPart1 = Read("_test");
var testInputPart2 = File.Exists(InputPath("_test2")) ? Read("_test2") : testInputPart1;
solver.Run(testInputPart1, testInputPart2, Read());

string Read(string suffix = "") =>
  File.ReadAllText(InputPath(suffix)).ReplaceLineEndings("\n").TrimEnd();

string InputPath(string suffix) => $"inputs/day{day:00}{suffix}.txt";
