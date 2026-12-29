using System;
class program10_e{

	static void Main(){
		Console.Write("Enter number of terms (n): ");
		int n = Convert.ToInt32(Console.ReadLine());
		int a = 0, b = 1;

		for (int i = 1; i <= n; i++)
		{
			Console.Write(a + " ");
			int next = a + b;
			a = b;
			b = next;
		}
	}
}