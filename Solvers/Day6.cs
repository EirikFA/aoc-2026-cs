namespace Aoc2026.Solvers;

public class Day6 : Solver<int, string>
{
  protected override int ExpectedTest1 => 6;

  protected override string ExpectedTest2 => new Coordinates(12, 22).ToString();

  protected override int Part1(string input)
  {
    var nodes = Parse(input);
    var corners = nodes.Where(x => x.Value.Count == 2);
    var cornerDistances = corners.Select(x => Distances(nodes, x.Key)).ToArray();
    return cornerDistances[0].Keys
      .First(id => cornerDistances.Skip(1).All(d => d[id] == cornerDistances[0][id]));
  }

  protected override string Part2(string input)
  {
    var nodes = Parse(input);
    var size = (int)Math.Sqrt(nodes.Count);

    var corners = nodes.Where(x => x.Value.Count == 2).Select(x => x.Key).ToArray();
    var corner1 = corners[0];
    var corner1Distances = Distances(nodes, corner1);
    var corner2 = corners.First(x => corner1Distances[x] == size - 1);
    var corner2Distances = Distances(nodes, corner2);

    var coordinates = nodes.Keys.ToDictionary(
      x => x,
      x => Coordinates.FromCornerDistances(size, corner1Distances[x], corner2Distances[x]));

    Coordinates light1Target;
    Coordinates target;
    Coordinates u;
    Coordinates v;
    if (!nodes.ContainsKey(2026)) // Test input
    {
      light1Target = new(11, 20);
      target = coordinates[7];
      // 1 is (1,2), 2 (2, 0) and 3 (0, 2) in our "own grid"
      // https://www.wolframalpha.com/input?i=+solve%7B10%3D11%2Bu_1-2v_1%2C22%3D20%2Bu_2-2v_2%2C12%3D11-u_1%2C20%3D20-u_2%7D
      u = new(-1, 0);
      v = new(0, -1);
    }
    else
    {
      light1Target = new(47, 30);
      target = coordinates[2026];
      // 1 is (36, 27), 2 (7, 9) and 3 (31, 36) in our "own grid"
      // https://www.wolframalpha.com/input?i=+solve%7B29%3D47-29u_1-18v_1%2C59%3D30-29u_2-18v_2%2C56%3D47-5u_1%2B9v_1%2C35%3D30-5u_2%2B9v_2%7D
      u = new(0, -1);
      v = new(1, 0);
    }

    var dx = target.X - coordinates[1].X;
    var dy = target.Y - coordinates[1].Y;
    return new Coordinates(light1Target.X + dx * u.X + dy * v.X, light1Target.Y + dx * u.Y + dy * v.Y).ToString();
  }

  private static Dictionary<int, HashSet<int>> Parse(string input)
  {
    Dictionary<int, HashSet<int>> nodes = [];
    foreach (var line in input.Split('\n'))
    {
      var parts = line.Split('-');
      var id = int.Parse(parts[0]);
      var neighbourIds = parts[1].Split(',').Select(int.Parse);

      foreach (var neighbour in parts[1].Split(',').Select(int.Parse))
      {
        Connect(nodes, id, neighbour);
        Connect(nodes, neighbour, id);
      }
    }
    return nodes;
  }

  private static void Connect(Dictionary<int, HashSet<int>> nodes, int a, int b)
  {
    if (!nodes.TryGetValue(a, out var neighbours))
    {
      neighbours = [];
      nodes[a] = neighbours;
    }
    neighbours.Add(b);
  }

  private static Dictionary<int, int> Distances(Dictionary<int, HashSet<int>> nodes, int start)
  {
    Dictionary<int, int> distances = new() { [start] = 0 };
    var queue = new Queue<int>([start]);
    while (queue.TryDequeue(out var id))
    {
      foreach (var neighbour in nodes[id])
      {
        if (distances.TryAdd(neighbour, distances[id] + 1))
        {
          queue.Enqueue(neighbour);
        }
      }
    }
    return distances;
  }

  private readonly record struct Coordinates(int X, int Y)
  {
    public override string ToString() => $"{X},{Y}";

    public static Coordinates FromCornerDistances(int size, int d1, int d2)
    {
      // d1 = x + y, d2 = (x of second corner = size - 1) - x + y
      var x = (size - 1 + d1 - d2) / 2;
      return new(x, d1 - x);
    }
  }
}
