using System;

class Program
{
    static void Main()
    {
        int n = 9; 
        int mid = n / 2;

        for (int i = 0; i <= mid; i++)
        {
            Console.Write(new string(' ', mid - i));
            Console.WriteLine(new string('*', 2 * i + 1));
        }

        for (int i = mid - 1; i >= 0; i--)
        {
            Console.Write(new string(' ', mid - i));
            Console.WriteLine(new string('*', 2 * i + 1));
        }

        Console.ReadLine();
    }
}
