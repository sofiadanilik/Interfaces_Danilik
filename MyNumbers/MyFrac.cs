using System.Numerics;

namespace MyNumbers
{
    public class MyFrac : IMyNumber<MyFrac>, IComparable<MyFrac>
    {
        private readonly BigInteger nom;
        private readonly BigInteger denom;

        public MyFrac(BigInteger nom, BigInteger denom)
        {
            if (denom == 0)
                throw new DivideByZeroException();

            if (denom < 0)
            {
                nom = -nom;
                denom = -denom;
            }

            BigInteger gcd = BigInteger.GreatestCommonDivisor(
                BigInteger.Abs(nom), denom);

            this.nom = nom / gcd;
            this.denom = denom / gcd;
        }

        public MyFrac() : this(0, 1)
        {
        }

        public MyFrac(BigInteger nom) : this(nom, 1)
        {
        }

        public MyFrac(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Invalid fraction");

            string[] parts = text.Split('/');

            if (parts.Length != 2 ||
                !BigInteger.TryParse(parts[0], out BigInteger n) ||
                !BigInteger.TryParse(parts[1], out BigInteger d) ||
                d == 0)
            {
                throw new ArgumentException("Invalid fraction");
            }

            MyFrac fraction = new MyFrac(n, d);

            nom = fraction.nom;
            denom = fraction.denom;
        }

        public MyFrac Add(MyFrac b)
        {
            return new MyFrac(
                nom * b.denom + denom * b.nom,
                denom * b.denom);
        }

        public MyFrac Subtract(MyFrac b)
        {
            return new MyFrac(
                nom * b.denom - denom * b.nom,
                denom * b.denom);
        }

        public MyFrac Multiply(MyFrac b)
        {
            return new MyFrac(
                nom * b.nom,
                denom * b.denom);
        }

        public MyFrac Divide(MyFrac b)
        {
            if (b.nom == 0)
                throw new DivideByZeroException();

            return new MyFrac(
                nom * b.denom,
                denom * b.nom);
        }

        public int CompareTo(MyFrac? other)
        {
            if (other == null)
                return 1;

            BigInteger left = nom * other.denom;
            BigInteger right = other.nom * denom;

            return left.CompareTo(right);
        }

        public override string ToString()
        {
            return $"{nom}/{denom}";
        }
    }
}