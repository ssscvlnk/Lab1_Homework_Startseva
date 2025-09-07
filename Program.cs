using System;

namespace Lab1_Homework_Startseva
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //задание 1
            Console.WriteLine("Введите 2 целых числа:");
            int number1 = int.Parse(Console.ReadLine());
            int number2 = int.Parse(Console.ReadLine());
            Console.WriteLine(number1 + number2);
            Console.WriteLine(number1 - number2);
            Console.WriteLine(number1 * number2);
            double div = (double)number1 / number2;
            Console.WriteLine(div);
            Console.WriteLine();
            //задание 2
            Console.Write("Введите имя: ");
            string name = Console.ReadLine();
            Console.Write("Введите возраст: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Введите любимый язык программировния: ");
            string language = Console.ReadLine();
            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Тебе {age} лет.");
            Console.WriteLine($"Твой любимый язык программирования — {language}.");
            Console.WriteLine();
            //Задание 3
            Console.WriteLine("Введите коэффициенты выражения:");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            int x = 5;
            var f = a * Math.Pow(x, 2) + b * x + c;
            Console.WriteLine(f);
            Console.WriteLine();
            //задание 4
            Console.Write("Введите ваше имя: ");
            string name1 = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int age1 = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш город: ");
            string city = Console.ReadLine();
            Console.Write("Введите ваше любимое число: ");
            int number3 = int.Parse(Console.ReadLine());
            Console.Write("Введите температуру в °С: ");
            int temp_celsii = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine("=== ПЕРСООНАЛЬНЫЙ ПРОФИЛЬ ===");
            Console.WriteLine();
            Console.WriteLine($"Привет, {name1}!");
            Console.WriteLine($"Тебе {age1} лет.");
            Console.WriteLine($"В следующем году тебе будет {age1+1}.");
            Console.WriteLine();
            Console.WriteLine($"Ты живешь в городе {city}.");
            Console.WriteLine($"Твое любимое число: {number3} (в квадрате: {Math.Pow(number3,2)})");
            Console.WriteLine();
            Console.WriteLine("Температура за окном: ");
            Console.WriteLine($"В Цельсиях: {temp_celsii}°С");
            Console.WriteLine($"В Цельсиях: {temp_celsii*1.8 + 32}°F");
            Console.WriteLine();
            Console.WriteLine("=== КОНЕЦ ПРОФИЛЯ ===");
        }
    }
}
