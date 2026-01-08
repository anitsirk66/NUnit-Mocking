namespace TestProject1
{
    using Zadacha1; 
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [TestCase("Lucifer", 60)]  //name, expectedValue
        [TestCase("Protector", 70)]
        [TestCase("Thrones", 50)]
        [TestCase("TotalDrama", 80)]
        [TestCase("Area", 90)]
        public void PriceTest1(string name, double newprice)  //trqbva da ima parametri 
        {
            Series series = new Series(name, "ABCD", 100);
            double value = series.NewPrice();
            Assert.AreEqual(newprice, value);
        }

        [TestCase("Lucifer", 55)]  //name, expectedValue
        [TestCase("Protector", 65)]
        [TestCase("Thrones", 45)]
        [TestCase("TotalDrama", 75)]
        [TestCase("Area", 85)]
        public void PriceTest2(string name, double expected)
        {
            Series series = new Series(name, "Miramar", 100);
            double result = series.NewPrice();
            Assert.AreEqual(expected, result);
        }

        [Test]
        public void ConstructorTest()
        {
            Series series = new Series("Lucifer", "Miramar", 24.50);
            Assert.AreEqual("Lucifer", series.Title);
            Assert.AreEqual("Miramar", series.ProductionHouse);
            Assert.AreEqual(24.50, series.Price);
        }

           
    }
}