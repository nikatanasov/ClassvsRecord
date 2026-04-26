using System;
using System.Collections.Generic;
using System.Text;

namespace UniProject
{
    public class StudentRecordService
    {
        private List<StudentRecord> students = new List<StudentRecord>();

        public void AddStudent(StudentRecord student)
        {
            students.Add(student);
        }

        public StudentRecord FindByName(string name)
        {
            return students.FirstOrDefault(s => s.Name == name);
        }

        public bool ContainsStudent(StudentRecord student)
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
