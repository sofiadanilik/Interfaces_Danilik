using System;
using System.Numerics;
using MyNumbers;
using Xunit;

namespace MyNumbers.Tests
{
    public class MyFracTests
    {
        [Fact]
        public void Constructor_ReducesFraction()
        {
            MyFrac f = new MyFrac(6, 8);

            Assert.Equal("3/4", f.ToString());
        }

        [Fact]
        public void Constructor_NormalizesNegativeDenominator()
        {
            MyFrac f = new MyFrac(2, -4);

            Assert.Equal("-1/2", f.ToString());
        }

        [Fact]
        public void Constructor_NormalizesZero()
        {
            MyFrac f = new MyFrac(0, 5);

            Assert.Equal("0/1", f.ToString());
        }

        [Fact]
        public void Constructor_ZeroDenominator_ThrowsException()
        {
            Assert.Throws<DivideByZeroException>(
                () => new MyFrac(1, 0));
        }

        [Fact]
        public void DefaultConstructor_ReturnsZero()
        {
            Assert.Equal("0/1", new MyFrac().ToString());
        }

        [Fact]
        public void IntegerConstructor_ReturnsCorrectFraction()
        {
            Assert.Equal("5/1", new MyFrac(5).ToString());
        }

        [Fact]
        public void Add_ReturnsCorrectResult()
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(1, 6);

            Assert.Equal("1/2", a.Add(b).ToString());
        }

        [Fact]
        public void Subtract_ReturnsCorrectResult()
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(1, 6);

            Assert.Equal("1/6", a.Subtract(b).ToString());
        }

        [Fact]
        public void Multiply_ReturnsCorrectResult()
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(1, 6);

            Assert.Equal("1/18", a.Multiply(b).ToString());
        }

        [Fact]
        public void Divide_ReturnsCorrectResult()
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(1, 6);

            Assert.Equal("2/1", a.Divide(b).ToString());
        }

        [Fact]
        public void DivideByZero_ThrowsException()
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(0, 1);

            Assert.Throws<DivideByZeroException>(
                () => a.Divide(b));
        }

        [Theory]
        [InlineData("6/8", "3/4")]
        [InlineData("-2/3", "-2/3")]
        [InlineData("2/-4", "-1/2")]
        [InlineData("0/7", "0/1")]
        public void StringConstructor_ParsesCorrectly(
            string input, string expected)
        {
            MyFrac f = new MyFrac(input);

            Assert.Equal(expected, f.ToString());
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("1/0")]
        [InlineData("")]
        [InlineData("1/2/3")]
        [InlineData("a/2")]
        public void InvalidString_ThrowsArgumentException(
            string input)
        {
            Assert.Throws<ArgumentException>(
                () => new MyFrac(input));
        }

        [Fact]
        public void ToString_RoundTrip()
        {
            MyFrac original = new MyFrac(3, 7);
            MyFrac restored = new MyFrac(original.ToString());

            Assert.Equal(
                original.ToString(),
                restored.ToString());
        }

        [Fact]
        public void CompareTo_ComparesFractionsCorrectly()
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(1, 2);
            MyFrac c = new MyFrac(2, 6);

            Assert.True(a.CompareTo(b) < 0);
            Assert.True(b.CompareTo(a) > 0);
            Assert.Equal(0, a.CompareTo(c));
        }

        [Fact]
        public void Sort_SortsFractionsCorrectly()
        {
            MyFrac[] fractions =
            {
                new MyFrac(3, 4),
                new MyFrac(-1, 2),
                new MyFrac(1, 3)
            };

            Array.Sort(fractions);

            Assert.Equal("-1/2", fractions[0].ToString());
            Assert.Equal("1/3", fractions[1].ToString());
            Assert.Equal("3/4", fractions[2].ToString());
        }

        [Fact]
        public void BigInteger_SupportsLargeNumbers()
        {
            BigInteger big = BigInteger.Pow(10, 50);

            MyFrac f = new MyFrac(big, big * 2);

            Assert.Equal("1/2", f.ToString());
        }

        [Fact]
        public void Add_DoesNotChangeOriginalNumbers()
        {
            MyFrac a = new MyFrac(1, 3);
            MyFrac b = new MyFrac(1, 6);

            a.Add(b);

            Assert.Equal("1/3", a.ToString());
            Assert.Equal("1/6", b.ToString());
        }
    }
}