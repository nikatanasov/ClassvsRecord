using System;
using UniProject;

namespace UniProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CLASS vs RECORD\n");

            Tests.TestClassComparison();
            Tests.TestRecordComparison();
            Tests.TestRecordCopy();

            Tests.TestContainsDifference();
            Tests.TestDifferentData();

            Tests.PerformanceTestClass();
            Tests.PerformanceTestRecord();

            Tests.MemoryTestClass();
            Tests.MemoryTestRecord();

            Tests.TestCustomClassComparison();
            Console.ReadLine();
        }
    }
}
