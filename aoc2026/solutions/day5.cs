namespace aoc2026.solutions;

public class Day5
{
    public static long CompleteOperation(string op, long currentNum)
    {
        switch (op)
        {
            case string s when s.Contains('*'):
                long n1 = long.Parse(op.Trim('[', ']', '*'));
                currentNum *= n1;
                break;

            case string t when t.Contains('/'):
                long n2 = long.Parse(op.Trim('[', ']', '/'));
                currentNum /= n2;
                break;

            case string u when u.Contains("->"):
                char numToReplace = op[1];
                char newNum = op[4];
                currentNum = long.Parse(currentNum.ToString().Replace(numToReplace, newNum));
                break;

            case string v when v.Contains("oct"):
                currentNum = long.Parse(Convert.ToString(currentNum, 8));
                break;

            case string w when w.Contains("bksp"):
                if (currentNum < 10)
                {
                    currentNum = 0;
                }
                else
                {
                    currentNum /= 10;
                }
                break;

            default:
                // Regular number, we append it
                long nToAppend = long.Parse(op.Trim('[', ']'));
                currentNum = long.Parse(currentNum.ToString() + nToAppend.ToString());
                break;
        }
        return currentNum;

    }
    public static long Part1()
    {
        string input = InputLoader.LoadInput(5);
        string[] buttons = input.Split(' ');

        HashSet<long> numbersSeen = [];

        foreach (var firstOp in buttons)
        {
            // First op cannot be the following
            if (firstOp == "[oct]" || firstOp == "[bksp]" || firstOp.Contains('*') || firstOp.Contains('/')) continue;

            // Result of only first op, 1 button press total
            long number = CompleteOperation(firstOp, 0);
            numbersSeen.Add(number);

            // 2 Presses
            for (int i = 0; i < buttons.Length; i++)
            {
                long currentNum = 0;

                string secondOp = buttons[i];
                currentNum = CompleteOperation(firstOp, currentNum);
                currentNum = CompleteOperation(secondOp, currentNum);

                numbersSeen.Add(currentNum);
            }

            // 3 Presses, try all combinations
            for (int i = 0; i < buttons.Length; i++)
            {
                for (int j = 0; j < buttons.Length; j++)
                {
                    long currentNum = 0;

                    string secondOp = buttons[i];
                    string thirdOp = buttons[j];
                    currentNum = CompleteOperation(firstOp, currentNum);
                    currentNum = CompleteOperation(secondOp, currentNum);
                    currentNum = CompleteOperation(thirdOp, currentNum);

                    numbersSeen.Add(currentNum);
                }
            }
        }

        return numbersSeen.Sum();
    }

    public static long CompleteOperationSafely(string op, long currentNum)
    {
        switch (op)
        {
            case string s when s.Contains('*'):
                long n1 = long.Parse(op.Trim('[', ']', '*'));
                if (currentNum * n1 >= 10000) break;
                currentNum *= n1;
                break;

            case string t when t.Contains('/'):
                long n2 = long.Parse(op.Trim('[', ']', '/'));
                currentNum /= n2;
                break;

            case string u when u.Contains("->"):
                char numToReplace = op[1];
                char newNum = op[4];
                currentNum = long.Parse(currentNum.ToString().Replace(numToReplace, newNum));
                break;

            case string v when v.Contains("oct"):
                if (long.Parse(Convert.ToString(currentNum, 8)) >= 10000) break;
                currentNum = long.Parse(Convert.ToString(currentNum, 8));
                break;

            case string w when w.Contains("bksp"):
                if (currentNum < 10)
                {
                    currentNum = 0;
                }
                else
                {
                    currentNum /= 10;
                }
                break;

            default:
                // Regular number, we append it
                long nToAppend = long.Parse(op.Trim('[', ']'));
                if (long.Parse(currentNum.ToString() + nToAppend.ToString()) >= 10000) break;
                currentNum = long.Parse(currentNum.ToString() + nToAppend.ToString());
                break;
        }
        return currentNum;

    }


    public static long Part2()
    {
        string input = InputLoader.LoadInput(5);
        string[] buttons = input.Split(' ');

        HashSet<long> visited = [];
        HashSet<long> frontier = [];

        // initial run
        foreach (var op in buttons)
        {
            long newNum = CompleteOperationSafely(op, 0);
            visited.Add(newNum);
            frontier.Add(newNum);
        }

        while (frontier.Count != 0)
        {
            HashSet<long> next = [];
            foreach (var num in frontier)
            {
                foreach (var op in buttons)
                {
                    long newNum = CompleteOperationSafely(op, num);
                    if (!visited.Contains(newNum))
                    {
                        visited.Add(newNum);
                        next.Add(newNum);
                    }
                }
            }

            frontier = next;
        }

        return visited.Sum();
    }

}
