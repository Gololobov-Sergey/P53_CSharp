using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    public class Matrix
    {
        public int[,] Data { get; set; }
        public Matrix(int rows, int cols)
        {
            Data = new int[rows, cols];
        }
        public void Input()
        {
            for (int i = 0; i < Data.GetLength(0); i++)
            {
                for (int j = 0; j < Data.GetLength(1); j++)
                {
                    Console.Write("[" + i + "," + j + "] = ");
                    Data[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }
        public void Input(int min, int max)
        {
            Random rnd = new Random();
            for (int i = 0; i < Data.GetLength(0); i++)
            {
                for (int j = 0; j < Data.GetLength(1); j++)
                {
                    Data[i, j] = rnd.Next(min, max + 1);
                }
            }
        }
        public void Print()
        {
            for (int i = 0; i < Data.GetLength(0); i++)
            {
                for (int j = 0; j < Data.GetLength(1); j++)
                {
                    Console.Write(Data[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
        public int Max()
        {
            int max = Data[0, 0];
            foreach (int x in Data)
            {
                if (x > max)
                {
                    max = x;
                }
            }
            return max;
        }
        public int Min()
        {
            int min = Data[0, 0];
            foreach (int x in Data)
            {
                if (x < min)
                {
                    min = x;
                }
            }
            return min;
        }

        public int this[int row, int col]
        {
            get { return Data[row, col]; }
            set { Data[row, col] = value; }
        }

        public int this[string row, string col]
        {
            get { return Data[0, 0]; }
            set { Data[0, 0] = value; }
        }
    }
}
