namespace aoc2026.solutions;

public class Day7
{
    public static int Part1()
    {
        string[] input = InputLoader.LoadInputLines(7);
        string shovel = input.First(x => x.Contains("SHOVEL"));

        Dictionary<int, Tuple<int, int>> coords = [];

        foreach (var line in input)
        {
            if (line.Contains(" at "))
            {
                string[] lineParts = line.Split(' ');
                int key = int.Parse(lineParts.First());
                int val1 = int.Parse(lineParts.Last().Split(',').First());
                int val2 = int.Parse(lineParts.Last().Split(',').Last());
                coords.Add(key, Tuple.Create(val1, val2));
            }
        }



        return -1;
    }

    public static long Part2()
    {
        string input = InputLoader.LoadInput(7);
        // string[] input = InputLoader.LoadInputLines(7);

        return -1;
    }

}
