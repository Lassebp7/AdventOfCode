using System.Data;

namespace aoc2026.solutions;

public class Day1
{
    public static long Part1()
    {
        string[] input = InputLoader.LoadInputLines(1);
        Dictionary<string, int> idDict = [];

        foreach (var id in input)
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

        KeyValuePair<string, int> highestID = idDict.MaxBy(kvp => kvp.Value);
        idDict.Remove(highestID.Key);
        KeyValuePair<string, int> highestID2 = idDict.MaxBy(kvp => kvp.Value);
        idDict.Remove(highestID2.Key);
        KeyValuePair<string, int> highestID3 = idDict.MaxBy(kvp => kvp.Value);

        return int.Parse(highestID.Key) * int.Parse(highestID2.Key) * int.Parse(highestID3.Key);
    }

    public static long Part2()
    {
        string[] input = InputLoader.LoadInputLines(1);
        Dictionary<string, int> idDict = [];

        foreach (var id in input)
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

        KeyValuePair<string, int> lowestID = idDict.MinBy(kvp => kvp.Value);
        idDict.Remove(lowestID.Key);

        KeyValuePair<string, int> lowestID2 = idDict.MinBy(kvp => kvp.Value);
        idDict.Remove(lowestID2.Key);

        KeyValuePair<string, int> lowestID3 = idDict.MinBy(kvp => kvp.Value);

        return int.Parse(lowestID.Key) * int.Parse(lowestID2.Key) * int.Parse(lowestID3.Key);
    }

}
