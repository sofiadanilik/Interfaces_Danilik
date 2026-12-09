using System;
using MyNumbers;
using Xunit;

namespace MyNumbers.Tests
{
    public class MyComplexTests
    {
        [Fact]
        public void Constructor_CreatesCorrectNumber()
        {
            MyComplex c = new MyComplex(2, 3);

            Assert.Equal("2+3i", c.ToString());
        }

        [Fact]
        public void DefaultConstructor_ReturnsZero()
        {
            MyComplex c = new MyComplex();

            Assert.Equal("0+0i", c.ToString());
        }

        [Fact]
        public void RealConstructor_ReturnsCorrectNumber()
        {
            MyComplex c = new MyComplex(5);

            Assert.Equal("5+0i", c.ToString());
        }

        [Fact]
        public void Add_ReturnsCorrectResult()
        {
            MyComplex a = new MyComplex(1, 3);
            MyComplex b = new MyComplex(1, 6);

            Assert.Equal("2+9i", a.Add(b).ToString());
        }

        [Fact]
        public void Subtract_ReturnsCorrectResult()
        {
            MyComplex a = new MyComplex(1, 3);
            MyComplex b = new MyComplex(1, 6);

            Assert.Equal("0-3i", a.Subtract(b).ToString());
        }

        [Fact]
        public void Multiply_ReturnsCorrectResult()
        {
            MyComplex a = new MyComplex(1, 3);
            MyComplex b = new MyComplex(1, 6);

            Assert.Equal("-17+9i", a.Multiply(b).ToString());
        }

        [Fact]
        public void Divide_ReturnsCorrectResult()
        {
            MyComplex a = new MyComplex(4, 2);
            MyComplex b = new MyComplex(1, 1);

            Assert.Equal("3-1i", a.Divide(b).ToString());
        }

        [Fact]
        public void Divide_ReturnsFractionalResult()
        {
            MyComplex a = new MyComplex(1, 0);
            MyComplex b = new MyComplex(1, 1);

            Assert.Equal("0.5-0.5i", a.Divide(b).ToString());
        }

        [Fact]
        public void DivideByImaginaryNumber_ReturnsCorrectResult()
        {
            MyComplex a = new MyComplex(2, 4);
            MyComplex b = new MyComplex(0, 2);

            Assert.Equal("2-1i", a.Divide(b).ToString());
        }

        [Fact]
        public void DivideByZero_ThrowsException()
        {
            MyComplex a = new MyComplex(1, 3);
            MyComplex b = new MyComplex(0, 0);

            Assert.Throws<DivideByZeroException>(
                () => a.Divide(b));
        }

        [Theory]
        [InlineData("2+3i", "2+3i")]
        [InlineData("2-5i", "2-5i")]
        [InlineData("-3+4i", "-3+4i")]
        [InlineData("1.5-2.5i", "1.5-2.5i")]
        [InlineData("1e-3-2e+2i", "0.001-200i")]
        public void StringConstructor_ParsesCorrectly(
            string input, string expected)
        {
            MyComplex c = new MyComplex(input);

            Assert.Equal(expected, c.ToString());
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("")]
        [InlineData("2+3")]
        [InlineData("2++3i")]
        [InlineData("a+bi")]
        [InlineData("2+3ii")]
        public void InvalidString_ThrowsArgumentException(
            string input)
        {
            Assert.Throws<ArgumentException>(
                () => new MyComplex(input));
        }

        [Theory]
        [InlineData(2, 3)]
        [InlineData(-4, -5)]
        [InlineData(1.25, -2.75)]
        public void ToString_RoundTrip(double re, double im)
        {
            MyComplex original = new MyComplex(re, im);

            MyComplex restored =
                new MyComplex(original.ToString());

            Assert.Equal(
                original.ToString(),
                restored.ToString());
        }

        [Fact]
        public void Operations_DoNotChangeOriginalNumbers()
        {
            MyComplex a = new MyComplex(1, 3);
            MyComplex b = new MyComplex(1, 6);

            a.Add(b);
            a.Subtract(b);
            a.Multiply(b);
            a.Divide(b);

            Assert.Equal("1+3i", a.ToString());
            Assert.Equal("1+6i", b.ToString());
        }
    }
}