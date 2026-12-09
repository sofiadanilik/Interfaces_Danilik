namespace MyNumbers
{
    internal class Program
    {
        static void TestAPlusBSquare<T>(T a, T b)
            where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");

            T aPlusB = a.Add(b);

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("(a + b) = " + aPlusB);
            Console.WriteLine("(a+b)^2 = " + aPlusB.Multiply(aPlusB));

            Console.WriteLine(" = = = ");

            T curr = a.Multiply(a);

            Console.WriteLine("a^2 = " + curr);

            T wholeRightPart = curr;

            curr = a.Multiply(b);
            curr = curr.Add(curr);

            Console.WriteLine("2*a*b = " + curr);

            wholeRightPart = wholeRightPart.Add(curr);

            curr = b.Multiply(b);

            Console.WriteLine("b^2 = " + curr);

            wholeRightPart = wholeRightPart.Add(curr);

            Console.WriteLine("a^2+2ab+b^2 = " + wholeRightPart);

            Console.WriteLine("=== Finishing testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");

            Console.WriteLine();
        }

        static void TestSquaresDifference<T>(T a, T b)
            where T : IMyNumber<T>
        {
            Console.WriteLine("=== Testing squares difference ===");

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            T difference = a.Subtract(b);

            Console.WriteLine("a-b = " + difference);

            T aSquared = a.Multiply(a);
            T bSquared = b.Multiply(b);

            T numerator = aSquared.Subtract(bSquared);
            T denominator = a.Add(b);

            try
            {
                T result = numerator.Divide(denominator);

                Console.WriteLine("(a^2-b^2)/(a+b) = " + result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: division by zero");
            }

            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            TestAPlusBSquare(
                new MyFrac(1, 3),
                new MyFrac(1, 6));

            TestAPlusBSquare(
                new MyComplex(1, 3),
                new MyComplex(1, 6));

            TestSquaresDifference(
                new MyFrac(1, 3),
                new MyFrac(1, 6));

            TestSquaresDifference(
                new MyComplex(1, 3),
                new MyComplex(1, 6));

            Console.WriteLine("Division by zero testing:");

            TestSquaresDifference(
                new MyFrac(1, 2),
                new MyFrac(-1, 2));

            TestSquaresDifference(
                new MyComplex(2, 3),
                new MyComplex(-2, -3));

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