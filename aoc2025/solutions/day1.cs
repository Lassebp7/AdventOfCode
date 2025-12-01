using System.Reflection.Emit;

namespace aoc2025.solutions;

public class Day1
{
  public static int Solve()
  {
    string[] input = InputLoader.LoadInputLines(1);
    int dial = 50;
    int zeroCount = 0;
    foreach (var rotations in input)
    {
      int crosses = 0;
      int nextDial = 0;
      var dir = rotations[0];
      var rotation = rotations.Substring(1);
      int.TryParse(rotation, out int rot);

      if (dir == 'L')
      {
        nextDial = dial - rot;
        if (nextDial <= 0)
        {
          crosses = Math.Abs(nextDial / 100);
          if (dial != 0) crosses++; // only went over 0 if it didnt start there
        }

        zeroCount += crosses;
      }
      else if (dir == 'R')
      {
        nextDial = dial + rot;
        if (nextDial >= 100)
        {
          crosses = nextDial / 100;
        }

        zeroCount += crosses;
      }

      // Wrap the dial
      dial = (nextDial % 100 + 100) % 100;

      // System.Console.WriteLine("Rotation: " + dir + rotation);
      // System.Console.WriteLine("RawNewDial: " + nextDial);
      // System.Console.WriteLine("NewDial: " + dial);
      // System.Console.WriteLine("Crosses: " + crosses);
      // System.Console.WriteLine("zeroCount: " + zeroCount);
      // System.Console.WriteLine("\n");
    }
    return zeroCount;
  }
}