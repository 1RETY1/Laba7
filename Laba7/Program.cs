using System;
namespace Laba7
{
    internal class Program
    {
        private const int ArrayLength = 10;
        private static readonly ArrayHelper _arrayHelper = new ArrayHelper();
        private static readonly MinimumAlgorithm _minimumAlgorithm = new MinimumAlgorithm();
        private static readonly MaximumAlgorithm _maximumAlgorithm = new MaximumAlgorithm();
        private static readonly SortingAlgorithm _sortingAlgorithm = new SortingAlgorithm();
        private static readonly NearestNeighborAlgorithm _nearestNeighborAlgorithm = new NearestNeighborAlgorithm();
        private static readonly EuclideanAlgorithm _euclideanAlgorithm = new EuclideanAlgorithm();
        static void Main(string[] args)
        {
            while (true)
            {
                ShowMenu();
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Ошибка: введите целое число.");
                    continue;
                }
                if (choice == 0)
                {
                    break;
                }
                Console.WriteLine();
                RunTask(choice);
                Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №7");
            Console.WriteLine("ВЫБЕРИТЕ НОМЕР ЗАДАЧИ (0 - 5)");
            Console.WriteLine(" 0. Выход из программы");
            Console.WriteLine(" 1. Нахождение минимального значения");
            Console.WriteLine(" 2. Нахождение максимального значения");
            Console.WriteLine(" 3. Сортировка по убыванию/возрастанию");
            Console.WriteLine(" 4. Определение ближнего соседа");
            Console.WriteLine(" 5. Алгоритм Евклида (НОД)");
            Console.Write("\nВаш выбор: ");
        }
        private static void RunTask(int choice)
        {
            switch (choice)
            {
                case 1:
                    RunMinimumTask();
                    break;
                case 2:
                    RunMaximumTask();
                    break;
                case 3:
                    RunSortingTask();
                    break;
                case 4:
                    RunNearestNeighborTask();
                    break;
                case 5:
                    RunEuclideanTask();
                    break;
                default:
                    Console.WriteLine("Такой задачи нет в списке (от 1 до 5).");
                    break;
            }
        }
        // ЗАДАЧА 1: Нахождение минимального значения
        private static void RunMinimumTask()
        {
            Console.WriteLine("Задача 1: Нахождение минимального значения");
            int[] numbers = _arrayHelper.CreateIntArray(ArrayLength);
            _arrayHelper.PrintArray("Массив", numbers);
            Console.WriteLine($"Минимальное значение: {_minimumAlgorithm.FindMinimum(numbers)}");
        }
        // ЗАДАЧА 2: Нахождение максимального значения
        private static void RunMaximumTask()
        {
            Console.WriteLine("Задача 2: Нахождение максимального значения");
            int[] numbers = _arrayHelper.CreateIntArray(ArrayLength);
            _arrayHelper.PrintArray("Массив", numbers);
            Console.WriteLine($"Максимальное значение: {_maximumAlgorithm.FindMaximum(numbers)}");
        }
        // ЗАДАЧА 3: Сортировка по убыванию/возрастанию
        private static void RunSortingTask()
        {
            Console.WriteLine("Задача 3: Сортировка по убыванию/возрастанию");
            int[] numbers = _arrayHelper.CreateIntArray(ArrayLength);
            _arrayHelper.PrintArray("Исходный массив", numbers);

            Console.WriteLine("\nПо убыванию:");
            _arrayHelper.PrintArray("  Пузырьком", _sortingAlgorithm.SortBubbleDescending(numbers));
            _arrayHelper.PrintArray("  Вставками", _sortingAlgorithm.SortInsertionDescending(numbers));
            _arrayHelper.PrintArray("  Выбором  ", _sortingAlgorithm.SortSelectionDescending(numbers));

            Console.WriteLine("\nПо возрастанию:");
            _arrayHelper.PrintArray("  Пузырьком", _sortingAlgorithm.SortBubbleAscending(numbers));
            _arrayHelper.PrintArray("  Вставками", _sortingAlgorithm.SortInsertionAscending(numbers));
            _arrayHelper.PrintArray("  Выбором  ", _sortingAlgorithm.SortSelectionAscending(numbers));
        }
        // ЗАДАЧА 4: Определение ближнего соседа
        private static void RunNearestNeighborTask()
        {
            Console.WriteLine("Задача 4: Определение ближнего соседа");
            float[] numbers = _arrayHelper.CreateFloatArray(ArrayLength);
            float sourceNumber = _arrayHelper.CreateFloat();
            _arrayHelper.PrintArray("Массив", numbers);
            Console.WriteLine($"Исходное число: {sourceNumber}");

            float nearest = _nearestNeighborAlgorithm.FindNearestNeighbor(numbers, sourceNumber);
            Console.WriteLine($"Исходное число ближе всего к {nearest}.");
        }
        // ЗАДАЧА 5: Алгоритм Евклида
        private static void RunEuclideanTask()
        {
            Console.WriteLine("Задача 5: Алгоритм Евклида (НОД)");
            if (!TryReadPositiveNumber("Введите первое целое положительное число: ", out int firstNumber))
            {
                return;
            }
            if (!TryReadPositiveNumber("Введите второе целое положительное число: ", out int secondNumber))
            {
                return;
            }
            int divisor = _euclideanAlgorithm.FindGreatestCommonDivisor(firstNumber, secondNumber);
            Console.WriteLine($"НОД({firstNumber}, {secondNumber}) = {divisor}");
        }
        private static bool TryReadPositiveNumber(string message, out int number)
        {
            Console.Write(message);
            if (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
            {
                Console.WriteLine("Ошибка: нужно ввести целое положительное число.");
                return false;
            }
            return true;
        }
    }
}