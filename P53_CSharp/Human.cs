using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    internal /*sealed*/ abstract class Human
    {
        public int id;
        protected string? name;

        public Human(int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public override string ToString()
        {
            return $"Id: {id}, Name: {name}";
        }

        public virtual void Info()
        {
            Console.WriteLine("I`m Human");
        }

        public abstract void Job();
    }

    class Employee : Human
    {
        new int id;
        int salary;
        public Employee(int id, string name, int salary) : base(id, name)
        {
            this.salary = salary;
        }

        public override string ToString()
        {
            return base.ToString() + $", Salary: {salary}";
        }

        public override void Info()
        {
            Console.WriteLine("I`m Employee");
        }

        public override void Job()
        {
            Console.WriteLine("I`m worker"); ;
        }
    }
}
