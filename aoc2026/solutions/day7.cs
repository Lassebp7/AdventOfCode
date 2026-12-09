namespace aoc2026.solutions;

public class Day7
{
    public static int Part1()
    {
        string[] input = InputLoader.LoadInputLines(7);

        Dictionary<string, (int X, int Y)> coords = [];
        int changesThisIteration;

        do
        {
            changesThisIteration = 0;
            foreach (var line in input)
            {
                string[] parts = line.Split(' ');
                string key = parts.First();
                if (coords.ContainsKey(key)) continue;

                if (parts[2] == "at" && parts.Length == 4)
                {
                    // We can always do this
                    ReadOnlySpan<char> delta = parts[^1];
                    int commaIndex = delta.IndexOf(',');

                    coords.Add(key, (int.Parse(delta[..commaIndex]), int.Parse(delta[(commaIndex + 1)..])));
                    changesThisIteration++;
                }
                else if (parts[3] == "from" && parts.Length == 5)
                {
                    // parts[4] is the keyFrom, if its not there then we do nothing
                    if (!coords.TryGetValue(parts[4], out var from)) continue;

                    ReadOnlySpan<char> delta = parts[2];
                    int commaIndex = delta.IndexOf(',');

                    coords.Add(key, (from.X + int.Parse(delta[..commaIndex]), from.Y + int.Parse(delta[(commaIndex + 1)..])));

                    changesThisIteration++;
                }
                else if (parts[2] == "between" && parts.Length == 6)
                {
                    // Need to know both to do anything
                    if (!coords.TryGetValue(parts[3], out var between1) || !coords.TryGetValue(parts[5], out var between2)) continue;
                    coords.Add(key, ((between1.X + between2.X) / 2, (between1.Y + between2.Y) / 2));
                    changesThisIteration++;
                }
                if (coords.TryGetValue("SHOVEL", out var shovelCoords))
                {
                    Console.WriteLine("Shovel coords: " + shovelCoords.X + "," + shovelCoords.Y);
                    break;
                }
            }
        }
        while (changesThisIteration != 0);

        return -1;
    }

    public static long Part2()
    {
        string[] input = InputLoader.LoadInputLines(7);

        Dictionary<string, (int X, int Y)> coords = [];
        int changesThisIteration;

        do
        {
            changesThisIteration = 0;
            foreach (var line in input)
            {
                string[] parts = line.Split(' ');
                string key = parts.First();

                if (parts[2] == "at" && parts.Length == 4)
                {
                    if (coords.ContainsKey(key)) continue;

                    ReadOnlySpan<char> delta = parts[^1];
                    int commaIndex = delta.IndexOf(',');

                    coords.Add(key, (int.Parse(delta[..commaIndex]), int.Parse(delta[(commaIndex + 1)..])));
                    changesThisIteration++;
                }
                else if (parts[3] == "from" && parts.Length == 5)
                {
                    string other = parts[4];
                    ReadOnlySpan<char> delta = parts[2];
                    int commaIndex = delta.IndexOf(',');
                    int dx = int.Parse(delta[..commaIndex]), dy = int.Parse(delta[(commaIndex + 1)..]);

                    bool hasKey = coords.TryGetValue(key, out var k);
                    bool hasOther = coords.TryGetValue(other, out var o);

                    if (hasOther && !hasKey)
                    {
                        coords.Add(key, (o.X + dx, o.Y + dy));
                        changesThisIteration++;
                    }
                    else if (hasKey && !hasOther)
                    {
                        coords.Add(other, (k.X - dx, k.Y - dy));
                        changesThisIteration++;
                    }
                }
                else if (parts[2] == "between" && parts.Length == 6)
                {
                    string z = parts[0], x = parts[3], y = parts[5];
                    bool hasZ = coords.TryGetValue(z, out var zc);
                    bool hasX = coords.TryGetValue(x, out var xc);
                    bool hasY = coords.TryGetValue(y, out var yc);

                    if (hasX && hasY && !hasZ)
                    {
                        coords.Add(key, ((xc.X + yc.X) / 2, (xc.Y + yc.Y) / 2));
                        changesThisIteration++;
                    }
                    else if (hasZ && hasX && !hasY)     // know Z and X, find Y
                    {
                        coords.Add(y, (2 * zc.X - xc.X, 2 * zc.Y - xc.Y));
                        changesThisIteration++;
                    }
                    else if (hasZ && hasY && !hasX)     // know Z and Y, find X
                    {
                        coords.Add(x, (2 * zc.X - yc.X, 2 * zc.Y - yc.Y));
                        changesThisIteration++;
                    }
                }
            }

            Console.WriteLine($"resolved {coords.Count}, last pass changes: {changesThisIteration}");

            // Checked input, X is in the line with HF-key and WQGKGN-key
            if (coords.TryGetValue("HF", out var HFcoords))
            {
                Console.WriteLine("HF coords: " + HFcoords.X + "," + HFcoords.Y);
                if (coords.TryGetValue("WQGKGN", out var WQcoords))
                {
                    Console.WriteLine("WQ coords: " + WQcoords.X + "," + WQcoords.Y);

                    int Xcoord1 = (HFcoords.X * 2) - WQcoords.X;
                    int Xcoord2 = (HFcoords.Y * 2) - WQcoords.Y;

                    Console.WriteLine("X coords: " + Xcoord1 + "," + Xcoord2);

                    break;
                }
            }
        }
        while (changesThisIteration != 0);

        foreach (var line in input)
        {
            var p = line.Split(' ');
            bool known = p[2] == "between"
                ? coords.ContainsKey(p[0]) && coords.ContainsKey(p[3]) && coords.ContainsKey(p[5])
                : coords.ContainsKey(p[0]) && (p.Length != 5 || coords.ContainsKey(p[4]));
            if (!known) Console.WriteLine(line);
        }


        return -1;
    }

}
