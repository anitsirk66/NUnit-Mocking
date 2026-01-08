using Zadacha_2;

namespace UnitTest
{
    using Zadacha_2;
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [TestCase("Crispy", 378)]  //tehnika+expected
        [TestCase("Chewy", 462)]
        [TestCase("Homemade", 420)]
        public void MethodTest1(string technique, double expected)
        {
            Dough dough = new Dough("White", technique, 140);
            decimal actual = (decimal)dough.CalculateCaloriesPerGram();
            Assert.AreEqual(expected, actual);
        }

        [TestCase("Crispy", 252)]
        [TestCase("Chewy", 308)]
        [TestCase("Homemade", 280)]
        public void MethodTest2(string technique, double expected)
        {
            Dough dough = new Dough("Wholegrain", technique, 140);
            double actual = dough.CalculateCaloriesPerGram();
            Assert.AreEqual(expected, actual);
        }


        [Test]
        public void FlourException()
        {
            Assert.Throws<ArgumentException>(() => new Dough("Black", "Chewy", 130), "Invalid type of dough");
        }
        [Test]
        public void TechException()
        {
            Assert.Throws<ArgumentException>(() => new Dough("White", "Something", 140), "Invalid type of dough");
        }
        [Test]
        public void WeightException()
        {
            Assert.Throws<ArgumentException>(() => new Dough("White", "Crispy", 210), "Dough weight should be in the range [1..200].");
        }


        [Test]
        public void Constructor()
        {
            Dough dough = new Dough("White", "Homemade", 140);
            Assert.AreEqual("White", dough.Flour);
            Assert.AreEqual("Homemade", dough.BackingTechnique);
            Assert.AreEqual(140, dough.WeightInGrams);
        }

        //proverqva metoda
        /*[TestCase("White", "Crispy", 50, 135.00)] // vs poleta(validni) + expected result
        [TestCase("Wholegrain", "Homemade", 150, 300.00)]
        [TestCase("White", "Chewy", 200, 660.00)]
        public void CalculateCalories_ShouldWorkForVariousValidData(string flourType, string bakingTechnique, int weight, double expectedCalories)
        {
            Dough dough = new Dough(flourType, bakingTechnique, weight);
            double actualCalories = dough.CalculateCaloriesPerGram();
            Assert.AreEqual(expectedCalories, actualCalories, "Calories calculation for the given input is incorrect.");
        }*/


    }
}