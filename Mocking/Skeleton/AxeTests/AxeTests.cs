using Skeleton;
using Moq;
namespace AxeTests
{
    public class AxeTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Attack()
        {
            Mock<IAxe> mockAxe =new Mock<IAxe>();
            mockAxe.Setup(x => x.durabilityPoints).Returns(10); 
            mockAxe.Setup(x => x.attackPoints).Returns(10); 
        }
    }
}