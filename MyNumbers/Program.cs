namespace MyNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Fraction constructors:");

            Console.WriteLine(new MyFrac());
            Console.WriteLine(new MyFrac(5));
            Console.WriteLine(new MyFrac("6/8"));
            Console.WriteLine(new MyFrac("-2/3"));

            Console.WriteLine();

            Console.WriteLine("Complex constructors:");

            Console.WriteLine(new MyComplex());
            Console.WriteLine(new MyComplex(5));
            Console.WriteLine(new MyComplex("2-5i"));
            Console.WriteLine(new MyComplex("-3+4i"));

            Console.WriteLine();

            Console.WriteLine("Invalid input testing:");

            try
            {
                Console.WriteLine(new MyFrac("abc"));
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Invalid fraction");
            }

            try
            {
                Console.WriteLine(new MyComplex("abc"));
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Invalid complex number");
            }

            Console.WriteLine();

            Console.WriteLine("ToString round-trip testing:");

            MyFrac f = new MyFrac(3, 7);
            Console.WriteLine(new MyFrac(f.ToString()));

            MyComplex c = new MyComplex(2, -3);
            Console.WriteLine(new MyComplex(c.ToString()));
        }
    }
}