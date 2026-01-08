
using SchoolProject;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Threading.Channels;
using System.Xml.Linq;
namespace SchoolTests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void SchoolName_Exception()
        {
            Assert.Throws<ArgumentException>(() => new School("PPMG3"), "Name must contain only letters.");
        }
        [Test]
        public void ConstructorTest() 
        {
            School school = new School("PPMG");
            Assert.That(school.Name, Is.EqualTo("PPMG"));
            Assert.That(school.Students, Is.Empty);
        }

        [TestCase("Ivan",5.40)]
        [TestCase("Pesho",4.32)] 
        public void AddStudent_AddsAStudent(string name, double grade)    
        {
            School school = new School("Antim");
            school.AddStudent(name, grade);
            Assert.AreEqual(school.Students[0].Name, name);
            Assert.AreEqual(school.Students[0].Grade,grade);
        }

        [Test]
        public void AverageResult_WhenCountGreaterThan0()
        {
            School school = new School("Antim");

            Student student = new Student("Ivan", 4.32);
            Student student2 = new Student("Pesho", 4.58);
            Student student3 = new Student("Noah", 6.00);
            Student student4 = new Student("Peter", 2.49);
            school.Students.Add(student);
            school.Students.Add(student2);
            school.Students.Add(student3);
            school.Students.Add(student4);

            var result = school.AverageResultInRange(0, 2);
            Assert.AreEqual(4.966666666666667, result);
        }
        [Test]
        public void AverageResult_Exception()
        {
            School school = new School("PPMG");
            Assert.Throws<InvalidOperationException>(() => school.AverageResultInRange(0, 3), "No items in the list.");
        }
        [TestCase(4.50)]
        public void RemoveStudentByGrade_CorrectReturn(double gradeThreshold)
        {
            School school = new School("Tekstil");
            Student student1 = new Student("Ivan", 4.32);
            Student student2 = new Student("Pesho", 4.58);
            Student student3 = new Student("Noah", 6.00);
            Student student4 = new Student("Peter", 2.49);
            school.Students.Add(student1);
            school.Students.Add(student2);
            school.Students.Add(student3);
            school.Students.Add(student4);

            var resultList = school.RemoveStudentsByGrade(gradeThreshold).ToList();

            List<Student> mypoorstudents = new List<Student>();
            mypoorstudents.Add(student1); 
            mypoorstudents.Add(student4); 
            Assert.AreEqual(mypoorstudents.Select(s=>s.Name), resultList);

        }
        [Test]
        public void SortAscendingByName_CorrectReturn()
        {
            School school = new School("Tekstil");
            var sortedstudents = school.Students.OrderBy(s=>s.Name).ToList();
            Assert.AreEqual(school.SortAscendingByName(), sortedstudents);
        }
        [Test]
        public void SortDescendingByGrade_CorrectReturn()
        {
            School school = new School("Tekstil");
            var sortedstudents = school.Students.OrderByDescending(s=>s.Grade).ToList();
            Assert.AreEqual(school.SortDescendingByGrade(), sortedstudents);
        }
        [TestCase("Ivan")]
        public void CheckStudentIsInSchool_RetFalse(string name)
        {
            School school = new School("Tekstil");
            //school.AddStudent("Alice", 4.90);
            var result = school.CheckStudentIsInSchool(name);
            Assert.AreEqual(false,result);
        }
        [TestCase("Ivan")]
        public void CheckStudentIsInSchool_RetTrue(string name)
        {
            School school = new School("Tekstil");
            school.AddStudent(name, 4.90);
            var result = school.CheckStudentIsInSchool(name);
            Assert.AreEqual(true, result);
        }
        [Test]
        public void ProvideInformationAboutAllStudents()  
        {
            School school = new School("Tekstil");
            school.AddStudent("Ivan", 4.90);
            var result = school.ProvideInformationAboutAllStudents();
            //Assert.Contains("Student Ivan has 4.90.", result);
            Assert.That(result, Is.EquivalentTo(new[] { "Student Ivan has 4.90." }));

        }
    }
}