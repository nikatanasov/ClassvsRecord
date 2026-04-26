using System;
using System.Collections.Generic;
using System.Text;

namespace UniProject
{
    public class StudentClass
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double Grade { get; set; }

        public StudentClass(string name, int age, double grade)
        {
            Name = name;
            Age = age;
            Grade = grade;
        }

        public override string ToString()
        {
            return $"StudentClass {{ Name = {Name}, Age = {Age}, Grade = {Grade} }}";
        }
    }
}
