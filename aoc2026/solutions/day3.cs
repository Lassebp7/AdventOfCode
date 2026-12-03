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
                if (input[i][j] == '.') continue;
                // Explore right
                for (int k = j; k < input[j].Length; k++)
                {
                    if (input[i][k] == '.' || k == j) continue;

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

        return sum;
    }

    public static long Part2()
    {
        string[] input = InputLoader.LoadInputLines(3);
        int sum = 0;

        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < input[i].Length; j++)
            {
                if (input[i][j] == '.') continue;
                // Explore right, checking only for non-rotated squares
                for (int k = j; k < input[j].Length; k++)
                {
                    if (input[i][k] == '.' || k == j) continue;

                    int diff = k - j;
                    if (i + diff < input[i].Length)
                    {
                        if (input[i + diff][j] == '#' && input[i + diff][k] == '#')
                        {
                            sum++;
                        }
                    }
                }

                // Check all # that are further down for rotated squares
                for (int k = i; k < input.Length; k++)
                {
                    if (k == i) continue; // skip same row
                    for (int m = j; m < input[k].Length; m++)
                    {
                        if (input[k][m] == '.' || m == j) continue;

                        int horDiff = j - m;
                        int vertDiff = k - i;

                        // Check boundaries, twice lower bound for vertDiff, both 0 and [i].Length for both horDiffs
                        if (k + horDiff < input.Length && m + vertDiff < input[i].Length && j + vertDiff < input[i].Length && i + horDiff < input.Length && k + horDiff >= 0 && i + horDiff >= 0)
                        {
                            if (input[k + horDiff][m + vertDiff] == '#' && input[i + horDiff][j + vertDiff] == '#') sum++;
                        }

                    }
                }


            }
        }

        return sum;
    }

}
