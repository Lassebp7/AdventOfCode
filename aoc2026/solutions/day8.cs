namespace aoc2026.solutions;

public class Day8
{
    public static long Part1()
    {
        // string input = InputLoader.LoadInput(8);
        string[] input = InputLoader.LoadInputLines(8);
        string seed = input[0].Split(' ').Last();
        int pwStart = int.Parse(input[1].Split(' ').Last());
        int pwLength = int.Parse(input[2].Split(' ').Last());
        int reqLength = pwStart + pwLength;
        int offset = 0;
        int currentLength = seed.Length;

        for (int i = 1; currentLength < reqLength; i++)
        {
            string toAppend = new(seed.Substring(offset, i).Reverse().ToArray());
            seed += toAppend;
            offset++;
            currentLength = seed.Length;
        }

        string pw = seed.Substring(pwStart - 1, pwLength);
        System.Console.WriteLine(pw);


        return -1;
    }

    public static long Part2()
    {
        string input = InputLoader.LoadInput(8);
        // string[] input = InputLoader.LoadInputLines(8);

        return -1;
    }

}
