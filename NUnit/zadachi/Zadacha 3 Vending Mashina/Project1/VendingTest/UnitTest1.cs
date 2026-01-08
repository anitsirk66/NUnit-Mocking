namespace VendingTest
{
    using NuGet.Frameworks;
    using Project1;
    using System.Diagnostics;

    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Constructor_Test()
        {
            VendingCoffeeMachine machine = new VendingCoffeeMachine(200, 60);
            Assert.AreEqual(200, machine.CoffeeAmount);
            Assert.AreEqual(60, machine.MilkAmount);
            Assert.AreEqual(1.50, machine.CoffeePrice); //?
            Assert.AreEqual(2.00, machine.CoffeeWithMilkPrice); //?
        }
        [Test]
        public void Coffee_Amount_Exception()
        {
            Assert.Throws<ArgumentException>(() => new VendingCoffeeMachine(-130, 60), "Количество кафе не може да бъде отрицателно.");
        }
        [Test]
        public void Milk_Amount_Exception()
        {
            Assert.Throws<ArgumentException>(() => new VendingCoffeeMachine(130, -20), "Количество мляко не може да бъде отрицателно.");
        }


        [TestCase(3)]
        public void OrderCoffee_ValidChoice(int choice)
        {
            VendingCoffeeMachine vendingmachine = new VendingCoffeeMachine(200, 60);
            Assert.Throws<ArgumentException>(() => vendingmachine.OrderCoffee(choice, 1.50), "Невалиден избор. Моля, изберете 1 за кафе или 2 за кафе с мляко.");
        }

        [TestCase(1)]
        [TestCase(2)]
        public void OrderCoffee_NotEnough_Coffee(int choice)
        {
            VendingCoffeeMachine vending = new VendingCoffeeMachine(9, 60);
            //var result = vending.OrderCoffee(1, 1.20);
            Assert.Throws<InvalidOperationException>(() => vending.OrderCoffee(choice, 1.20), "Недостатъчно кафе за приготвяне на напитката.");
        }

        [Test]
        public void OrderCoffee_NotEnough_Milk()
        {
            VendingCoffeeMachine vending = new VendingCoffeeMachine(200, 30);
            Assert.Throws<InvalidOperationException>(() => vending.OrderCoffee(2, 2.00), "Недостатъчно мляко за приготвяне на напитката.");
        }

        [Test]
        public void InsertedAmount_IsNotEnough()
        {
            VendingCoffeeMachine vending = new VendingCoffeeMachine(200, 60);
            //deficit = 1.50 - 1.00 = 0.50;
            var result = Assert.Throws<ArgumentException>(() => vending.OrderCoffee(1, 1.00));
            Assert.That(result.Message, Is.EqualTo($"Недостатъчно средства. Напитката струва {1.50:F2} лв, а вие сте въвели {1.00:F2} лв. Трябват още {0.50:F2} лв."));
        }

        [TestCase(1)]
        [TestCase(2)]
        public void DecreaseCoffeeAmount(int choice)
        {
            VendingCoffeeMachine vending = new VendingCoffeeMachine(200, 60);
            vending.OrderCoffee(choice, 1.50);
            Assert.AreEqual(190, vending.CoffeeAmount);
        }
        [Test]
        public void DecreaseMilkAmount()
        {
            VendingCoffeeMachine vending = new VendingCoffeeMachine(200, 60);
            vending.OrderCoffee(2, 2.00);
            Assert.AreEqual(10, vending.MilkAmount);
        }

        [Test]
        public void Change()   
        {
            VendingCoffeeMachine vending = new VendingCoffeeMachine(200, 60);
            //change = 2.40 - 2.00 = 0.40;
            string result = vending.OrderCoffee(2, 2.40);
            Assert.That(result, Is.EqualTo($"Напитката е приготвена. Вашето ресто: {0.40:F2} лв."));
        }

        [Test]
        public void GetRemainingCoffee()
        {
            VendingCoffeeMachine vending = new VendingCoffeeMachine(200, 60);
            vending.OrderCoffee(1, 1.50);
            double value = vending.GetRemainingCoffee();
            Assert.AreEqual(value, vending.CoffeeAmount);
        }
        [Test]
        public void GetRemainingMilk()
        {
            VendingCoffeeMachine vending = new VendingCoffeeMachine(200, 60);
            vending.OrderCoffee(1, 1.50);
            double value = vending.GetRemainingMilk();
            Assert.AreEqual(value, vending.MilkAmount);
        }
    }
}