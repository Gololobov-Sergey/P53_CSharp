using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    struct Point
    {
        public int X;
        public int Y;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Print()
        {
            Console.WriteLine($"X: {X}, Y: {Y}");
        }
    }
}
