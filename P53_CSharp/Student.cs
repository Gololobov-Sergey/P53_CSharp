using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
     public partial class Student
    {
        public static string university;

        public const string country = "Ukraine";

        public readonly string group;

        string name = "Vasya Pupkin";

        DateOnly dateOfBirth;

        static Student()
        {
            university = "IT STEP";
        }

        public Student()
        {
            group = "P53";
            dateOfBirth = new DateOnly(2000, 12, 31);
        }

        public Student(string name, DateOnly dateOfBirth, string group)
        {
            this.name = name;
            this.dateOfBirth = dateOfBirth;
            this.group = group;
        }

        public void Print()
        {
            Console.WriteLine($"Name: {name}, Date of Birth: {dateOfBirth}, Group: {group}, University: {university}, Country: {country}");
        }
    }
}
