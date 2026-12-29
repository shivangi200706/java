using System;
class program5{
	static void Main()
	{
		int a = 15;
		int b = 42;
		int c = 27;

		if (a >= b)
		{
			if (a >= c){
				Console.WriteLine("Largest: " + a);
			}
			else{
				Console.WriteLine("Largest: " + c);
			}
		}
		else
		{
			if (b >= c){
				Console.WriteLine("Largest: " + b);
			}
		else{
			Console.WriteLine("Largest: " + c);
			}
		}
	}
}
