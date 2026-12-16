using Microsoft.VisualBasic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;

namespace P53_CSharp
{
    internal class Program
    {

        static void MyFunc(ref int[] arr, ref int a, out int b)
        {
            Console.WriteLine("In Func");
            Console.WriteLine(arr[0]);
            Console.WriteLine(a);
            //arr[0] = 1000;
            arr = new int[] {7,87,98,9,0,9,8 };
            a = 999;
            Console.WriteLine("-----------");
            Console.WriteLine(arr[0]);
            Console.WriteLine(a);

            b = 555;
        }

        static int GetSum(params int[] arr)
        {
            int s = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                s += arr[i];
            }
            return s;
        }

        static void F1()
        {
            F2();
        }

        static void F2()
        {
            try
            {
                int a = Convert.ToInt32(Console.ReadLine());
                int b = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(a / b);
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
                throw; // new DivideByZeroException("Division by zero 222 is not allowed.", ex);
            }

            
        }


        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "P53 C#";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.BackgroundColor = ConsoleColor.Blue;
            //Console.SetWindowSize(30, 15);
            //Console.SetBufferSize(30, 15);
            Console.Clear();


            //// 16.12.2026 ////
            ///

         
            //Human h = new Human(1, "Vasya Pupkin");
            //h.Info();
            //Console.WriteLine(h);

            Human e = new Employee(2, "Petrik Pyatochkin", 1000);
            Console.WriteLine(e);
            e.Info();
            e.Job();

            //Human[] hh = { h, e };

            

            //// 14.12.2026 ////


            //Apple a1 = new Apple { Color = "red", Weight = 10 };
            //Apple a2 = new Apple { Color = "green", Weight = 20 };
            //Kompot k = a1 + a2;
            //Apple a3  = new Apple { Color = "yellow", Weight = 15 };
            //k += a3;
            //k += new Ingradient { Named = "Sugar", Weight = 10 };
            //k += new Ingradient { Named = "Water", Weight = 1000 };
            //k += new Ingradient { Named = "Cherry", Weight = 500 };
            //k.Print();
            // Kompot:
            // Ingradients:
            // - Apple, red, 10g
            // - .......
            // - Water, 1000g
            // - Sugar, 300g
            // TOTAL: 1500g






            // ++ -- + -

            // + - * / % 
            // !
            // > < >= <= != == && || (& |)

            //Point p1 = new Point { X = 5, Y = 10 };
            //Point p2 = -p1;
            //p2.Print();

            //p2++;
            //++p2;

            //p2.Print();

            //Point p3 = p1 + p2;
            //p3.Print();
            //p3 = p1 + 10;
            //p3 = 10 + p1;

            //p2 += p1;

            //if(p1 && p2)
            //{

            //}


            //float f = p1;

            //City c = (City)p1;


            //Matrix m = new Matrix(3, 4);
            //m.Input(1, 9);
            //m.Print();
            //int a = m[1, 2];
            //m["one", "two"] = 100;


            //City city1 = new City { Code = 44 };
            //City city2 = city1;
            //city2.Code = 512;
            //Console.WriteLine(city1.Code);

            //// 09.12.2026 ////


            //Console.WriteLine(DayOfWeek.Monday);
            //Console.WriteLine(FirstDayOfWeek.Monday);




            //checked
            //{
            //byte b = 100;
            //b += 200;
            //Console.WriteLine(b);
            //}

            //try
            //{
            //    F1();
            //}
            //catch (DivideByZeroException ex)
            //{
            //    Console.WriteLine(ex.Message);
            //    Console.WriteLine(ex.StackTrace);
            //    Console.WriteLine(ex.TargetSite);
            //    Console.WriteLine(ex.HResult);
            //    Console.WriteLine(ex.HelpLink);
            //    Console.WriteLine(ex.InnerException!.Message);
            //    Console.WriteLine(ex.InnerException!.Source);
            //    Console.WriteLine(ex.InnerException!.StackTrace);
            //    Console.WriteLine(ex.InnerException!.TargetSite);
            //}
            //catch (Exception ex) when (ex is FormatException || ex is OverflowException)
            //{
            //    Console.WriteLine(ex.Message);
            //}
            //finally
            //{
            //    Console.WriteLine("Finally");
            //}

