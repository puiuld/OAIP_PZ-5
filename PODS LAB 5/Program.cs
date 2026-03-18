using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PODS_LAB_5
{
    /*class Numbers                                                                                        //17.1
    {
        public int x;
        public int y;
        public Numbers(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public string Info()
        {
            return $"x = {x}, y = {y}";
        }
        public int Calculate()
        {
            int max = x > y ? x : y;
            return max * max * max;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите x = ");
            int x = int.Parse(Console.ReadLine());
            Console.Write("Введите y = ");
            int y = int.Parse(Console.ReadLine());
            Numbers obj = new Numbers(x, y);
            Console.WriteLine(obj.Info());
            Console.WriteLine($"Куб большего числа: {obj.Calculate()}");
            Console.ReadLine();
        }
    }*/


    








    /*class Program                                                                                //18.2
    {
        static void Main()
        {
            Console.WriteLine("Введите x1, y1, x2, y2:");

            double x1 = double.Parse(Console.ReadLine());
            double y1 = double.Parse(Console.ReadLine());
            double x2 = double.Parse(Console.ReadLine());
            double y2 = double.Parse(Console.ReadLine());
            Vector v = new Vector(x1, y1, x2, y2);
            Console.WriteLine(v.Info());
        }
    }
    class Vector
    {
        // Поля
        public double x1, y1, x2, y2;

        // Конструктор по умолчанию
        public Vector()
        {
            x1 = y1 = x2 = y2 = 0;
        }
        // Конструктор с параметрами
        public Vector(double x1, double y1, double x2, double y2)
        {
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
        }
        // Деструктор
        ~Vector()
        {
            Console.WriteLine("Объект Vector уничтожен");
        }

        // 🔹 Функция середина вектора
        public (double, double) MidPoint()
        {
            double mx = (x1 + x2) / 2;
            double my = (y1 + y2) / 2;
            return (mx, my);
        }

        // Функция угол 45°?
        public bool IsAngle45()
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            if (dx == 0) return false;
            return Math.Abs(dy / dx) == 1;
        } 
        public string Info()
        {
            var mid = MidPoint();
            return $"Вектор: ({x1},{y1}) -> ({x2},{y2})\n" +
                   $"Середина: ({mid.Item1:F2}, {mid.Item2:F2})\n" +
                   $"Угол 45°? {(IsAngle45() ? "Да" : "Нет")}";
        }
    }*/
}
