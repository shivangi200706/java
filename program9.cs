using System;
class program9{
	static void Main(){
	int i;

		do
		{
			Console.Write("Enter a number (0 to stop): ");
			i = Convert.ToInt32(Console.ReadLine());
		} while (i != 0);

		Console.WriteLine("Stopped.");
	}
}