using System;
using System.Collections.Generic;
using System.Text;

namespace UniProject
{
    public class StudentService
    {
        private List<StudentClass> students = new List<StudentClass>();

        public void AddStudent(StudentClass student)
        {
            students.Add(student);
        }

        public StudentClass FindByName(string name)
        {
            return students.FirstOrDefault(s => s.Name == name);
        }

        public bool ContainsStudent(StudentClass student)
        {
            return students.Contains(student);
        }

        public void PrintAll()
        {
            foreach (var s in students)
            {
                Console.WriteLine(s);
            }
        }
    }
}
