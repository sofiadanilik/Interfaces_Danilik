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

        public MyComplex() : this(0, 0)
        {
        }

        public MyComplex(double re) : this(re, 0)
        {
        }

        public MyComplex(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException(
                    "Invalid complex number");

            text = text.Trim();

            if (!text.EndsWith("i"))
                throw new ArgumentException(
                    "Invalid complex number");

            text = text.Substring(0, text.Length - 1);

            int separator = -1;

            for (int i = 1; i < text.Length; i++)
            {
                if ((text[i] == '+' || text[i] == '-') &&
                    text[i - 1] != 'e' &&
                    text[i - 1] != 'E')
                {
                    separator = i;
                    break;
                }
            }

            if (separator == -1)
                throw new ArgumentException(
                    "Invalid complex number");

            string realPart = text.Substring(0, separator);
            string imaginaryPart = text.Substring(separator);

            if (!double.TryParse(
                    realPart,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double real) ||
                !double.TryParse(
                    imaginaryPart,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double imaginary))
            {
                throw new ArgumentException(
                    "Invalid complex number");
            }

            re = real;
            im = imaginary;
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

            double scale = Math.Max(
                Math.Abs(b.re),
                Math.Abs(b.im));

            int exponent = double.IsFinite(scale)
                ? Math.ILogB(scale)
                : 0;

            double aReal = Math.ScaleB(re, -exponent);
            double aImaginary = Math.ScaleB(im, -exponent);

            double bReal = Math.ScaleB(b.re, -exponent);
            double bImaginary = Math.ScaleB(b.im, -exponent);

            double denominator =
                bReal * bReal +
                bImaginary * bImaginary;

            return new MyComplex(
                (aReal * bReal +
                 aImaginary * bImaginary) / denominator,

                (aImaginary * bReal -
                 aReal * bImaginary) / denominator);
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