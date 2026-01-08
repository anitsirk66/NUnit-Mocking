using SchoolProject;

internal class Program
{
    private static void Main(string[] args)
    {
        var school = new School("PPMG");

        string input = Console.ReadLine();
        while (input != "END")
        {
            var parts = input.Split(' ');
            var command = parts[0];

            switch (command)
            {
                case "Add":
                    var name = parts[1];
                    var grade = double.Parse(parts[2]);
                    school.AddStudent(name, grade);
                    break;

                case "Print":
                    foreach (var info in school.ProvideInformationAboutAllStudents())
                    {
                        Console.WriteLine(info);
                    }
                    break;

                case "SortByName":
                    school.Students = school.SortAscendingByName();
                    break;

                case "SortByGrade":
                    school.Students = school.SortDescendingByGrade();
                    break;

                case "CheckStudent":
                    var studentName = parts[1];
                    if(school.CheckStudentIsInSchool(studentName))
                    {
                        Console.WriteLine($"Student {studentName} is available.");
                    }
                    else
                    {
                        Console.WriteLine($"Student {studentName} is not available.");
                    }
                    break;

                case "AverageResult":
                    int startIndex = int.Parse(parts[1]);
                    int endIndex = int.Parse(parts[2]);
                    Console.WriteLine($"Average result: {school.AverageResultInRange(startIndex, endIndex):f2}");
                    break;

                case "RemoveStudents":
                    var gradeThreshold = double.Parse(parts[1]);
                    var removedStudents = school.RemoveStudentsByGrade(gradeThreshold);
                    Console.WriteLine($"Deleted students: {string.Join(", ", removedStudents)}");
                    break;
            }

            input = Console.ReadLine();
        }
    }
}