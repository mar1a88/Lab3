using System;
using System.Diagnostics;

namespace Lab3
{
    class Program
    {
        static void Main()
        {
            bool exitProgram = false;

            while (!exitProgram)
            {
                Console.WriteLine("\n--- МЕНЮ ---");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите пункт: ");

                string choice = ""; 
                bool validChoice = false;

                while (!validChoice)
                {
                    choice = Console.ReadLine();
                    
                    if (int.TryParse(choice, out int tempNumber))
                    {
                        if (tempNumber >= 1 && tempNumber <= 4)
                        {
                            validChoice = true;
                        }
                        else
                        {
                            Console.Write("Ошибка! Введите число от 1 до 4: ");
                        }
                    }
                    else
                    {
                        Console.Write("Ошибка! Вы ввели буквы. Введите число: ");
                    }
                }

                switch (choice)
                {
                    case "1":
                        Game();
                        break; 
                    case "2":
                        ShowAuthor();
                        break;
                    case "3":
                        SortArrayMenu();
                        break;
                    case "4":
                        exitProgram = ExitProgram();
                        break;
                }
            }
        }

        static void ShowAuthor()
        {
            Console.WriteLine("\nСтудент: Плаксина Мария Олеговна");
            Console.WriteLine("Группа: 6102-090301D");
        }

        static bool ExitProgram()
        {
            bool validExit = false;
            bool exitProgram = false;
                        
            while (!validExit)
            {
                Console.Write("Вы уверены, что хотите выйти? (д/н): ");
                string answer = Console.ReadLine().ToLower();

                if (answer == "д")
                {
                    exitProgram = true; 
                    validExit = true;  
                }
                else if (answer == "н")
                {
                    exitProgram = false;
                    validExit = true;  
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите 'д' или 'н'.");
                }
            }
            return exitProgram;
        }
        static void Game()
        {
            Console.WriteLine("\n--- ИГРА: ОТГАДАЙ ОТВЕТ ---");
            double a = 0;
            double b = 0;
            double correctAnswer = 0;
            bool isValidFormula = false;

            while (!isValidFormula)
            {
                bool inputA = false;
                while (!inputA)
                {
                    Console.Write("Введите число a (альфа): ");
                    if (double.TryParse(Console.ReadLine(), out a)) inputA = true;
                    else Console.WriteLine("Ошибка: введите число!");
                }

                bool inputB = false;
                while (!inputB)
                {
                    Console.Write("Введите число b (бета): ");
                    if (double.TryParse(Console.ReadLine(), out b)) inputB = true;
                    else Console.WriteLine("Ошибка: введите число!");
                }

                double sinA = Math.Sin(a);
                double cosB = Math.Cos(b);
                
                double numerator = Math.Pow(sinA, 2) + Math.Pow(cosB, 3);
                double denominator = Math.Pow(sinA, 3) - Math.Pow(cosB, 2);

                if (denominator == 0)
                {
                    Console.WriteLine("Ошибка: знаменатель равен нулю (деление на ноль).\nПопробуйте ввести другие значения a и b.\n");
                }
                else
                {
                    double underRoot = numerator / denominator;
                    if (underRoot < 0)
                    {
                        Console.WriteLine("Ошибка: подкоренное выражение отрицательное.\nПопробуйте ввести другие значения a и b.\n");
                    }
                    else
                    {
                        correctAnswer = Math.Round(CalculateFunction(a, b), 2);
                        isValidFormula = true;
                    }
                }
            }

            PlayGuessingGame(correctAnswer);
        }

        static double CalculateFunction(double a, double b)
        {
            double sinA = Math.Sin(a);
            double cosB = Math.Cos(b);
            double numerator = Math.Pow(sinA, 2) + Math.Pow(cosB, 3);
            double denominator = Math.Pow(sinA, 3) - Math.Pow(cosB, 2);
            return Math.Sqrt(numerator / denominator);
        }

        static void PlayGuessingGame(double correctAnswer)
        {
            Console.WriteLine("Попробуйте угадать результат вычисления (округлено до 2 знаков).");
            
            int attempts = 3;
            bool guessed = false;

            while (attempts > 0 && !guessed)
            {
                Console.Write($"У вас {attempts} попыток. Введите ваш ответ: ");
                double guestAnswer;

                if (double.TryParse(Console.ReadLine(), out guestAnswer))
                {
                    if (Math.Round(guestAnswer, 2) == correctAnswer)
                    {
                        Console.WriteLine("Поздравляем! Вы угадали!");
                        guessed = true;
                    }
                    else
                    {
                        attempts--;
                        if (attempts > 0) Console.WriteLine($"Неверно. Осталось попыток: {attempts}");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите число.");
                }
            }

            if (!guessed) Console.WriteLine($"Вы проиграли. Правильный ответ был: {correctAnswer}");
        }

        static void SortArrayMenu()
        {
            Console.WriteLine("\n--- СОРТИРОВКА МАССИВА (Сортировка Вставками и сортировка Шелла) ---");
            int n = GetValidArrayLength();
            int[] originalArray = CreateArray(n);
            PrintArray(originalArray, "Исходный массив");

            int[] arrayForShell = CloneArray(originalArray);
            int[] arrayForInsertion = CloneArray(originalArray);

            Stopwatch swShell = new Stopwatch();
            swShell.Start();
            ShellSort(arrayForShell);
            swShell.Stop();

            Stopwatch swInsertion = new Stopwatch();
            swInsertion.Start();
            InsertionSort(arrayForInsertion);
            swInsertion.Stop();

            Console.WriteLine();
            PrintArray(arrayForShell, "Массив после сортировки Шелла");
            PrintArray(arrayForInsertion, "Массив после сортировки Вставками");
            Console.WriteLine($"\nВремя сортировки Шелла: {swShell.ElapsedTicks} тиков");
            Console.WriteLine($"Время сортировки Вставками: {swInsertion.ElapsedTicks} тиков");
        }

        static int GetValidArrayLength()
        {
            bool validN = false;
            int n = 0;
            while (!validN)
            {
                Console.WriteLine("Введите размер массива (n > 0): ");
                if (int.TryParse(Console.ReadLine(), out n))
                {
                    if (n > 0) validN = true;
                    else Console.WriteLine("Ошибка: размер массива должен быть больше 0.");
                }
                else
                {
                    Console.WriteLine("Ошибка: введите целое число.");
                }
            }
            return n;
        }

        static int[] CreateArray(int n)
        {
            Random rnd = new Random();
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                arr[i] = rnd.Next(1, 1000);
            }
            return arr;
        }

        static int[] CloneArray(int[] arr)
        {
            int[] clone = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                clone[i] = arr[i];
            }
            return clone;
        }

        static void PrintArray(int[] arr, string title)
        {
            Console.Write($"{title}: ");
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write(arr[i] + " ");
                }
                Console.WriteLine();
            }
        }

        static void ShellSort(int[] arr)
        {
            int step = arr.Length / 2;
            while (step > 0)
            {
                for (int i = step; i < arr.Length; i++)
                {
                    int j = i;
                    while (j >= step && arr[j - step] > arr[j])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j - step];
                        arr[j - step] = temp;
                        j -= step;
                    }
                }
                step /= 2;
            }
        }

        static void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j = j - 1;
                }
                arr[j + 1] = key;
            }
        }
    }
}
