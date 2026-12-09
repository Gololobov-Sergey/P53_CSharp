using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    class City
    {
        int population;

        public void SetPopulation(int population)
        {
            this.population = population;
        }

        public int GetPopulation()
        {
            return population;
        }


        private int myVar;

        public int MyProperty
        {
            get { return myVar; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Population cannot be negative.");
                }
                myVar = value;
            }
        }

        public int Code { get; set; } = 512;


        string[] strings;

        public City(params string[] strings)
        {
            this.strings = strings;
        }
        
        public void Print()
        {
            foreach (var str in strings)
            {
                Console.WriteLine(str);
            }
        }   
    }
}
