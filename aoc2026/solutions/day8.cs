using System.Text;

namespace aoc2026.solutions;

public class Day8
{
    public static long Part1()
    {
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
        Console.WriteLine(pw);

        return -1;
    }

    public static long Part2()
    {
        string[] input = InputLoader.LoadInputLines(8);
        string seed = input[0].Split(' ').Last();
        long pwStart = long.Parse(input[1].Split(' ').Last());
        pwStart += 100000000000000;
        int pwLength = int.Parse(input[2].Split(' ').Last());

        int seedLength = seed.Length;
        var pw = new StringBuilder(pwLength);

        for (int i = 0; i < pwLength; i++)
        {
            long p = pwStart + i - 1;

            while (p >= seedLength)
            {
                long q = p - seedLength;
                long chunk = (long)Math.Floor((1 + Math.Sqrt(1 + 8 * q)) / 2);
                while (chunk * (chunk - 1) / 2 > q) chunk--;
                while (chunk * (chunk + 1) / 2 <= q) chunk++;

                long j = q - chunk * (chunk - 1) / 2;

                p = chunk - 1 + (chunk - 1 - j);
            }
            pw = pw.Append(seed[(int)p]);
        }

        Console.WriteLine(pw.ToString());

        return -1;
    }

}
