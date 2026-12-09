namespace MyNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyComplex a = new MyComplex(1, 3);
            MyComplex b = new MyComplex(2, -5);
            MyComplex c = new MyComplex(-4, 2);
            MyComplex d = new MyComplex(5, 0);
            MyComplex e = new MyComplex(0, 0);

            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
        }
    }
}