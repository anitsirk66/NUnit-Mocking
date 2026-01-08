using izpitvane_mocking_1;
using NUnit.Framework.Constraints;
namespace FrightTest
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void NameException()
        {
            Assert.Throws<ArgumentException>(() => new Freight("", 500, "wood", true), "Name cannot be empty");
        }
        [Test]
        public void WeightException()
        {
            Assert.Throws<ArgumentException>(() => new Freight("apples", -500, "wood", true), "Weight cannot be negative");
        }
        [Test]
        public void MaterialPalletException()
        {
            Assert.Throws<ArgumentException>(() => new Freight("apples", 500, "steel", true), "The material must be wood, plastic or metal");
        }

        [Test]
        public void ConstructorTest()
        {
            Freight freight = new Freight("potatoes", 500, "plastic", true);
            Assert.That("potatoes", Is.EqualTo(freight.Name));
            Assert.That(500, Is.EqualTo(freight.Weight));
            Assert.That("plastic", Is.EqualTo(freight.MaterialPallet));
            Assert.That(true, Is.EqualTo(freight.IsStretching));
        }
        [Test]
        public void TotalWeight_IfMaterialPalletIsWood_AndIsStretching()
        {
            Freight freight = new Freight("potatoes", 500, "wood", true);
            var result = 500 + 500 / 1000 * 15 + (500 * 0.005);
            Assert.AreEqual(freight.TotalWeight(), result);  //spored chatgpt trqbva da se donavi ,0.001 sled result na vs naraboteshti
        }
        [Test]
        public void TotalWeight_IfMaterialPalletIsPlastic_AndIsStretching()
        {
            Freight freight = new Freight("potatoes", 500, "plastic", true);
            var result = 500 + 500 / 500 * 6 + (500 * 0.005);
            Assert.AreEqual(freight.TotalWeight(), result);
        }
        [Test]
        public void TotalWeight_IfMaterialPalletIsMetallic_AndIsStretching()
        {
            Freight freight = new Freight("potatoes", 500, "metallic", true);
            var result = 500 + 500 / 1000 * 20 + (500 * 0.005);
            Assert.AreEqual(freight.TotalWeight(), result);
        }
        [Test]
        public void TotalWeight_IfMaterialPalletIsWood_AndIsNotStretching()
        {
            Freight freight = new Freight("potatoes", 50, "wood", false);
            var result = 50 + 50 / 1000 * 15;
            Assert.AreEqual(freight.TotalWeight(), result);
        }
        [Test]
        public void TotalWeight_IfMaterialPalletIsPlastic_AndIsNotStretching()
        {
            Freight freight = new Freight("potatoes", 50, "plastic", false);
            var result = 50 + 50 / 500 * 6;
            Assert.AreEqual(freight.TotalWeight(), result);
        }
        [Test]
        public void TotalWeight_IfMaterialPalletIsMetallic_AndIsNotStretching()
        {
            Freight freight = new Freight("potatoes", 50, "metallic", false);
            var result = 50 + 50 / 1000 * 20;
            Assert.AreEqual(freight.TotalWeight(), result);
        }
    }
}