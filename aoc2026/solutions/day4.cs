namespace aoc2026.solutions;

public class Day4
{
    public static long Part1()
    {
        int instructionCount = 0;

        string[] input = InputLoader.LoadInputLines(4);
        for (int line = 0; line < input.Length; line++)
        {
            for (int p = 1; p <= input[line].Length; p++)
            {
                char[] checkString = new char[p];
                Array.Fill(checkString, '?');

                char[] lineToCheck = input[line].ToArray();
                bool isValid = true;

                for (int i = 0; i < input[line].Length; i++)
                {
                    if (input[line][i] == '?') continue;
                    int slot = i % p;

                    // Set the slot if its currently ?
                    if (checkString[slot] == '?')
                    {
                        checkString[slot] = lineToCheck[i];
                    }

                    // If already set, check match
                    else if (checkString[slot] != lineToCheck[i])
                    {
                        // If no match, this p fails and we check next length
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    instructionCount += p;
                    break;
                }
            }
        }

        return instructionCount;
    }

    public static long Part2()
    {
        string input = InputLoader.LoadInput(4);
        // string[] input = InputLoader.LoadInputLines(4);

        return -1;
    }

}
