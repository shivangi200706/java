using System;
class program10_c{

	static void Main(){
		
        Console.Write("Enter the value of n: ");
        int n = int.Parse(Console.ReadLine());
        int sum = 0;

        for (int i = 2; i <= n; i += 2)
        {
            sum += i;
        }

        Console.WriteLine("Sum of series (c) = " + sum);
    }
}

