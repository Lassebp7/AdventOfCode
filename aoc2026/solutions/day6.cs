namespace aoc2026.solutions;

public class Day6
{
    // Bidirectional, so add for eachother
    public static void AddEdge(Dictionary<int, List<int>> graph, int a, int b)
    {
        if (!graph.TryGetValue(a, out var listA))
        {
            graph[a] = listA = [];
        }
        if (!graph.TryGetValue(b, out var listB))
        {
            graph[b] = listB = [];
        }
        listA.Add(b);
        listB.Add(a);
    }
    public static long Part1()
    {
        string[] input = InputLoader.LoadInputLines(6);

        Dictionary<int, List<int>> graph = [];

        // Creating the graph
        foreach (var entry in input)
        {
            var parts = entry.Split('-');
            int node = int.Parse(parts[0]);
            int[] edges = parts[1].Split(',').Select(int.Parse).ToArray();

            foreach (var edge in edges)
            {
                AddEdge(graph, node, edge);
            }
        }

        int steps = int.MaxValue;
        int lowestStepcountNode = 0;

        foreach (var node in graph)
        {
            HashSet<int> visited = [node.Key];
            HashSet<int> frontier = [];
            int currentSteps = 0;
            int distance = 1;

            // Initial run
            foreach (var value in node.Value)
            {
                frontier.Add(value);
                visited.Add(value);
            }

            while (frontier.Count != 0)
            {
                HashSet<int> next = [];
                foreach (var value in frontier)
                {
                    var currentNeighbours = graph[value];
                    foreach (var neighbour in currentNeighbours)
                    {
                        if (!visited.Contains(neighbour))
                        {
                            visited.Add(neighbour);
                            next.Add(neighbour);
                            currentSteps += distance;
                        }
                    }
                    distance++;
                }
                frontier = next;
            }
            if (currentSteps < steps)
            {
                steps = currentSteps;
                lowestStepcountNode = node.Key;
            }
        }

        return lowestStepcountNode;
    }

    public static long Part2()
    {

        /*
            The light with ID 1 goes at coordinates 47,30.
            The light with ID 2 goes at coordinates 29,59.
            The light with ID 3 goes at coordinates 56,35.
        */
        string[] input = InputLoader.LoadInputLines(6);

        Dictionary<int, List<int>> graph = [];

        // Creating the graph
        foreach (var entry in input)
        {
            var parts = entry.Split('-');
            int node = int.Parse(parts[0]);
            int[] edges = parts[1].Split(',').Select(int.Parse).ToArray();

            foreach (var edge in edges)
            {
                AddEdge(graph, node, edge);
            }
        }

        HashSet<int> visited = [];
        HashSet<int> frontier = [];

        int[] ids = [1, 2, 3];
        int[] distances = new int[ids.Length];

        foreach (var id in ids)
        {
            int distance = 0;
            visited.Add(id);
            frontier.Add(id);
            while (!frontier.Contains(2026))
            {
                HashSet<int> next = [];
                foreach (var value in frontier)
                {
                    var currentNeighbours = graph[value];
                    foreach (var neighbour in currentNeighbours)
                    {
                        if (!visited.Contains(neighbour))
                        {
                            visited.Add(neighbour);
                            next.Add(neighbour);
                        }
                    }
                }
                distance++;
                frontier = next;
            }
            distances[id - 1] = distance;
            visited = [];
            frontier = [];
        }

        // foreach (var dist in distances)
        // {
        //     System.Console.WriteLine(dist);
        // }

        // claudius claudianus (wtf)
        Dictionary<int, int> Bfs(int start)
        {
            var dist = new Dictionary<int, int> { [start] = 0 };
            var queue = new Queue<int>();
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                int cur = queue.Dequeue();
                foreach (var nb in graph[cur])
                {
                    if (dist.ContainsKey(nb)) continue;
                    dist[nb] = dist[cur] + 1;
                    queue.Enqueue(nb);
                }
            }
            return dist;
        }

        // Corners are the lights with exactly 2 distinct neighbours
        var corners = graph.Where(kv => kv.Value.Distinct().Count() == 2)
                           .Select(kv => kv.Key).ToList();

        int cornerA = corners[0];
        var distA = Bfs(cornerA);

        // The two corners nearest A share a side with it (the third is diagonal)
        var adjacent = corners.Skip(1).OrderBy(k => distA[k]).Take(2).ToList();
        int cornerB = adjacent[0];
        int cornerC = adjacent[1];
        var distB = Bfs(cornerB);
        var distC = Bfs(cornerC);
        int sideB = distA[cornerB];
        int sideC = distA[cornerC];

        // Local coordinates: A = (0,0), B = (sideB,0), C = (0,sideC)
        (int x, int y) Local(int id) => (
            (distA[id] - distB[id] + sideB) / 2,
            (distA[id] - distC[id] + sideC) / 2);

        (int x, int y) Orient((int x, int y) l, bool swap, int sx, int sy)
        {
            int u = swap ? l.y : l.x;
            int v = swap ? l.x : l.y;
            return (sx * u, sy * v);
        }

        var targets = new Dictionary<int, (int x, int y)>
        {
            [1] = (47, 30),
            [2] = (29, 59),
            [3] = (56, 35)
        };

        // Try all 8 rotations/mirrors, shifted so light 1 lands on its target
        foreach (bool swap in new[] { false, true })
            foreach (int sx in new[] { 1, -1 })
                foreach (int sy in new[] { 1, -1 })
                {
                    var p1 = Orient(Local(1), swap, sx, sy);
                    int tx = targets[1].x - p1.x;
                    int ty = targets[1].y - p1.y;

                    bool ok = true;
                    foreach (int anchorId in new[] { 2, 3 })
                    {
                        var p = Orient(Local(anchorId), swap, sx, sy);
                        if (p.x + tx != targets[anchorId].x || p.y + ty != targets[anchorId].y)
                        {
                            ok = false;
                        }
                    }

                    if (ok)
                    {
                        var r = Orient(Local(2026), swap, sx, sy);
                        Console.WriteLine($"{r.x + tx},{r.y + ty}");
                    }
                }

        return -1;
    }
}
