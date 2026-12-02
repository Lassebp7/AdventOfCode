namespace aoc2026.solutions;

public class Day2
{
    public static long Part1()
    {
        string program = InputLoader.LoadInput(2);
        string waypoints = "roygbv";

        int currentIndex = 0;
        int totalDistance = 0;

        foreach (char dir in program)
        {
            int indexOfDir = waypoints.IndexOf(dir);

            if (indexOfDir < currentIndex)
            {
                totalDistance += 6 - (currentIndex - indexOfDir);
                currentIndex = indexOfDir;
            }
            else if (indexOfDir == currentIndex)
            {
                totalDistance += 6;
            }
            else if (indexOfDir > currentIndex)
            {
                totalDistance += indexOfDir - currentIndex;
                currentIndex = indexOfDir;
            }
        }

        return totalDistance;
    }

    public static long Part2()
    {
        string program = InputLoader.LoadInput(2);
        string waypoints = "roygbv";

        Dictionary<char, int> idDict = [];

        foreach (var id in program)
        {
            if (idDict.ContainsKey(id))
            {
                idDict[id]++;
            }
            else
            {
                idDict.Add(id, 1);
            }
        }

        string sortedProgram = "";

        for (int i = 0; i < idDict.GetValueOrDefault('r'); i++)
        {
            sortedProgram += 'r';
        }
        for (int i = 0; i < idDict.GetValueOrDefault('v'); i++)
        {
            sortedProgram += 'v';
        }
        for (int i = 0; i < idDict.GetValueOrDefault('g'); i++)
        {
            sortedProgram += 'g';
        }
        for (int i = 0; i < idDict.GetValueOrDefault('y'); i++)
        {
            sortedProgram += 'y';
        }
        for (int i = 0; i < idDict.GetValueOrDefault('o'); i++)
        {
            sortedProgram += 'o';
        }
        // for (int i = 0; i < idDict['b']; i++)
        // {
        //     sortedProgram.Append('b');
        // }


        int currentIndex = 0;
        int totalDistance = 0;

        foreach (char dir in sortedProgram)
        {
            int indexOfDir = waypoints.IndexOf(dir);

            if (indexOfDir < currentIndex)
            {
                totalDistance += 6 - (currentIndex - indexOfDir);
                currentIndex = indexOfDir;
            }
            else if (indexOfDir == currentIndex)
            {
                totalDistance += 6;
            }
            else if (indexOfDir > currentIndex)
            {
                totalDistance += indexOfDir - currentIndex;
                currentIndex = indexOfDir;
            }
        }

        return totalDistance;
    }

}
