using AirPlaneProject;
using Moq;
namespace AirplaneTests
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
            Mock<IEngine> mockEngine = new Mock<IEngine>();
            Airplane airplane = new Airplane("Boeing", 215, mockEngine.Object);
            Assert.That("Boeing", Is.EqualTo(airplane.Model));
            Assert.That(215, Is.EqualTo(airplane.Capacity));
            Assert.That(mockEngine.Object , Is.EqualTo(airplane.Engine));
        }
        [Test]
        public void AddEngine_WhenEngineIsNotNull()
        {
            Mock<IEngine> engine = new Mock<IEngine>();
            engine.Setup(e => e.Horsepower).Returns(1000);
            engine.Setup(e => e.FuelConsumption).Returns(500);
            engine.Setup(e => e.Type).Returns("type");

            Airplane airplane = new Airplane("Boeing", 215, engine.Object);

            var result = airplane.AddEngine(engine.Object);
            Assert.AreEqual("Äâèãàòåë âå÷å å äîáàâåí", result);
        }
        [Test]
        public void AddEngine_WhenEngineIsNull()
        {
            Mock<IEngine> engine = new Mock<IEngine>();
            engine.Setup(e => e.Horsepower).Returns(5000);
            engine.Setup(e => e.FuelConsumption).Returns(100);
            engine.Setup(e => e.Type).Returns(" ");
            //Engine engine = new Engine(5000, 100, "Jet");

            Airplane airplane = new Airplane("Boeing", 215, null);

            var result = airplane.AddEngine(engine.Object);
            Assert.AreEqual("Успешно добавен", result);
        }
        [Test]
        public void RemoveEngine_Successful()
        {
            Mock<IEngine> engine = new Mock<IEngine>();
            engine.Setup(e => e.Horsepower).Returns(500);
            engine.Setup(e => e.FuelConsumption).Returns(400);
            engine.Setup(e => e.Type).Returns("type");
            Airplane airplane = new Airplane("Boeing", 215, engine.Object);

            var res = airplane.RemoveEngine();
            Assert.AreEqual("Óñïåøíî ïðåìàõíàò", res);
        }
        [Test]
        public void RemoveEngine_Unuccessful()
        {
            Airplane airplane = new Airplane("Boeing", 215, null);
            var res = airplane.RemoveEngine();
            Assert.AreEqual("Íÿìà äâèãàòåë çà ïðåìàõâàíå", res);
        }

        [Test]
        public void GetRange()
        {
            Mock<IEngine> engine = new Mock<IEngine>();
            engine.Setup(e => e.Horsepower).Returns(500);
            engine.Setup(e => e.FuelConsumption).Returns(200);
            engine.Setup(e => e.Type).Returns("type");
            Airplane airplane = new Airplane("Boeing", 215, engine.Object);

            var res = airplane.GetRange(400);
            Assert.AreEqual(1600, res);
        }
        [Test]
        public void DescribeAirplane()
        {
            Mock<IEngine> engine = new Mock<IEngine>();
            engine.Setup(e => e.Horsepower).Returns(5000);
            engine.Setup(e => e.FuelConsumption).Returns(100);
            engine.Setup(e => e.Type).Returns("type");
            Airplane airplane = new Airplane("Boeing", 200, engine.Object);
            engine.Setup(e => e.CalculateFuelEfficiency()).Returns(50.0);
            var res = airplane.DescribeAirplane();
            Assert.AreEqual($"Model: Boeing, Capacity: 200, Engine Type: type, Fuel Efficiency: 50", res);
        }
    }
}