using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Программа вычисляет работу электрического тока и площадь круга");

        // Ввод данных
        Console.Write("Введите сопротивление R (Ом): ");
        double R = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите напряжение U (В): ");
        double U = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите время t (сек): ");
        double t = Convert.ToDouble(Console.ReadLine());

        // Формула A = (U^2 / R) * t
        double A;
        A = (U * U / R) * t;

        Console.WriteLine("Работа электрического тока A = " + A + " Дж");

        // Вычисляем площадь круга
        Console.Write("Введите радиус круга r: ");
        double r = Convert.ToDouble(Console.ReadLine());

        double S;
        S = Math.PI * r * r;

        Console.WriteLine("Площадь круга S = " + S);

        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
