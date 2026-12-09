using System.Numerics;

namespace MyNumbers
{
    public class MyFrac : IMyNumber<MyFrac>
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

        public override string ToString()
        {
            return $"{nom}/{denom}";
        }
    }
}