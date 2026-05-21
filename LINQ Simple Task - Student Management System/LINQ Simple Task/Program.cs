namespace LINQ_Simple_Task
{
    internal class Program
    {
        class Student
        {
            public int Id { get; set; }
            public string ?  Name { get; set; }
            public int Age { get; set; }
            public string ? Department { get; set; }
            public double Grade { get; set; }
        }


        static void Main(string[] args)
        {
            List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Ali", Age = 20, Department = "CS", Grade = 90 },
            new Student { Id = 2, Name = "Sara", Age = 22, Department = "IT", Grade = 75 },
            new Student { Id = 3, Name = "Mona", Age = 21, Department = "CS", Grade = 88 },
            new Student { Id = 4, Name = "Omar", Age = 23, Department = "IS", Grade = 60 },
            new Student { Id = 5, Name = "Lina", Age = 20, Department = "IT", Grade = 95 },
            new Student { Id = 6, Name = "Ahmed", Age = 24, Department = "CS", Grade = 70 }
        };

            Console.WriteLine("=== Student Management System ===");
            //1)Get all students with grades greater than 80
            var result1 = students.Where(s=> s.Grade > 80);
            Console.WriteLine("1)Students with grades greater than 80: ");
            foreach (var student in result1) {
                Console.WriteLine(student.Name);
            }
            Console.WriteLine("==============================================");

            //2)Print only student names
            var result2 = students.Select(s => s.Name);
            Console.WriteLine("2)All Student Names: ");
            foreach (var student in result2)
            {
                Console.WriteLine(student); 
            }

            Console.WriteLine("==============================================");

            // 3. Get the first student in CS department
            var result3 = students.FirstOrDefault(s => s.Department == "CS");
            Console.WriteLine("3)First student in CS department: ");
            if (result3 != null)
            {
                Console.WriteLine("First student in CS Department: " + result3.Name);
            }
            else
            {
                Console.WriteLine("First student in CS Department: None found");
            }

            Console.WriteLine("==============================================");

            // 4. Sort students by grade descending
            var result4 = students.OrderByDescending(s => s.Grade);
            Console.WriteLine("4)Students sorted by Grade (Descending): ");
            foreach (var student in result4)
            {
                Console.WriteLine($"{student.Name}: {student.Grade}");
            }
            Console.WriteLine("==============================================");

            // 5. Calculate average grade
            double result5 = students.Average(s => s.Grade);
            Console.WriteLine("5)Calculate average grade of student: ");
            Console.WriteLine($"Average Grade: {result5:F1}");
            Console.WriteLine("==============================================");

            // 6. Count students in IT department
            int result6= students.Count(s => s.Department == "IT");
            Console.WriteLine("6)Count students in IT department: ");
            Console.WriteLine($"Number of students in IT Department: {result6}");
            Console.WriteLine("==============================================");

            // 7: Get highest grade student
            double maxGrade = students.Max(s => s.Grade);
            var topStudent = students.FirstOrDefault(s => s.Grade == maxGrade);
            Console.WriteLine("7)Highest grade student: ");
            Console.WriteLine($"Top Student: {topStudent?.Name}");

        }
    }
}
