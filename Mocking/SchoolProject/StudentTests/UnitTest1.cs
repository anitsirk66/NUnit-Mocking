using SchoolProject;
namespace StudentTests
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
            Student student = new Student("Ivan", 5.20);
            Assert.That("Ivan", Is.EqualTo(student.Name));
            Assert.That(5.20, Is.EqualTo(student.Grade));
        }
        [Test]
        public void Name_Exception()
        {
            Assert.Throws<ArgumentException>(() => new Student("Ivan4", 5.20), "Name must contain only letters.");
        }
        [Test]
        public void Grade_Exception()
        {
            Assert.Throws<ArgumentException>(() => new Student("Ivan", 10001), "Grade is out of range.");
        }
        [Test]
        public void StringMethod_CorrectReturn()
        {
            Student student = new Student("Ivan", 5.20);
            string result = student.ToString();
            Assert.AreEqual("Student Ivan has 5.20.", result);
        }
    }
}