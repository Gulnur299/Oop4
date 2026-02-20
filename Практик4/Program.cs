using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практик4
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            try
            {
                Console.Write("Введите длину первого основания (a): ");
                double a = Convert.ToDouble(Console.ReadLine());

                Console.Write("Введите длину второго основания (b): ");
                double b = Convert.ToDouble(Console.ReadLine());

                Console.Write("Введите высоту трапеции (h): ");
                double h = Convert.ToDouble(Console.ReadLine());

                if (a <= 0 || b <= 0 || h <= 0)
                {
                    Console.WriteLine("Ошибка: все значения должны быть положительными числами!");
                    Console.ReadKey();
                    return;
                }

               
                double diff = Math.Abs(a - b) / 2;

                double side = Math.Sqrt(Math.Pow(h, 2) + Math.Pow(diff, 2));

                double perimeter = a + b + 2 * side;

                Console.WriteLine("\nРезультаты вычисления:");
                Console.WriteLine($"Первое основание (a): {a:F2}");
                Console.WriteLine($"Второе основание (b): {b:F2}");
                Console.WriteLine($"Высота (h): {h:F2}");
                Console.WriteLine($"Боковая сторона: {side:F2}");
                Console.WriteLine($"Периметр трапеции: {perimeter:F2}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введено некорректное число!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
        }
    }
    
}
