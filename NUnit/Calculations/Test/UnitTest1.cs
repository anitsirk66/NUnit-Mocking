namespace Test
{
    using Calculations;
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void AddMethodWorking()
        {
            //Arrange
            BasicMath basicMath = new BasicMath();
            //Act
            double value = basicMath.Add(4, 10);
            //Assert
            Assert.AreEqual(14, value, "Addition failed: 14 expected.");
        }
        [Test]
        public void SubtractMethodWorking()
        {
            BasicMath basicMath = new BasicMath();
            double value = basicMath.Subtract(10, 4);
            Assert.AreEqual(6, value, "Subtarction failed: 6 expected.");
        }
        [Test]
        public void DivideMethodWorking()
        {
            BasicMath basicMath = new BasicMath();
            double value = basicMath.Divide(10, 2);
            Assert.AreEqual(5, value, "Division failed: 5 expected.");
        }

        [Test]
        public void MultiplyMethodWorking()
        {
            BasicMath basicMath = new BasicMath();
            int value = basicMath.Multiply(2, 5);
            Assert.AreEqual(14, value, "Multiplition failed: 14 expected.");
        }

    }
}