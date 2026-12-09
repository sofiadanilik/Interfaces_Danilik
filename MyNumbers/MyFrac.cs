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

            this.nom = nom;
            this.denom = denom;
        }

        public override string ToString()
        {
            return $"{nom}/{denom}";
        }
    }
}