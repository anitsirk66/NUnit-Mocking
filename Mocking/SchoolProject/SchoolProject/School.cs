using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject
{
   public class School
    {
        private string name;
        private List<Student> students;

       
        public School(string name)
        {
            Name = name;
            Students = new List<Student>();
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.All(char.IsLetter))
                    throw new ArgumentException("Name must contain only letters.");
                name = value;
            }
        }

        public List<Student> Students { get; set; }

        public void AddStudent(string name, double grade)
        {
            Student student = new Student(name, grade);
            Students.Add(student);
            Console.WriteLine($"Added student {name}.");
        }

        public double AverageResultInRange(int start, int end)
        {
            if (Students.Count>0)
            {
                var selectedStudents = Students.Skip(start).Take(end - start + 1);
                return selectedStudents.Average(s => s.Grade);
            }
            throw new InvalidOperationException("No items in the list.");
        }

        public List<string> RemoveStudentsByGrade(double gradeThreshold)
        {
            var poorStudents = Students.Where(s => s.Grade < gradeThreshold).ToList();
            Students = Students.Where(s => s.Grade >= gradeThreshold).ToList();
            return poorStudents.Select(s => s.Name).ToList();
        }

        public List<Student> SortAscendingByName()
        {
            students = Students.OrderBy(s => s.Name).ToList();
            return students;
        }

        public List<Student> SortDescendingByGrade()
        {
            students= Students.OrderByDescending(s => s.Grade).ToList();
            return students;
        }

        public bool CheckStudentIsInSchool(string name)
        {
            return Students.Any(s => s.Name == name);
        }

        public string[] ProvideInformationAboutAllStudents()
        {
            return Students.Select(s => s.ToString()).ToArray();
        }

    }
}
