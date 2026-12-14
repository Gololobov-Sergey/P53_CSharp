using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    class Point
    {
        public int X { get; set; }
        public int Y { get; set; }


        public void Print()
        {
            Console.WriteLine($"X: {X}, Y: {Y}");
        }


        public static Point operator- (Point p)
        {
            return new Point { X = -p.X, Y = -p.Y };
        }

        public static Point operator++(Point p)
        {
            p.X++;
            p.Y++;
            return p;
        }


        public static Point operator+(Point p1, Point p2)
        {
            return new Point { X = p1.X + p2.X, Y = p1.Y + p2.Y };
        }

        public static Point operator +(Point p1, int n)
        {
            return new Point { X = p1.X + n, Y = p1.Y + n };
        }

        public static Point operator +(int n, Point p1)
        {
            return new Point { X = p1.X + n, Y = p1.Y + n };
        }

        public static bool operator == (Point p1, Point p2)
        {
            return p1.X == p2.X && p1.Y == p2.Y;
        }

        public static bool operator !=(Point p1, Point p2)
        {
            return p1.X != p2.X || p1.Y != p2.Y;
        }

        public static bool operator true(Point p1)
        {
            return p1.X != 0 || p1.Y != 0;
        }

        public static bool operator false(Point p1)
        {
            return p1.X == 0 && p1.Y == 0;
        }

        public static Point operator &(Point p1, Point p2)
        {
            return new Point { X = 0, Y = 0 };
        }

        public static /*explicit*/ implicit operator float (Point p)
        {
            return (float)Math.Sqrt(Math.Pow(p.X, 2) + Math.Pow(p.Y, 2));
        }

        public static explicit /*implicit*/ operator City(Point p)
        {
            return new City { Code = 44 };
        }
    }
}
