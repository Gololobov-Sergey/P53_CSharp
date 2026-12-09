using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    partial class Student
    {
        public void Print2()
        {
            Console.WriteLine($"Name: {name}, Date of Birth: {dateOfBirth}, Group: {group}, University: {university}, Country: {country}");
        }
    }
}
