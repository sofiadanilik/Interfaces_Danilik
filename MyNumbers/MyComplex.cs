using System.Globalization;

namespace MyNumbers
{
    public class MyComplex
    {
        private readonly double re;
        private readonly double im;

        public MyComplex(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        public override string ToString()
        {
            string real = re.ToString(
                CultureInfo.InvariantCulture);

            string imaginary = im.ToString(
                CultureInfo.InvariantCulture);

            string sign = imaginary.StartsWith("-")
                ? "" : "+";

            return $"{real}{sign}{imaginary}i";
        }
    }
}