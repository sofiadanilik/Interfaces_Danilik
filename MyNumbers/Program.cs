namespace MyNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(1, 6);
            MyFrac c = new MyFrac(6, 8);
            MyFrac d = new MyFrac(2, -4);
            MyFrac e = new MyFrac(0, 5);

            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
        }
    }
}