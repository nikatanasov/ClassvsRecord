using System;
using System.Collections.Generic;
using System.Text;

namespace UniProject
{
    public class StudentClassCustomEquality
    {
        private string v1;
        private int v2;
        private double v3;

        public StudentClassCustomEquality(string v1, int v2, double v3)
        {
            this.v1 = v1;
            this.v2 = v2;
            this.v3 = v3;
        }

        public string Name { get; set; }
        public int Age { get; set; }
        public double Grade { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is not StudentClassCustomEquality other)
                return false;

            return Name == other.Name &&
                   Age == other.Age &&
                   Grade == other.Grade;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Age, Grade);
        }
    }
}
