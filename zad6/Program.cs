using System;

public class Program
{
    public static int Sum(int limit)
    {
        int sum = 0;

        for (int i = 0; i <= limit; i++)
        {
            if (i % 3 == 0 || i % 5 == 0)
            {
                sum += i;
            }
        }

        return sum;
    }
    public static void Main(string[] args)
    {
        Console.WriteLine(Sum(5));
    }
}