            //string s = "2*2 ";
            //var result = s.Split("*", StringSplitOptions.RemoveEmptyEntries);
            //int a = 9;

            //(int Salary, string Message) s = (1000, "Hello");
            //s.Salary = 2000;



            //City city = new City("Kyiv", "Lviv", "Kharkiv", "Odessa");
            //city.MyProperty = 100;  
            //int a = city.MyProperty;

            //City city1 = new City { Code = 44, MyProperty = 1000 };
            //City city2 = city1;

            //// 07.12.2026 ////


            //int[] arr = { 1, 2, 3, 4, 5 };
            //int a = 10;
            //Console.WriteLine(arr[0]);
            //Console.WriteLine(a);
            //Console.WriteLine();

            //MyFunc(ref arr, ref a, out int b);
            //Console.WriteLine("After Func");
            //Console.WriteLine(arr[0]);
            //Console.WriteLine(a);
            //Console.WriteLine(b);

            //Console.WriteLine(GetSum(2,3,4));

            //Tuple<int, int> t = new Tuple<int, int>(100, 200);


            //City city = new City("Kyiv", "Lviv", "Kharkiv", "Odessa");
            //city.Print();


            //Student student = new Student("Vasya Pupkin", new DateOnly(2000, 12, 31), "P53");
            //Student student1 = new Student();
            ////student.group = "P53-1";
            //student.Print();



            //Student.university = "IT STEP 2";
            //Console.WriteLine(Student.country);

            //Point point = new Point(1,2);
            //point.Print();
            //Point point1 = new Point();
            //point1.Print();

            //// 02.12.2026 ////

            //int[] arr1 = new int[] { 1, 2, 3, 4, 5 };
            //int[] arr2 = { 1, 2, 3, 4, 5 };

            //Console.WriteLine(String.Join(", ", arr1));


            //arr1[2] = 99;
            //Console.WriteLine(arr1[2]);

            //object[] arr4 = { 12, 12.34, "mama", true };

            //for (int i = 0; i < arr1.Length; i++)
            //{
            //    arr1[i] *= 2;
            //    Console.Write(arr1[i] + " ");
            //}
            //Console.WriteLine();

            //foreach (int item in arr1)
            //{
            //    //item *= 2;
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine();


            //int[,] arr4 = new int[,] { { 1, 2, 3 }, { 4, 5, 6 } };
            //Console.WriteLine(arr4.Rank);
            //Console.WriteLine(arr4.GetLength(0));
            //Console.WriteLine(arr4.GetLength(1));

            //for (int i = 0; i < arr4.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr4.GetLength(1); j++)
            //    {
            //        Console.Write(arr4[i,j] + " ");
            //    }
            //    Console.WriteLine();
            //}



            //int[][] arr5 = new int[3][];
            //arr5[0] = new int[] { 1, 2, 3 };
            //arr5[1] = new int[] { 1, 2, 3, 4, 5, 6, 7 };
            //arr5[2] = new int[] { 1, 2 };

            //for (int i = 0; i < arr5.GetLength(0); i++)
            //{
            //    //foreach (var item in arr5[i])
            //    //{
            //    //    Console.Write(item + " ");
            //    //}

            //    for (int j = 0; j < arr5[i].GetLength(0); j++)
            //    {
            //        Console.Write(arr5[i][j] + " ");
            //    }


            //    Console.WriteLine();
            //}


            //Random rnd = new Random();
            //int[] arr = new int[10];
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    arr[i] = rnd.Next(10);
            //}
            //foreach (var item in arr)
            //{
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine();

            //var s = arr.Distinct().ToArray().Length;
            //Console.WriteLine(s);


            //Розробіть додаток, який знаходитиме мінімальне та максимальне значення у двовимірному масиві.
            //int[,] arr = new int[,] { { 1, 2, 3 }, { 4, -10, 6 }, { 7, 8, 9 } };
            //int m = Int32.MaxValue;
            //foreach (var item in arr)
            //{
            //    m = item < m ? item : m;
            //}

