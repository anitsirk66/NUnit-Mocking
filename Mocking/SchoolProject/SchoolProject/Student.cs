using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject
{
   public class Student
    {
        private string name;
        private double grade;

        public Student() { }

        public Student(string name, double grade)
        {
            Name = name;
            Grade = grade;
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

        public double Grade
        {
            get { return grade; }
            set
            {
                if (value < -10000 || value > 10000)
                    throw new ArgumentException("Grade is out of range.");
                grade = value;
            }
        }

        public override string ToString()
        {
            return $"Student {Name} has {Grade:f2}.";
        }
    }
}
