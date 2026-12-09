namespace MyNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(1, 6);

            Console.WriteLine(a);
            Console.WriteLine(b);
        }
    }
}