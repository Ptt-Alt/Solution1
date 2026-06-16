using DemoUnitTest_ConsoleApp;

namespace UnitTest
{
    public class UnitTest
    {
        [Fact]
        public void Add_ReturnsCorrectResult()
        {
            Calculator calculator = new Calculator();

            int result = calculator.Add(5, 3);

            Assert.Equal(8, result);
        }
    }
}