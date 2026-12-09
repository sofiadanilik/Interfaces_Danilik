namespace MyNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyComplex a = new MyComplex(1, 3);
            MyComplex b = new MyComplex(1, 6);

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            Console.WriteLine("Addition: " + a.Add(b));
            Console.WriteLine("Subtraction: " + a.Subtract(b));
            Console.WriteLine("Multiplication: " + a.Multiply(b));
            Console.WriteLine("Division: " + a.Divide(b));

            try
            {
                MyComplex zero = new MyComplex(0, 0);
                Console.WriteLine(a.Divide(zero));
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: division by zero");
            }
        }
    }
}