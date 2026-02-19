using System;
using System.Linq;

class Program
{
    static int[] CountPosSumNeg(int[] numbers)
    {
        int posCount = 0;
        int negSum = 0;

        foreach (int num in numbers)
        {
            if (num > 0)
                posCount++;
            else if (num < 0)
                negSum += num;
        }

        return new int[] { posCount, negSum };
    }

    static string GetMiddle(string word)
    {
        int length = word.Length;
        int middle = length / 2;

        if (length % 2 == 0)
            return word.Substring(middle - 1, 2);
        else
            return word.Substring(middle, 1);
    }

    static int SortDescending(int number)
    {
        char[] digits = number.ToString().ToCharArray();
        Array.Sort(digits);
        Array.Reverse(digits);
        return int.Parse(new string(digits));
    }

    static void Main()
    {
        // პირველი დავალება
        int[] numbers = { 92, 6, 73, -77, 81, -90, 99, 8, -85, 34 };
        Console.WriteLine("CountPosSumNeg: [" + string.Join(", ", CountPosSumNeg(numbers)) + "]");

        // მეორე დავალება
        Console.WriteLine("GetMiddle: " + GetMiddle("testing"));

        // მესამე დავალება
        Console.WriteLine("SortDescending: " + SortDescending(42145));
    }
}
