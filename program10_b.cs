using System;
class program10_b{

	static void Main(){
		Console.Write("Enter n: ");
		int n = Convert.ToInt32(Console.ReadLine());

		for (int i = 1; i <= n; i += 2)
		{
			Console.Write(" "+i);
		}
	}
}