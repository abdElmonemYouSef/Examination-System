Search task (Delegates)
Delegates is a methoud pointer whithout any emplementation when the following condition are exist : 
1- the same methoud signature for the same return type 
2- using the keyword of Delegate to declare the delegate methoud , whoever it's prefered to declare it out of the class scope (best practice)
for example : 
instead of create for methoud of main calculator function like add , subtract , multiply and divide 
we will declate a delegate methoud 
public Delegate calculate int (int x , int y  ) ; //(whith out any emplementation )

listed blew example for reference : 

namespace ConsoleApp45
{
    internal class Program
    {
        private const string Value = "this through method pointer and parameter";

        static void Main(string[] args)
        {
            // different ways to call delegate
            // 1 - as a parameter without ()
            Console.WriteLine(Value);
            calculte(3, 4, add);
            calculte(3, 4, subtract);
            calculte(3, 4, multiply);
            calculte(3, 4, divide);

            // 2- lambada expression ()=> 
            Console.WriteLine("this through lambda expression");
            calculte(3, 4, (x ,y)=> Console.WriteLine($"{x * y / 2 + 4}"));
            // 3- reference call 
            calculateDelegate Add = add;

            // multicasting 
            Add += subtract;
            Add += multiply;
            Add += divide;
            Console.WriteLine("this form multicasting ");
            Add(3 ,4);

        }

        public delegate void calculateDelegate(int x, int y);

        static public void calculte(int x ,int y , calculateDelegate dlg)
        {
            dlg(x, y);
        }


        static public void add(int x, int y)
        {
            Console.WriteLine( x + y);
        }
        static public void subtract(int x, int y)
        {
            Console.WriteLine( x - y);
        }
        static public void multiply(int x, int y)
        {
            Console.WriteLine( x * y);
        }
        static public void divide(int x, int y)
        {
            Console.WriteLine( x / y);
        }



    }
}


the expected results is as follows : 


this through methoud pointer
7
-1
12
0
this through lambda expression
10
this form multicasting
7
1
12
1






