using System;

namespace CAStudentRecord
{
    class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student
            {
                StudentName = "Ward Alsmreen",
                StudentId = "202410157",
                StudentGpa = 3.4
            };
            Student student2 = new Student
            {
                StudentName = "Zaid Alrosan",
                StudentId = "202311112",
                StudentGpa = 6.3
            };

            student1.DisplayRecord();
            Console.WriteLine("\n~~~~~~~~~~~~~~~~~~~~~~~~~~");
            student2.DisplayRecord();
        }
    }

    class Student
    {
        private string studentName;
        private string studentId;
        private double studentGpa;

        public string StudentName
        {
            get
            {
                return studentName;
            }
            set
            {
                studentName = value;
            }
        }

        public string StudentId
        {
            get
            {
                return studentId;
            }
            set
            {
                studentId = value;
            }
        }

        public double StudentGpa
        {
            get
            {
                return StudentGpa;
            }
            set
            {
                if (value >= 0 && value <= 4)
                    studentGpa = value;
                else
                    studentGpa = -1;
            }
        }

        public void DisplayRecord()
        {
            if(studentGpa != -1)
            {
                Console.WriteLine($"Student name: {studentName}\n" +
                              $"Student Id: {studentId}\n" +
                              $"Student GPA: {studentGpa}\n");
            }
            else
            {
                Console.WriteLine($"Student name: {studentName}\n" +
                              $"Student Id: {studentId}\n" +
                              $"Student GPA is invalid value\n");
            }
        }
    }
}