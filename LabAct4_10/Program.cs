using System;
using System.Collections.Generic;

class Activity10
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        List<int> evenList = new List<int>();
        List<int> oddList = new List<int>();

        Console.WriteLine("Enter 12 numbers:");
        for (int i = 0; i < 12; i++)
        {
            int num = int.Parse(Console.ReadLine());
            numbers.Add(num);

            if (num % 2 == 0)
                evenList.Add(num);
            else
                oddList.Add(num);
        }

        Console.WriteLine("\nEven Numbers:");
        evenList.ForEach(Console.WriteLine);

        Console.WriteLine("Odd Numbers:");
        oddList.ForEach(Console.WriteLine);
    }
}

