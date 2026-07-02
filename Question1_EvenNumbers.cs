using System;
using System.Collections.Generic;

public class Question1
{
    public static void PrintEvenDivisibles(int a, int b)
    {
        int min = Math.Min(a, b);
        int max = Math.Max(a, b);

        var results = new List<int>();

        for (int i = 2; i <= max; i += 2)
        {
            if (i % min == 0)
            {
                results.Add(i);
            }
        }

        Console.WriteLine(string.Join(", ", results));
    }

    public static void Main()
    {
        PrintEvenDivisibles(17, 4);
        PrintEvenDivisibles(21, 7);
        PrintEvenDivisibles(5, 20);
        PrintEvenDivisibles(3, 10);
        PrintEvenDivisibles(2, 2);
    }
}
