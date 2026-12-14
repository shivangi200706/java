class fun_overloading{
	public static void main(String args[]){
		sum(10,34);
		sum(20,45,67);
		sum(23,56.34f);
		sum(23.5,56.78);
	}
	static void sum(int a, int b){
		System.out.println("two perameter...a + b ="+(a+b));
		
	}
	static void sum(int a, int b,int c){
		System.out.println("three perameter...a + b + c ="+(a+b+c));
		
	}
	static void sum(int a, float b){
		System.out.println("float...a + b ="+(a+b));
		
	}
	static void sum(double a, double b){
		System.out.println("double...a + b ="+(a+b));
		
	}
}