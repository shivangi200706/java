using System;
class user{
	
	static void Main()
	{
		Console.WriteLine("enter your name:");
		string name=Console.ReadLine();
		Console.WriteLine("your name is ="+name);
		Console.WriteLine("enter your age =");
		int age=Convert.ToInt32(Console.ReadLine());
		Console.WriteLine("your age is ="+age);
		Console.WriteLine("enter roll number");
		long rollno=Convert.ToInt64(Console.ReadLine());
		Console.WriteLine("your roll number is"+rollno);
		Console.WriteLine("enter your Adhar number =");
		double adhar=Convert.ToDouble(Console.ReadLine());
		Console.WriteLine("your Adhar number="+adhar);
		
	}
}
