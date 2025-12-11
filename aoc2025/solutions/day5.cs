namespace aoc2025.solutions;

public class Day5
{
  public static int Part1()
  {
    string[] input = InputLoader.LoadInputLines(5);


    int splitIndex = Array.IndexOf(input, "");
    string[] ranges = input.Take(splitIndex).ToArray();
    string[] ids = input.Skip(splitIndex + 1).ToArray();
    List<string> freshIds = [];

    foreach (string range in ranges)
    {
      string[] indexes = range.Split("-");
      long.TryParse(indexes[0], out long index1);
      long.TryParse(indexes[1], out long index2);

      foreach (string id in ids)
      {
        long.TryParse(id, out long iid);
        if (index1 <= iid && index2 >= iid && !freshIds.Contains(id))
        {
          System.Console.WriteLine("new id found: " + id);
          System.Console.WriteLine("in range: " + index1 + " - " + index2);
          freshIds.Add(id);
        }
      }
    }
    return freshIds.Count;
  }

  public static long Part2()
  {
    string[] input = InputLoader.LoadInputLines(5);

    int splitIndex = Array.IndexOf(input, "");
    string[] ranges = input.Take(splitIndex).ToArray();

    long freshIdCount = 0;
    List<long> startIndexes = [];
    List<long> endIndexes = [];

    foreach (string range in ranges)
    {
      string[] indexes = range.Split("-");

      long.TryParse(indexes[0], out long index1);
      long.TryParse(indexes[1], out long index2);

      startIndexes.Add(index1);
      endIndexes.Add(index2);
    }

    startIndexes.Sort();
    endIndexes.Sort();

    for (int i = 0; i < startIndexes.Count; i++)
    {
      int start = i;
      int inc = 0;
      while (start + 1 + inc < startIndexes.Count && endIndexes[start + inc] >= startIndexes[start + 1 + inc])
      {
        System.Console.WriteLine("Start: " + start);
        System.Console.WriteLine("Inc: " + inc);
        inc++;
      }
      long diff = endIndexes[i + inc] - startIndexes[start] + 1;
      freshIdCount += diff;
      i += inc;
    }

    return freshIdCount;
  }

}

// 344306344403083
// 344306344403192