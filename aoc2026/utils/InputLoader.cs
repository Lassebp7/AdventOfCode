using System.IO;

public static class InputLoader
{
  public static string LoadInput(int day)
  {
    string fileName = $"{day}.txt";
    string filePath = Path.Combine("inputs", fileName);

    return File.ReadAllText(filePath);
  }

  public static string[] LoadInputLines(int day)
  {
    string fileName = $"{day}.txt";
    string filePath = Path.Combine("inputs", fileName);

    return File.ReadAllLines(filePath);
  }
}