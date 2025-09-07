using System;
using System.Diagnostics;
using System.Text;

public class KaratsubaMultiplier
{
    // Вспомогательный метод для сложения двух больших чисел (строк)
    public static string Add(string a, string b)
    {
        // Убедимся, что a длиннее или равна b
        if (a.Length < b.Length)
        {
            (a, b) = (b, a); // Меняем местами
        }

        StringBuilder result = new StringBuilder();
        int carry = 0;
        int n = a.Length;
        int m = b.Length;

        // Складываем поразрядно с конца строки
        for (int i = 0; i < n; i++)
        {
            int digitA = a[n - 1 - i] - '0';
            int digitB = (i < m) ? b[m - 1 - i] - '0' : 0;

            int sum = digitA + digitB + carry;
            carry = sum / 10;
            result.Insert(0, (sum % 10).ToString());
        }

        if (carry > 0)
        {
            result.Insert(0, carry.ToString());
        }

        return result.ToString();
    }

    // Вспомогательный метод для вычитания двух больших чисел (a >= b)
    public static string Subtract(string a, string b)
    {
        // Предполагаем, что a >= b
        StringBuilder result = new StringBuilder();
        int borrow = 0;
        int n = a.Length;
        int m = b.Length;

        for (int i = 0; i < n; i++)
        {
            int digitA = a[n - 1 - i] - '0' - borrow;
            int digitB = (i < m) ? b[m - 1 - i] - '0' : 0;

            if (digitA < digitB)
            {
                digitA += 10;
                borrow = 1;
            }
            else
            {
                borrow = 0;
            }

            int diff = digitA - digitB;
            result.Insert(0, diff.ToString());
        }

        // Удаляем ведущие нули
        string trimmedResult = result.ToString().TrimStart('0');
        return string.IsNullOrEmpty(trimmedResult) ? "0" : trimmedResult;
    }

    // Вспомогательный метод для добавления нулей в конец (умножение на 10^n)
    public static string ShiftLeft(string num, int positions)
    {
        if (num == "0") return "0";
        return num + new string('0', positions);
    }

    // Основной рекурсивный метод умножения Карацубы
    public static string Multiply(string x, string y)
    {
        // Базовый случай: если числа достаточно маленькие, умножаем напрямую
        // (Порог можно настроить для оптимальной производительности)
        int maxLength = Math.Max(x.Length, y.Length);
        if (maxLength <= 4) 
        {
            return (long.Parse(x) * long.Parse(y)).ToString();
        }

        // Выравниваем длины чисел, добавляя ведущие нули
        while (x.Length < maxLength) x = "0" + x;
        while (y.Length < maxLength) y = "0" + y;

        int n = maxLength;
        int halfN = n / 2;
        int halfNCeiling = (n + 1) / 2; // Для нечётных n

        // Разбиваем числа на части: x = a * 10^halfN + b, y = c * 10^halfN + d
        string a = x.Substring(0, halfNCeiling);
        string b = x.Substring(halfNCeiling);
        string c = y.Substring(0, halfNCeiling);
        string d = y.Substring(halfNCeiling);

        // Рекурсивно вычисляем три произведения:
        string ac = Multiply(a, c);         // 1. a * c
        string bd = Multiply(b, d);         // 2. b * d

        // 3. (a+b) * (c+d) = ac + ad + bc + bd
        string a_plus_b = Add(a, b);
        string c_plus_d = Add(c, d);
        string productSum = Multiply(a_plus_b, c_plus_d);

        // Вычисляем (ad + bc) = (a+b)(c+d) - ac - bd
        string ad_plus_bc = Subtract(Subtract(productSum, ac), bd);

        // Собираем результат: ac * 10^(2*halfN) + (ad+bc) * 10^(halfN) + bd
        string term1 = ShiftLeft(ac, 2 * halfN);
        string term2 = ShiftLeft(ad_plus_bc, halfN);
        string term3 = bd;

        string result = Add(Add(term1, term2), term3);

        // Удаляем возможные ведущие нули, добавленные при выравнивании
        return result.TrimStart('0');
    }
}

public class Program
{
    public static void Main(string[] args)
        {
            // Режим тестирования: если переданы аргументы, используем их
            if (args.Length == 2)
            {
                string num1 = args[0];
                string num2 = args[1];
            
                string result = KaratsubaMultiplier.Multiply(num1, num2);
                Console.WriteLine(result);
                return;
            }

            // Интерактивный режим для ручного тестирования
            Console.WriteLine("Введите первое число:");
            string a = Console.ReadLine();
        
            Console.WriteLine("Введите второе число:");
            string b = Console.ReadLine();

            try
            {
                string result = KaratsubaMultiplier.Multiply(a, b);
                Console.WriteLine($"Результат: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
}