namespace aoc2026.solutions;

public class Day3
{
    public static long Part1()
    {
        string[] input = InputLoader.LoadInputLines(3);
        int sum = 0;

        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < input[i].Length; j++)
            {
                if (input[i][j] == '.')
                {
                    continue;
                }
                else
                {
                    // Explore right
                    for (int k = j; k < input[j].Length; k++)
                    {
                        if (input[i][k] == '.' || k == j)
                        {
                            continue;
                        }
                        else
                        {
                            int diff = k - j;
                            if (i + diff < input[i].Length)
                            {
                                if (input[i + diff][j] == '#' && input[i + diff][k] == '#')
                                {
                                    sum++;
                                }
                            }
                        }
                    }
                }
            }
        }

        return sum;
    }

    public static long Part2()
    {
        string input = InputLoader.LoadInput(3);
        // string[] input = InputLoader.LoadInputLines(3);

        return -1;
    }

}
