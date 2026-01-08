using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zadacha_2;

namespace UnitTest
{
    public class ToppingTests
    {
        [SetUp]
        public void Setup()
        {
        }


        [Test]
        public void ConstructorTest()
        {
            Topping topping = new Topping("meat", 45);
            Assert.AreEqual("meat", topping.Type);
            Assert.AreEqual(45, topping.Weight);
        }
        [Test]
        public void Type_Throws_Exception()
        {
            Assert.Throws<ArgumentException>(() => new Topping("olives", 45));
        }
        [Test]
        public void Weight_Throws_Exception()
        {
            Assert.Throws<ArgumentException>(() => new Topping("cheese", 0));
        }

        [TestCase("meat", 96)]
        [TestCase("vegetables", 64)]
        [TestCase("cheese",88)]
        [TestCase("sauce", 72)]
        public void Calories_Test(string type, int expectedC)
        {
            Topping topping = new Topping(type, 40);
            double value = topping.Calories();
            Assert.AreEqual(expectedC, value);
        }

        //ili
        /*[TestCase("meat", 40, 96)] // vs poleta(validni) + expected result
        [TestCase("vegetables", 40, 64)]
        [TestCase("cheese", 40, 88)]
        [TestCase("sauce", 40, 72)]
        public void CalculateCalories_ShouldWorkForVariousValidData(string type, double weight, double expected)
        {
            Topping topping = new Topping (type, weight);
            double actualCalories = topping.Calories();
            Assert.AreEqual(expected, actualCalories, "Calories calculation for the given input is incorrect.");
        }*/
    }
}
