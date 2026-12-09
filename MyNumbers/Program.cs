namespace MyNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(1, 6);

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            Console.WriteLine("Addition: " + a.Add(b));
            Console.WriteLine("Subtraction: " + a.Subtract(b));
            Console.WriteLine("Multiplication: " + a.Multiply(b));
            Console.WriteLine("Division: " + a.Divide(b));

            try
            {
                MyFrac zero = new MyFrac(0, 1);
                Console.WriteLine(a.Divide(zero));
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: division by zero");
            }
        }
    }
}