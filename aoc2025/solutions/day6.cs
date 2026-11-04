namespace aoc2025.solutions;

public class Day6
{
    public static long Part1()
    {
        string[] input = InputLoader.LoadInputLines(6);

        string ops = input.Last();
        string[] opsArray = ops.Split(' ').Where(x => !string.IsNullOrEmpty(x)).ToArray();

        string[][] matrix = new string[opsArray.Length][];

        // we must initialize the inner array
        for (int i = 0; i < opsArray.Length; i++)
        {
            matrix[i] = new string[input.Length - 1];
        }

        long sum = 0;

        for (int i = 0; i < input.Length - 1; i++)
        {
            string[] cleanedInput = input[i].Split(' ').Where(x => !string.IsNullOrEmpty(x)).ToArray();
            for (int j = 0; j < opsArray.Length; j++)
            {
                matrix[j][i] = cleanedInput[j];
            }

        }
        for (int i = 0; i < matrix.Length; i++)
        {
            string[] row = matrix[i];
            long rowSum = 0;
            for (int k = 0; k < row.Length; k++)
            {
                if (opsArray[i] == "+")
                {
                    rowSum += long.Parse(matrix[i][k]);
                }
                if (opsArray[i] == "*")
                {
                    if (rowSum == 0)
                    {
                        rowSum = 1;
                    }
                    rowSum *= long.Parse(matrix[i][k]);
                }
            }
            sum += rowSum;
        }

        return sum;
    }

    public static void Part2()
    {
        string input = InputLoader.LoadInput(6);
        // string[] input = InputLoader.LoadInputLines(6);
    }

}
