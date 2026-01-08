
using AirPlaneProject;
namespace EngineTests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void ConstructorTest()
        {
            Engine engine = new Engine(400, 500, "type");
            Assert.That(400, Is.EqualTo(engine.Horsepower));
            Assert.That(500, Is.EqualTo(engine.FuelConsumption));
            Assert.That("type", Is.EqualTo(engine.Type));
        }
        [Test]
        public void CalculateEfficiency_CorrectCalc()
        {
            Engine engine = new Engine(1000, 500, "type");
            var result = engine.CalculateFuelEfficiency();
            Assert.AreEqual(2, result);
        }
    }
}