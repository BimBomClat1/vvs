using System;
using System.Diagnostics;
using System.Net;

class Program
{
    static void Main()
    {
        bool IsChoosing = false;
        while (!IsChoosing)
        {
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массивов");
            Console.WriteLine("4. Выход");
            Console.Write("\nВыберите пункт: ");
            double Choose = Check(1, 4, 999);
            switch (Choose)
            {
                case 1:
                    {
                        Game();
                        break;
                    }
                case 2:
                    {
                        Author();
                        break;
                    }
                case 3:
                    {
                        Sort();
                        break;
                    }
                case 4:
                    {
                        IsChoosing = End(IsChoosing);
                        break;
                    }

                default: { Console.Write("Неверно введён пункт. \nВведите заново: "); ; break; }
            }
        }
        
    }
    static double Check(double min, double max, double notExist)
    {
        double num = 0;
        bool IsValid = false;
        while (!IsValid)
        {
            if (!double.TryParse(Console.ReadLine(), out num))
            {
                Console.Write("Некорректный ввод\nВведите заново: ");
            }
            else if (!(min == 0 && max == 0) && (num < min || num > max))
            {
                Console.Write("Неверное значение\nВведите заново: ");
            }
            else if (notExist != 999 && num == notExist)
            {
                Console.Write("Функция при этом значении не существует\nВведите заново: ");
            }
            else
            {
                IsValid = true;
            }
        }
        return num;
    }
    static double Result(double a, double b)
    {
        double res = Math.Round(Math.Log((Math.Sqrt(b + Math.Sin(a)) / Math.Pow(Math.Cos(a), 3)), b), 2);
        return res;
    }
    static void Game()
    {
        double a = 0;
        double b = 0;
        Console.WriteLine("Угадайте ответ формулы: logb ((b + sin(a))**0.5/cos**3(a)). \nИспользуя свои значения для a и b");
        bool IsValid = false;
        while (!IsValid)
        {
            while (!IsValid)
            {

                Console.Write("\nВведите a: ");
                a = Check(0, 0, 999);
                if (Math.Round(Math.Cos(a * Math.PI / 180.0), 2) == 0)
                {
                    Console.WriteLine("cos(a) = 0.");
                }
                else
                {
                    IsValid = true;
                }
            }
            a = a * Math.PI / 180.0;
            IsValid = false;
            while (!IsValid)
            {
                Console.Write("\nВведите b от 0 и не равный 1: ");
                b = Check(0, 9 * 20, 1);
                if (b + Math.Sin(a) < 0)
                {
                    Console.WriteLine("Корень меньше 0");
                }
                else
                {
                    IsValid = true;
                }
            }
            if ((Math.Sqrt(b + Math.Sin(a)) / Math.Pow(Math.Cos(a), 3)) <= 0)
            {
                Console.WriteLine("Аргумент логарифма меньше или равен нулю");
                IsValid = false;
            }
        }
        IsValid = Guess(Result(a,b));
    }
    static bool Guess(double res)
    {
        Console.Write("\nВведите ответ: ");
        int Attempts = 3;
        bool Correct = false;
        while (!Correct)
        {
            double Answer = Check(0, 0, 999);
            if (Math.Round(Answer, 2) == res)
            {
                Console.WriteLine("Вы отгадали! Поздравляем!!!");
                Correct = true;
            }
            else if (Attempts > 1)
            {
                Attempts--;
                Console.WriteLine("Вы не отгадали.");
                Console.WriteLine("У вас осталось попыток: {0}", Attempts);
                Console.Write("Попробуйте заново: ");
            }
            else
            {
                Console.WriteLine("Вы не отгадали.");
                Console.WriteLine("Правильный ответ: {0}", res);
                Correct = true;
            }
        }
        return true;
    }
    static void Author()
    {
        Console.WriteLine("\nОб авторе");
        Console.WriteLine("ФИО: Козлов Всеволод Владимирович");
        Console.WriteLine("Группа: 6106-090301D");
    }
    static int Length()
    {
        Console.Write("Введите длину массива: ");
        bool IsValid = false;
        int num=1;
        while (!IsValid)
        {
            if (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.Write("Некорректный ввод\nВведите заново: ");
            }
            else if (num < 1)
            {
                Console.Write("Неверное значение\nВведите заново: ");
            }
            else 
            {
                IsValid = true;
                return num;
            }
        }
        return num;
    }
    static int[] Create(int length)
    {
        int[] arr = new int[length];
        RandomArray(arr, length);
        return arr;
    }
    static int[] RandomArray(int[] a, int n)
    {
        Random rnd = new Random();
        for (int i = 0; i < n; i++)
            a[i] = rnd.Next(-10, 11);
        return a;
    }
    static void OutputArray(int[] a)
    {
        if (a.Length < 10)
        {
            foreach (int i in a)
                Console.Write("{0} ", i);
        }
        else
        {
            Console.WriteLine("Массивы не могут быть выведены на экран,\n так как длина массива больше 10");
        }
        Console.WriteLine();
    }
    static int[] ArrayCopy(int[] a)
    {
        int n = a.Length;
        int[] b = new int[n];
        for (int i = 0; i < n; i++)
        {
            b[i] = a[i];
        }
        return b;
    }
    static int[] ShellSort(int[] a)
    {
        int n = a.Length;
        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < n; i++)
            {
                int temp = a[i];
                int j = i;

                while (j >= gap && a[j - gap] > temp)
                {
                    a[j] = a[j - gap];
                    j -= gap;
                }
                a[j] = temp;
            }
        }
        return a;
    }
    static int[] SelectionSort(int[] a)
    {
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (a[j] < a[minIndex])
                {
                    minIndex = j;
                }
            }
            if (minIndex != i)
            {
                int temp = a[i];
                a[i] = a[minIndex];
                a[minIndex] = temp;
            }
        }
        return a;
    }
    static void Sort()
    {
        int[] array1 = Create(Length());
        Console.Write("Изначальный массив: ");
        OutputArray(array1);
        int[] array2 = ArrayCopy(array1);
        Stopwatch sw1 = Stopwatch.StartNew();
        array1 = ShellSort(array1);
        sw1.Stop();
        TimeSpan time1 = sw1.Elapsed;
        Stopwatch sw2 = Stopwatch.StartNew();
        array2 = SelectionSort(array2);
        sw2.Stop();
        TimeSpan time2 = sw2.Elapsed;
        Console.WriteLine($"Сортировка Шелла: {time1.TotalMilliseconds} мс");
        Console.WriteLine($"Сортировка выбором: {time2.TotalMilliseconds} мс");
        Console.Write("Массив после сортировки Шелла: ");
        OutputArray(array1);
        Console.Write("Массив после сортировки выбором: ");
        OutputArray(array2);
    }
    static bool End(bool IsChoosing)
    {
        bool Exit = false;
        while (!Exit)
        {
            Console.Write("Вы уверены, что хотите выйти?(д/н): ");
            string Confirmation = Console.ReadLine();
            if (Confirmation == "д")
            {
                return IsChoosing = true;
            }
            else if (Confirmation == "н")
            {
                Exit = true;
            }
            else
            {
                Console.WriteLine("Неверный ввод.");
            }
        }
        return IsChoosing;
    }
}