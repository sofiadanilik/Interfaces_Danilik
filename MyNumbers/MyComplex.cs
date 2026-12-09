using System.Globalization;

namespace MyNumbers
{
    public class MyComplex : IMyNumber<MyComplex>
    {
        private readonly double re;
        private readonly double im;

        public MyComplex(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        public MyComplex Add(MyComplex b)
        {
            return new MyComplex(
                re + b.re,
                im + b.im);
        }

        public MyComplex Subtract(MyComplex b)
        {
            return new MyComplex(
                re - b.re,
                im - b.im);
        }

        public MyComplex Multiply(MyComplex b)
        {
            return new MyComplex(
                re * b.re - im * b.im,
                re * b.im + im * b.re);
        }

        public MyComplex Divide(MyComplex b)
        {
            if (b.re == 0 && b.im == 0)
                throw new DivideByZeroException();

            double denominator =
                b.re * b.re + b.im * b.im;

            return new MyComplex(
                (re * b.re + im * b.im) / denominator,
                (im * b.re - re * b.im) / denominator);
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