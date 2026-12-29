using System;

class Program12
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int num = Math.Abs(int.Parse(Console.ReadLine()));
        int sum = 0;

        while (num > 0)
        {
            sum += num % 10; // Extract the last digit
            num /= 10;       // Remove the last digit
        }

        Console.WriteLine($"Sum of digits: {sum}");
    }
}
