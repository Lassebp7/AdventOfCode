namespace aoc2025.solutions;

public class Day3
{
  public static long Part1()
  {
    string[] input = InputLoader.LoadInputLines(3);
    long sum = 0;
    foreach (string bank in input)
    {
      // 12
      int num1 = 0;
      int index1 = 0;
      for (int i = 0; i < bank.Length - 11; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num1)
        {
          num1 = voltage;
          index1 = i;
        }
      }

      int num2 = 0;
      int index2 = 0;
      for (int i = index1 + 1; i < bank.Length - 10; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num2)
        {
          num2 = voltage;
          index2 = i;
        }
      }

      int num3 = 0;
      int index3 = 0;
      for (int i = index2 + 1; i < bank.Length - 9; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num3)
        {
          num3 = voltage;
          index3 = i;
        }
      }

      int num4 = 0;
      int index4 = 0;
      for (int i = index3 + 1; i < bank.Length - 8; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num4)
        {
          num4 = voltage;
          index4 = i;
        }
      }

      int num5 = 0;
      int index5 = 0;
      for (int i = index4 + 1; i < bank.Length - 7; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num5)
        {
          num5 = voltage;
          index5 = i;
        }
      }

      int num6 = 0;
      int index6 = 0;
      for (int i = index5 + 1; i < bank.Length - 6; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num6)
        {
          num6 = voltage;
          index6 = i;
        }
      }

      int num7 = 0;
      int index7 = 0;
      for (int i = index6 + 1; i < bank.Length - 5; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num7)
        {
          num7 = voltage;
          index7 = i;
        }
      }

      int num8 = 0;
      int index8 = 0;
      for (int i = index7 + 1; i < bank.Length - 4; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num8)
        {
          num8 = voltage;
          index8 = i;
        }
      }

      int num9 = 0;
      int index9 = 0;
      for (int i = index8 + 1; i < bank.Length - 3; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num9)
        {
          num9 = voltage;
          index9 = i;
        }
      }

      int num10 = 0;
      int index10 = 0;
      for (int i = index9 + 1; i < bank.Length - 2; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num10)
        {
          num10 = voltage;
          index10 = i;
        }
      }

      int num11 = 0;
      int index11 = 0;
      for (int i = index10 + 1; i < bank.Length - 1; i++)
      {
        int.TryParse(bank[i].ToString(), out int voltage);
        if (voltage > num11)
        {
          num11 = voltage;
          index11 = i;
        }
      }

      int num12 = 0;
      for (int j = index11 + 1; j < bank.Length; j++)
      {
        int.TryParse(bank[j].ToString(), out int voltage);
        if (voltage > num12)
        {
          num12 = voltage;
        }
      }
      string num = string.Concat(num1.ToString(), num2.ToString(), num3.ToString(), num4.ToString(), num5.ToString(), num6.ToString(), num7.ToString(), num8.ToString(), num9.ToString(), num10.ToString(), num11.ToString(), num12.ToString());
      System.Console.WriteLine(
          "Num1: " + num1 + "\t" +
          "Num2: " + num2 + "\t" +
          "Num3: " + num3 + "\t" +
          "Num4: " + num4 + "\t" +
          "Num5: " + num5 + "\t" +
          "Num6: " + num6 + "\t" +
          "Num7: " + num7 + "\t" +
          "Num8: " + num8 + "\t" +
          "Num9: " + num9 + "\t" +
          "Num10: " + num10 + "\t" +
          "Num11: " + num11 + "\t" +
          "Num12: " + num12
      );
      long.TryParse(num, out long higestvoltage);
      sum += higestvoltage;
    }

    return sum;
  }
}
