using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace UniProject
{
    public static class Tests
    {
        public static void TestClassComparison()
        {
            Console.WriteLine("CLASS COMPARISON");
            var s1 = new StudentClass("Ivan", 20, 4.5);
            var s2 = new StudentClass("Ivan", 20, 4.5);

            Console.WriteLine($"s1 == s2 : {s1 == s2}");
            Console.WriteLine($"s1.Equals(s2) : {s1.Equals(s2)}");
            Console.WriteLine();
        }

        public static void TestRecordComparison()
        {
            Console.WriteLine("RECORD COMPARISON");
            var s1 = new StudentRecord("Ivan", 20, 4.5);
            var s2 = new StudentRecord("Ivan", 20, 4.5);

            Console.WriteLine($"s1 == s2 : {s1 == s2}");
            Console.WriteLine($"s1.Equals(s2) : {s1.Equals(s2)}");
            Console.WriteLine();
        }

        public static void TestRecordCopy()
        {
            Console.WriteLine("RECORD COPY");
            var s1 = new StudentRecord("Ivan", 20, 4.5);
            var s2 = s1 with { Age = 21, Grade = 5.0 };

            Console.WriteLine($"Original: {s1}");
            Console.WriteLine($"Copy with change: {s2}");
            Console.WriteLine();
        }

        public static void TestContainsDifference()
        {
            Console.WriteLine("CONTAINS TEST");

            var classList = new List<StudentClass>();
            classList.Add(new StudentClass("Ivan", 20, 4.5));

            var recordList = new List<StudentRecord>();
            recordList.Add(new StudentRecord("Ivan", 20, 4.5));

            var classSearch = new StudentClass("Ivan", 20, 4.5);
            var recordSearch = new StudentRecord("Ivan", 20, 4.5);

            Console.WriteLine($"Class Contains: {classList.Contains(classSearch)}");
            Console.WriteLine($"Record Contains: {recordList.Contains(recordSearch)}");

            Console.WriteLine();
        }

        public static void TestDifferentData()
        {
            Console.WriteLine("DIFFERENT DATA TEST");

            var c1 = new StudentClass("Ivan", 20, 4.5);
            var c2 = new StudentClass("Ivan", 21, 4.5);

            Console.WriteLine($"Class Equals (different age): {c1.Equals(c2)}");

            var r1 = new StudentRecord("Ivan", 20, 4.5);
            var r2 = new StudentRecord("Ivan", 21, 4.5);

            Console.WriteLine($"Record Equals (different age): {r1.Equals(r2)}");

            Console.WriteLine();
        }

        public static void PerformanceTestClass()
        {
            Console.WriteLine("PERFORMANCE TEST: CLASS");
            var list = new List<StudentClass>();
            var sw = Stopwatch.StartNew();

            for (int i = 0; i < 100000; i++)
            {
                list.Add(new StudentClass($"Student{i}", 20 + (i % 5), 4.0 + (i % 2)));
            }

            sw.Stop();
            Console.WriteLine($"Created 100000 StudentClass objects in {sw.ElapsedMilliseconds} ms");
            Console.WriteLine();
        }

        public static void PerformanceTestRecord()
        {
            Console.WriteLine("PERFORMANCE TEST: RECORD");
            var list = new List<StudentRecord>();
            var sw = Stopwatch.StartNew();

            for (int i = 0; i < 100000; i++)
            {
                list.Add(new StudentRecord($"Student{i}", 20 + (i % 5), 4.0 + (i % 2)));
            }

            sw.Stop();
            Console.WriteLine($"Created 100000 StudentRecord objects in {sw.ElapsedMilliseconds} ms");
            Console.WriteLine();
        }

        public static void MemoryTestClass()
        {
            Console.WriteLine("MEMORY TEST: CLASS");

            long before = GC.GetTotalMemory(true);

            var list = new List<StudentClass>();
            for (int i = 0; i < 100000; i++)
            {
                list.Add(new StudentClass($"Student{i}", 20, 4.5));
            }

            long after = GC.GetTotalMemory(true);

            Console.WriteLine($"Memory used by Class: {after - before} bytes");
            Console.WriteLine();
        }

        public static void MemoryTestRecord()
        {
            Console.WriteLine("MEMORY TEST: RECORD");

            long before = GC.GetTotalMemory(true);

            var list = new List<StudentRecord>();
            for (int i = 0; i < 100000; i++)
            {
                list.Add(new StudentRecord($"Student{i}", 20, 4.5));
            }

            long after = GC.GetTotalMemory(true);

            Console.WriteLine($"Memory used by Record: {after - before} bytes");
            Console.WriteLine();
        }

        public static void TestRealScenario()
        {
            Console.WriteLine("REAL SCENARIO TEST");

            var classService = new StudentService();
            var recordService = new StudentRecordService();

            var s1 = new StudentClass("Ivan", 20, 4.5);
            var s2 = new StudentClass("Maria", 21, 5.0);

            classService.AddStudent(s1);
            classService.AddStudent(s2);

            var r1 = new StudentRecord("Ivan", 20, 4.5);
            var r2 = new StudentRecord("Maria", 21, 5.0);

            recordService.AddStudent(r1);
            recordService.AddStudent(r2);

            Console.WriteLine("CLASS Contains:");
            Console.WriteLine(classService.ContainsStudent(new StudentClass("Ivan", 20, 4.5)));

            Console.WriteLine("RECORD Contains:");
            Console.WriteLine(recordService.ContainsStudent(new StudentRecord("Ivan", 20, 4.5)));

            Console.WriteLine();
        }

        public static void TestCustomClassComparison()
        {
            Console.WriteLine("CUSTOM CLASS COMPARISON");

            var s1 = new StudentClassCustomEquality("Ivan", 20, 4.5);
            var s2 = new StudentClassCustomEquality("Ivan", 20, 4.5);

            Console.WriteLine($"s1 == s2: {s1 == s2}");
            Console.WriteLine($"s1.Equals(s2): {s1.Equals(s2)}");
            Console.WriteLine();
        }
    }
}
