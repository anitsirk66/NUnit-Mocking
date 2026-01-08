using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject
{
    public interface IStudent
    {
        string Name { get; set; }
        List<Student> Students { get; set; }

        void AddStudent(string name, double grade);
        double AverageResultInRange(int start, int end);
        List<string> RemoveStudentsByGrade(double gradeThreshold);

        List<Student> SortAscendingByName();
        List<Student> SortDescendingByGrade();
        bool CheckStudentIsInSchool(string name);

        string[] ProvideInformationAboutAllStudents();

    }
}
