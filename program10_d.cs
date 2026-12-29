using System;
class program10_d{

	static void Main(){
		Console.Write("Enter the value of n: ");
        int n = int.Parse(Console.ReadLine());
        int sum = 0;

        for (int i = 1; i <= n; i += 3)
        {
            sum += i;
        }

        Console.WriteLine("Sum of series (d) = " + sum);
	
	}
}