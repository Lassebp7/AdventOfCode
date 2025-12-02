namespace aoc2025.solutions;

using System;
using System.Text.RegularExpressions;

public class Day2
{
  public static long Part1()
  {
    string input = InputLoader.LoadInput(2);
    List<string> id_ranges = input.Split(',').ToList();
    long sum = 0;
    foreach (var id_range in id_ranges)
    {
      var parts = id_range.Split('-');
      var (first_id_s, last_id_s) = (parts[0], parts[1]);
      long.TryParse(first_id_s, out long first_id);
      long.TryParse(last_id_s, out long last_id);

      for (long id = first_id; id <= last_id; id++)
      {
        string id_s = id.ToString();
        // Odd number lengths, cant be valid
        if (id_s.Length % 2 != 0)
        {
          continue;
        }
        int middleIndex = id_s.Length / 2;
        string part1 = id_s.Substring(0, middleIndex);
        string part2 = id_s.Substring(middleIndex);

        if (part1 == part2)
        {
          // System.Console.WriteLine("Invalid id found: " + id_s);
          sum += id;
        }
      }
    }
    return sum;
  }

  public static long Part2()
  {
    string input = InputLoader.LoadInput(2);
    List<string> id_ranges = input.Split(',').ToList();
    long sum = 0;
    foreach (var id_range in id_ranges)
    {
      var parts = id_range.Split('-');
      var (first_id_s, last_id_s) = (parts[0], parts[1]);
      long.TryParse(first_id_s, out long first_id);
      long.TryParse(last_id_s, out long last_id);

      for (long id = first_id; id <= last_id; id++)
      {
        string id_s = id.ToString();
        if (Regex.IsMatch(id_s, @"^(.+)\1+$"))
        {
          System.Console.WriteLine("Invalid id found: " + id_s);
          sum += id;
        }
      }
    }
    return sum;
  }
}
