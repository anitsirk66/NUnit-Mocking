namespace CarTestProject
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void InvalidMakeInput()
        {
            Assert.Throws<ArgumentException>(() => new Car("", "Corolla", 6.5, 50), "Make cannot be null or empty!");
        }
        [Test]
        public void InvalidModelInput()
        {
            Assert.Throws<ArgumentException>(() => new Car("Mazda", "", 6.5, 50), "Model cannot be null or empty!");
        }
        [Test]
        public void InvalidFuelConsuptionInput()
        {
            Assert.Throws<ArgumentException>(() => new Car("Tesla", "Cybertruck", 0, 50), "Fuel consumption cannot be zero or negative!");
        }
        [Test]
        public void InvalidFuelCapacityInput()
        {
            Assert.Throws<ArgumentException>(() => new Car("Tesla", "Cybertruck", 6.5, -10), "Fuel capacity cannot be zero or negative!");
        }



        [TestCase(-5.6)]
        public void RefuelMethodThrowingException(double invalidFueltoRefuel)
        {
            Car car = new Car("Tesla", "Cybertruck", 6.5, 50);
            Assert.Throws<ArgumentException>(() => car.Refuel(invalidFueltoRefuel), "Fuel amount cannot be zero or negative!");
        }
        [Test]
        public void RefuelMethodCalculatesIncorrectly()
        {
            Car car = new Car("Audi", "RM 260", 10.5, 60);
            car.Refuel(25);
            Assert.AreEqual(25, car.FuelAmount, "Incorrect calculation!");
        }
        [Test]
        public void RefuelMethod_FuelAmount_ShouldnotExceed_FuelCapacity()  
        {
            Car car = new Car("Audi", "RM 260", 6.5, 50);
            car.Refuel(51);  //izpulnqva if-a
            Assert.AreEqual(car.FuelCapacity, car.FuelAmount);
        }


        [Test]
        public void DriveMethod_FuelNeeded_ThrowsException() 
        {
            Car car = new Car("Audi", "MX", 6.5, 50);
            //fuelneeded = 100 / 100 * FuelConsumption = 100/100 * 6.5 = 6.5
            car.Refuel(5);
            Assert.Throws<InvalidOperationException>(() => car.Drive(100), "You don't have enough fuel to drive!");
        }
        [Test]
        public void DriveMethod_Decreases_FuelAmount_InCorrectly()  
        {
            Car car = new Car("Audi", "MX", 6.5, 50);
            
            car.Refuel(20);
            car.Drive(100); // fuelneeded = 100/100 * 6.5 = 6.5

            //fuelamount = 20  => fielAmount-=fuelNeeded = 20-6.5 = 13.5
            Assert.AreEqual(13.5, car.FuelAmount);
        }
    }
}