            //Console.WriteLine(m);
            //Console.WriteLine(arr.Length);


            //string s = "mama . . . . papa baba";
            //Console.WriteLine(s.PadLeft(10, '.'));
            //Console.WriteLine(s.PadRight(10, '.'));
            //Console.WriteLine($"{s:10}");
            //Console.WriteLine($"{s:-10}");
            //var t = s.Split("!?,. ", StringSplitOptions.RemoveEmptyEntries);
            //foreach (var item in t)
            //{
            //    Console.WriteLine(item);
            //}

            //s += " mama";
            //Console.WriteLine(s);

            //int a = 2;
            //Int32 b = 3;

            //Console.WriteLine(DateTime.IsLeapYear(2024));
            //DateTime t = DateTime.Now;
            //Console.WriteLine(t.ToLocalTime());
            //Console.WriteLine(t.ToLongDateString());
            //Console.WriteLine(t.ToLongTimeString());
            //Console.WriteLine(t.ToShortDateString());
            //Console.WriteLine(t.ToShortTimeString());
            //Console.WriteLine(t.ToUniversalTime());

            //Guid guid = Guid.NewGuid();
            //Console.WriteLine(guid);

            //var a = Convert.ToInt32(Console.ReadLine());
            //var b = Int32.Parse(Console.ReadLine());
            //Console.WriteLine(a + b);

            //int? c = null;
            //string? s = null;

            //int a = 10;
            //string s = "mama";
            //Console.WriteLine($"w eiwoei {a} lk;slfkds {s} opoi");

            //Console.WriteLine(@"lorem werqerwewer 
            //erg ewrg werg ewrg
            //werg ewrg ewrg ewrg
            //wer gewrg ewrg ewrg wer g
            //werg ewr gewrg ewrg
            //wer gwerg wer g
            //e gerg ewrgergge rgwrgerg");

            //float t = 1.25f;
            //double d = t;

            //int @int = 8;

            //float f = 1.34f;
            //f++;

            //int a = 5;
            //if(a == 5 && a == 3 || 4 == 9)
            //{
            //    Console.WriteLine(a);
            //}
            //else
            //{
            //    Console.WriteLine(0);
            //}

            //switch (f)
            //{
            //    case 2.34f:
            //        Console.WriteLine("1.34444");
            //        break;
            //    default:
            //        break;
            //}


            //string s = a switch
            //{
            //    1 => "lalala",
            //    2 => "blalbla",
            //    3 => "lolollo",
            //    _ => "default"
            //};


            //int b = a > 0 ? 22 : 55;


            //for (int i = 0; i < 5; i++)
            //{
            //    Console.WriteLine("mama");
            //}


            //int a = 9;
            //while(a == 0)
            //{

            //}

            //do
            //{

            //} while (a == 9);


            //int t = 5;
            //double[] nums = new double[t];
            //for (int i = 0; i < t; i++)
            //{
            //    nums[i] = double.Parse(Console.ReadLine());
            //}
            //double sum = nums[0], prod = nums[0], min = nums[0], max = nums[0];

            //var s = nums.Sum();
            //var mi = nums.Min();
            //var ma = nums.Max();



            //for (int i = 1; i < t; i++)
            //{
            //    sum += nums[i];
            //    prod *= nums[i];
            //    if (nums[i] > max)
            //    {
            //        max = nums[i];
            //    }
            //    else if (nums[i] < min)
            //    {
            //        min = nums[i];
            //    }
            //}
            //Console.WriteLine($"Sum: {sum}\nProd: {prod}\nMin: {min}\nMax: {max}");


            //int a = int.Parse(Console.ReadLine());
            //int b = int.Parse(Console.ReadLine());
            //for (int i = a; i <= b; i++)
            //{
            //    for (int j = 0; j < i; j++)
            //    {
            //        Console.Write($"{i} ");
            //    }
            //    Console.Write("\n");
            //}


            Console.Read();

        }
    }
}
