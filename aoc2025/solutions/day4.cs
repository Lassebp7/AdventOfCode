namespace aoc2025.solutions;

public class Day4
{
  private static bool IsValidPosition(int i, int j, int m, int n)
  {
    if (i < 0 || j < 0 || i >= m || j >= n)
    {
      return false;
    }
    return true;
  }
  public static int Part1()
  {
    string[] lines = InputLoader.LoadInputLines(4);

    // build grid
    int rows = lines.Length;
    int cols = lines[0].Length;

    char[,] grid = new char[rows, cols];

    for (int r = 0; r < rows; r++)
    {
      for (int c = 0; c < cols; c++)
      {
        grid[r, c] = lines[r][c];
      }
    }

    // grid size
    int m = grid.GetLength(0);
    int n = grid.GetLength(1);
    // System.Console.WriteLine("M: " + m);
    // System.Console.WriteLine("N: " + n);

    int accessiblePaperRolls = 0;

    for (int i = 0; i < m; i++)
    {
      for (int j = 0; j < n; j++)
      {
        // System.Console.WriteLine("Checking: " + i + " " + j);
        List<char> adj = [];

        // top row
        if (IsValidPosition(i - 1, j - 1, m, n))
        {
          adj.Add(grid[i - 1, j - 1]);
        }

        if (IsValidPosition(i - 1, j, m, n))
        {
          adj.Add(grid[i - 1, j]);
        }

        if (IsValidPosition(i - 1, j + 1, m, n))
        {
          adj.Add(grid[i - 1, j + 1]);
        }

        // middle row
        if (IsValidPosition(i, j - 1, m, n))
        {
          adj.Add(grid[i, j - 1]);
        }

        if (IsValidPosition(i, j + 1, m, n))
        {
          adj.Add(grid[i, j + 1]);
        }

        // bottom row
        if (IsValidPosition(i + 1, j - 1, m, n))
        {
          adj.Add(grid[i + 1, j - 1]);
        }

        if (IsValidPosition(i + 1, j, m, n))
        {
          adj.Add(grid[i + 1, j]);
        }

        if (IsValidPosition(i + 1, j + 1, m, n))
        {
          adj.Add(grid[i + 1, j + 1]);
        }

        if (adj.Count(c => c == '@') < 4 && grid[i, j] == '@')
        {
          // System.Console.WriteLine("Found at: " + i + " " + j);
          accessiblePaperRolls++;
        }
      }
    }
    return accessiblePaperRolls;
  }

  public static int Part2()
  {
    string[] lines = InputLoader.LoadInputLines(4);

    // build grid
    int rows = lines.Length;
    int cols = lines[0].Length;

    char[,] grid = new char[rows, cols];

    for (int r = 0; r < rows; r++)
    {
      for (int c = 0; c < cols; c++)
      {
        grid[r, c] = lines[r][c];
      }
    }

    // grid size
    int m = grid.GetLength(0);
    int n = grid.GetLength(1);
    // System.Console.WriteLine("M: " + m);
    // System.Console.WriteLine("N: " + n);

    int accessiblePaperRolls = 0;

    List<(int row, int col)> toBeRemoved = [];
    do
    {
      foreach (var (r, c) in toBeRemoved)
      {
        grid[r, c] = '.';
      }
      toBeRemoved = [];

      for (int i = 0; i < m; i++)
      {
        for (int j = 0; j < n; j++)
        {
          // System.Console.WriteLine("Checking: " + i + " " + j);
          List<char> adj = [];

          // top row
          if (IsValidPosition(i - 1, j - 1, m, n))
          {
            adj.Add(grid[i - 1, j - 1]);
          }

          if (IsValidPosition(i - 1, j, m, n))
          {
            adj.Add(grid[i - 1, j]);
          }

          if (IsValidPosition(i - 1, j + 1, m, n))
          {
            adj.Add(grid[i - 1, j + 1]);
          }

          // middle row
          if (IsValidPosition(i, j - 1, m, n))
          {
            adj.Add(grid[i, j - 1]);
          }

          if (IsValidPosition(i, j + 1, m, n))
          {
            adj.Add(grid[i, j + 1]);
          }

          // bottom row
          if (IsValidPosition(i + 1, j - 1, m, n))
          {
            adj.Add(grid[i + 1, j - 1]);
          }

          if (IsValidPosition(i + 1, j, m, n))
          {
            adj.Add(grid[i + 1, j]);
          }

          if (IsValidPosition(i + 1, j + 1, m, n))
          {
            adj.Add(grid[i + 1, j + 1]);
          }

          if (adj.Count(c => c == '@') < 4 && grid[i, j] == '@')
          {
            // System.Console.WriteLine("Found at: " + i + " " + j);
            accessiblePaperRolls++;
            toBeRemoved.Add((i, j));
          }
        }
      }
    } while (toBeRemoved.Count > 0);
    return accessiblePaperRolls;
  }

}
