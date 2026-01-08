using RestaurantProject;
using System.Xml.Linq;

namespace ChefTests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Name_exception()
        {
            Assert.Throws<ArgumentException>(() => new Chef(" ", "Italian", 3), "Name cannot be an empty string.");
        }
        [Test]
        public void Specialty_exception()
        {
            Assert.Throws<ArgumentException>(() => new Chef("Ivan Manchev", " ", 3), "Specialty cannot be an empty string.");
        }
        [Test]
        public void Experience_exception()
        {
            Assert.Throws<ArgumentException>(() => new Chef("Ivan Manchev", "Italian", -5), "Experience years must be non-negative.");
        }
        [Test]
        public void ConstructorTest()
        {
            Chef chef = new Chef("Ivan Manchev", "Italian", 8);
            Assert.That(chef.Name, Is.EqualTo("Ivan Manchev"));
            Assert.That(chef.Specialty, Is.EqualTo("Italian"));
            Assert.That(chef.ExperienceYears, Is.EqualTo(8));
        }

        [TestCase("Italian", true)]
        [TestCase("Bulgarian", true)]
        public void CanCookDishWhenDishesMstch(string dishType, bool expectedResult)
        {
            Chef chef = new Chef("Gordon", dishType, 8);
            bool result = chef.CanCookDish(dishType);
            Assert.AreEqual(expectedResult, result);
        }
        


        [TestCase("Italian", true)]
        public void CanCookDishWhenExperienceIsSufficient(string falseSpecialty, bool expectedRes)
        {
            Chef chef = new Chef("Rou", falseSpecialty, 15);
            bool actual = chef.CanCookDish("Bulgarian");
            Assert.AreEqual(expectedRes, actual);

        }

        [TestCase("Italian", false)]
        public void CanCookDishFalse(string falseSpecialty, bool expectedRes)
        {
            Chef chef = new Chef("Rou", falseSpecialty, 5);
            bool actual = chef.CanCookDish("Bulgarian");
            Assert.AreEqual(expectedRes, actual);

        }
        

        [Test]
        public void DescribeChefTest()
        {
            Chef chef = new Chef("Rou", "Arabian", 15);
            string actualresult = chef.DescribeChef();
            Assert.AreEqual($"Chef Rou, specialty: Arabian, years of experience: 15.", actualresult);
        }
    }
}