using RestaurantProject;
using Moq;
using System.Xml.Linq;

namespace RestaurantTests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void RestaurantConstructorTest()
        {
            Restaurant restaurant = new Restaurant("La La Land", "chinese");
            Assert.AreEqual("La La Land", restaurant.Name);
            Assert.AreEqual("chinese", restaurant.CuisineType);
        }
        [Test]
        public void NameException()
        {
            Assert.Throws<ArgumentException>(() => new Restaurant(" ", "chinese"), "Name cannot be an empty string.");
        }
        [Test]
        public void CuisineTypeException()
        {
            Assert.Throws<ArgumentException>(() => new Restaurant("La La Land", " "), "Cuisine type cannot be an empty string.");
        }
        [Test]
        public void AssignChefYes()
        {
            Mock<IChef> mockChef = new Mock<IChef>();
            mockChef.Setup(p => p.Name).Returns("Gordon");
            mockChef.Setup(p => p.Specialty).Returns("French");
            mockChef.Setup(p => p.ExperienceYears).Returns(8);

            Restaurant restaurant = new Restaurant("La La", "French");
            string result = restaurant.AssignChef(mockChef.Object);
            Assert.AreEqual($"Chef Gordon has been assigned to the La La restaurant.", result);
        }
        [Test]
        public void AssignChefNo()
        {
            Mock<IChef> mockChef = new Mock<IChef>();
            mockChef.Setup(p => p.Name).Returns("Rou");
            mockChef.Setup(p => p.Specialty).Returns("Italian");
            mockChef.Setup(p => p.ExperienceYears).Returns(9);

            Restaurant restaurant = new Restaurant("La La", "French");
            string result = restaurant.AssignChef(mockChef.Object);
            Assert.AreEqual($"Chef Rou cannot be assigned to the La La restaurant. Specialty mismatch.", result);
        }
        [Test]  //no chef assigned
        public void CanPrepareDish()
        {
            Mock<IChef> mockChef = new Mock<IChef>();
            mockChef.Setup(c => c.Name).Returns("Fiery");
            mockChef.Setup(c => c.Specialty).Returns("Pasta");
            mockChef.Setup(r => r.ExperienceYears).Returns(2);

            mockChef.Setup(p => p.CanCookDish("Pasta")).Returns(true);
            var restaurant = new Restaurant("Fancy Italian Place", "Pasta");
            restaurant.AssignChef(mockChef.Object);

            var result = restaurant.PrepareDish("Pasta");

            Assert.AreEqual("The dish Pasta has been successfully prepared by Chef Fiery.", result);
        }  

        [Test]
        public void CannotPreapareDish()
        {
            Mock<IChef> mockChef = new Mock<IChef>();
            mockChef.Setup(m => m.Name).Returns("Silvena Rou");
            mockChef.Setup(m => m.Specialty).Returns("Arabian");  
            mockChef.Setup(m => m.ExperienceYears).Returns(6);

            mockChef.Setup(m => m.CanCookDish("Pasta")).Returns(false);

            var restaurant = new Restaurant("Fancy Italian Place", "Arabian");
            restaurant.AssignChef(mockChef.Object);

            var result = restaurant.PrepareDish("Pasta");

            Assert.AreEqual("The dish Pasta cannot be prepared by Chef Silvena Rou.", result);
        }
        [Test]
        public void DescribeResaturant_WhenNoChefIsAssigned()
        {
            Restaurant restaurant = new Restaurant("La La", "Mexican");
            var result = restaurant.DescribeRestaurant();
            Assert.AreEqual($"Restaurant La La, cuisine type: Mexican, chef: No chef assigned.", result);
        }
        [Test]
        public void DescribeRestaurant_WhenChefIsAssigned()
        {
            Restaurant restaurant = new Restaurant("La La", "Mexican");

            Mock<IChef> mockChef = new Mock<IChef>();
            mockChef.Setup(m => m.Name).Returns("Silvena Rou");
            mockChef.Setup(m => m.Specialty).Returns("Mexican");  
            mockChef.Setup(m => m.ExperienceYears).Returns(6);

            restaurant.AssignChef(mockChef.Object); //chef da ne e null
            var result = restaurant.DescribeRestaurant();
            Assert.AreEqual($"Restaurant La La, cuisine type: Mexican, chef: Silvena Rou.", result);
        }
    }
}