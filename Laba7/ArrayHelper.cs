using System;

namespace Laba7
{
    // Вспомогательный класс: создание, копирование и вывод массивов
    internal class ArrayHelper
    {
        private const int MaxIntValue = 100;
        private const int MaxFloatValue = 10;
        private const int FloatPrecision = 2;

        private readonly Random _random = new Random();
        public int[] CreateIntArray(int length)
        {
            int[] array = new int[length];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = _random.Next(-MaxIntValue, MaxIntValue + 1);
            }
            return array;
        }
        public float[] CreateFloatArray(int length)
        {
            float[] array = new float[length];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = CreateFloat();
            }
            return array;
        }
        public float CreateFloat()
        {
            double value = _random.NextDouble() * MaxFloatValue;
            return (float)Math.Round(value, FloatPrecision);
        }
        public int[] CopyArray(int[] array)
        {
            int[] copy = new int[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                copy[i] = array[i];
            }
            return copy;
        }
        public void PrintArray(string title, int[] array)
        {
            Console.WriteLine($"{title}: {string.Join("  ", array)}");
        }
        public void PrintArray(string title, float[] array)
        {
            Console.WriteLine($"{title}: {string.Join("  ", array)}");
        }
    }
}