using System;
using MyNumbers;
using Xunit;

namespace MyNumbers.Tests
{
    public class InterfaceTests
    {
        private static void CheckSquareOfSum<T>(T a, T b)
            where T : IMyNumber<T>
        {
            T sum = a.Add(b);
            T left = sum.Multiply(sum);

            T ab = a.Multiply(b);

            T right = a.Multiply(a)
                .Add(ab.Add(ab))
                .Add(b.Multiply(b));

            Assert.Equal(
                left.ToString(),
                right.ToString());
        }

        private static void CheckSquaresDifference<T>(T a, T b)
            where T : IMyNumber<T>
        {
            T left = a.Subtract(b);

            T right = a.Multiply(a)
                .Subtract(b.Multiply(b))
                .Divide(a.Add(b));

            Assert.Equal(
                left.ToString(),
                right.ToString());
        }

        [Fact]
        public void Fraction_SquareOfSum()
        {
            CheckSquareOfSum(
                new MyFrac(1, 3),
                new MyFrac(1, 6));
        }

        [Fact]
        public void Complex_SquareOfSum()
        {
            CheckSquareOfSum(
                new MyComplex(1, 3),
                new MyComplex(1, 6));
        }

        [Fact]
        public void Fraction_SquaresDifference()
        {
            CheckSquaresDifference(
                new MyFrac(1, 3),
                new MyFrac(1, 6));
        }

        [Fact]
        public void Complex_SquaresDifference()
        {
            CheckSquaresDifference(
                new MyComplex(1, 3),
                new MyComplex(1, 6));
        }

        [Fact]
        public void Fraction_ZeroSum_ThrowsException()
        {
            Assert.Throws<DivideByZeroException>(() =>
                CheckSquaresDifference(
                    new MyFrac(1, 2),
                    new MyFrac(-1, 2)));
        }

        [Fact]
        public void Complex_ZeroSum_ThrowsException()
        {
            Assert.Throws<DivideByZeroException>(() =>
                CheckSquaresDifference(
                    new MyComplex(2, 3),
                    new MyComplex(-2, -3)));
        }
    }
}