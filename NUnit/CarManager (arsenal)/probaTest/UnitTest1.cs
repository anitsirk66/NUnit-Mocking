namespace probaTest
{
  
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void MakeProba()
        {
            Assert.Throws<ArgumentException>(() => new Car("", "2XT", 5.5, 60), "Make cannot be null or empty!");
        }
        [Test]
        public void ModelProba()
        {
            Assert.Throws<ArgumentException>(() => new Car("McLaren", "", 5.5, 60), "Model cannot be null or empty!");
        }
        [Test]
        public void FuelConsumptionProba()
        {
            Assert.Throws<ArgumentException>(() => new Car("McLaren", "2XT", 0, 60), "Fuel consumption cannot be zero or negative!");
        }
        [Test]
        public void FuelCapacityProba()
        {
            Assert.Throws<ArgumentException>(() => new Car("McLaren", "2XT", 5.5, 0), "Fuel capacity cannot be zero or negative!");
        }

        

        /*[TestCase(-5)]
        public void FuelToRefuelThrowsException(double fuelToRefuel)
        {
            Car car = new Car("McLaren", "2XT", 5.5, 60);
            Assert.Throws<ArgumentException>(() => car.Refuel(fuelToRefuel), "Fuel amount cannot be zero or negative!");
        }
        */
         [Test]
        public void FuelToRefuelThrowsException()
        {
            Car car = new Car("McLaren", "2XT", 5.5, 60);
            Assert.Throws<ArgumentException>(() => car.Refuel(-5), "Fuel amount cannot be zero or negative!");  //?
        }
         

        [Test]
        public void RefuelMethodWrongCalc()
        {
            Car car = new Car("McLaren", "2XT", 5.5, 60);
            car.Refuel(5);
            Assert.AreEqual(5, car.FuelAmount, "Inorrect");
        }
        [Test]
        public void FuelAmountDoesNotExceedFuelCaapcity()
        {
            Car car = new Car("McLaren", "2XT", 5.5, 60);
            car.Refuel(61);
            Assert.AreEqual(car.FuelAmount, car.FuelCapacity); //naobratno ppc
        }


        [Test]
        public void DriveException()
        {
            Car car = new Car("McLaren", "2XT", 5.5, 60);
            //car.Drive(100); //fuelneeded = 5.5
            car.Refuel(5);
            Assert.Throws<InvalidOperationException>(() => car.Drive(100), "You don't have enough fuel to drive!");
        }
        [Test]
        public void DriveCalc()
        {
            Car car = new Car("McLaren", "2XT", 5.5, 60);
            car.Refuel(10);
            car.Drive(100);
            Assert.AreEqual(4.5, car.FuelAmount);
        }
    }

}