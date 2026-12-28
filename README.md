import java.util.*;
class program_11{
	public static void main(String args[]){
		Scanner sc=new Scanner(System.in);
		int array[]=new int[10];
		System.out.println("enter 10 value");
		for(int a=0; a<10; a++){
			array[a]=sc.nextInt();
		}
		Arrays.sort(array);
		for(int j=0; j<10; j++){
			System.out.println("ascanding order="+array[j]);
		}
		
	}
}
