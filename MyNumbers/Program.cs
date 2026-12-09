namespace MyNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(1, 2);
            MyFrac c = new MyFrac(2, 6);

            Console.WriteLine("Comparison testing:");

            Console.WriteLine("1/3 compared to 1/2: "
                + a.CompareTo(b));

            Console.WriteLine("1/2 compared to 1/3: "
                + b.CompareTo(a));

            Console.WriteLine("1/3 compared to 2/6: "
                + a.CompareTo(c));

            Console.WriteLine();

            MyFrac[] fractions =
            {
                new MyFrac(3, 4),
                new MyFrac(1, 3),
                new MyFrac(-1, 2),
                new MyFrac(2, 1),
                new MyFrac(2, 6),
                new MyFrac(0, 1),
                new MyFrac(-3, 4)
            };

            Console.WriteLine("Before sorting:");

            foreach (MyFrac fraction in fractions)
            {
                Console.WriteLine(fraction);
            }

            Array.Sort(fractions);

            Console.WriteLine();
            Console.WriteLine("After sorting:");

            foreach (MyFrac fraction in fractions)
            {
                Console.WriteLine(fraction);
            }
        }
    }
}