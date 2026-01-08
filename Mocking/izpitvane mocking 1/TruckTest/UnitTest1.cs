using izpitvane_mocking_1;
using Moq;
namespace TruckTest
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void NumberThrowsException()
        {
            Assert.Throws<ArgumentException>(() => new Truckk("", 100), "Number cannot be empty");
        }
        [Test]
        public void CapacityThrowsException()
        {
            Assert.Throws<ArgumentException>(() => new Truckk("8573009", 0), "Load capacity cannot be negative");
        }
        [Test]
        public void ConstructorTest()
        {
            Truckk truckk = new Truckk("5647877", 100);
            Assert.That("5647877", Is.EqualTo(truckk.Number));
            Assert.That(100, Is.EqualTo(truckk.LoadCapacity));
        }
        [Test]
        public void LoadTruckTest_WhenLoadCapacityGreater()
        {
            Mock<IFreight> mockFreight = new Mock<IFreight>();
            mockFreight.Setup(m => m.Name).Returns("aaa");
            mockFreight.Setup(m => m.Weight).Returns(0);
            mockFreight.Setup(m => m.Material).Returns("wood");
            mockFreight.Setup(m => m.IsStretching).Returns(false);
            //Weight + Weight / 1000 * 15 = 0
            Truckk truckk = new Truckk("5647877", 100);
            var result = truckk.LoadTruck(mockFreight.Object);
            Assert.AreEqual("Truck can loaded Freight with weight 0.", result);
        }
        [Test]
        public void LoadTruckTest_WhenLoadCapacityLower()
        {
            Mock<IFreight> mockFreight = new Mock<IFreight>();
            mockFreight.Setup(m => m.Name).Returns("aaa");
            mockFreight.Setup(m => m.Weight).Returns(0);
            mockFreight.Setup(m => m.Material).Returns("wood");
            mockFreight.Setup(m => m.IsStretching).Returns(false);
            //mockFreight.Setup(m => m.TotalWeight()).Returns(100); //*

            Truckk truckk = new Truckk("5647877", 5);
            var result = truckk.LoadTruck(mockFreight.Object);
            Assert.AreEqual($"Truck can't loaded Freight. The load is 5 kg heavier", result);
        }
    }
}