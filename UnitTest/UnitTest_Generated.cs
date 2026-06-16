namespace DemoUnitTest_ConsoleApp.Tests
{
    using System;
    using Xunit;

    public class CalculatorTests
    {
        private readonly Calculator _calculator = new Calculator();

        [Fact]
        public void Add_ShouldReturnCorrectSum()
        {
            int result = _calculator.Add(2, 3);
            Assert.Equal(5, result);
        }

        [Fact]
        public void Subtract_ShouldReturnCorrectDifference()
        {
            int result = _calculator.Subtract(10, 4);
            Assert.Equal(6, result);
        }

        [Fact]
        public void Multiply_ShouldReturnCorrectProduct()
        {
            int result = _calculator.Multiply(3, 4);
            Assert.Equal(12, result);
        }

        [Fact]
        public void Divide_ShouldReturnCorrectQuotient()
        {
            double result = _calculator.Divide(8.0, 2.0);
            Assert.Equal(4.0, result, 15); // Allowing for floating-point precision
        }

        [Fact]
        public void Divide_ShouldThrowDivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(() => _calculator.Divide(10.0, 0.0));
        }
    }
}