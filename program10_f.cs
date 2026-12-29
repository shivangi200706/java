using System;
class program10_f{

	static void Main(){
		Console.Write("Enter number of terms (n): ");
		int n = Convert.ToInt32(Console.ReadLine());
		int a = 1, b = 2;

		for (int i = 1; i <= n; i++)
		{
			Console.Write(a + " ");
			int next = a * b;
			a = b;
			b = next;
		}
	}
}