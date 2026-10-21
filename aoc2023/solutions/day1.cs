namespace aoc2023.solutions;

public class Day1
{
    public static long Part1()
    {
        // string input = InputLoader.LoadInput(1);
        string[] input = InputLoader.LoadInputLines(1);
        long sum = 0;

        foreach (string line in input)
        {
            string numberLine = new string(line.Where(char.IsDigit).ToArray());
            if (numberLine.Length == 0)
            {
                continue;
            }

            else if (numberLine.Length == 1)
            {
                int num = int.Parse(numberLine);
                num *= 11;
                sum += num;
            }

            else
            {
                char num1 = numberLine.First();
                char num2 = numberLine.Last();
                string num3 = new string(num1.ToString() + num2.ToString());
                int num4 = int.Parse(num3);
                sum += num4;
            }
            System.Console.WriteLine("Running sum: " + sum);
        }

        return sum;

    }

    public static void Part2()
    {
        string input = InputLoader.LoadInput(1);
        // string[] input = InputLoader.LoadInputLines(1);
    }
}
