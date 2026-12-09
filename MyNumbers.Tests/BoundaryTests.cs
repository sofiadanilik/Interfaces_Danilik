using MyNumbers;
using Xunit;

namespace MyNumbers.Tests
{
    public class BoundaryTests
    {
        [Fact]
        public void Divide_VeryLargeComplexNumbers()
        {
            MyComplex a = new MyComplex(1e200, 1e200);
            MyComplex b = new MyComplex(1e200, 1e200);

            Assert.Equal("1+0i", a.Divide(b).ToString());
        }

        [Fact]
        public void Divide_VerySmallComplexNumbers()
        {
            MyComplex a = new MyComplex(1e-200, 1e-200);
            MyComplex b = new MyComplex(1e-200, 1e-200);

            Assert.Equal("1+0i", a.Divide(b).ToString());
        }
    }
}