using System.Numerics;

namespace MyNumbers
{
    public class MyFrac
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

        public override string ToString()
        {
            return $"{nom}/{denom}";
        }
    }
}