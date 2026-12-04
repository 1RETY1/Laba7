namespace Laba7
{
    // Алгоритм нахождения минимального значения
    internal class MinimumAlgorithm
    {
        public int FindMinimum(int[] array)
        {
            int minimum = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < minimum)
                {
                    minimum = array[i];
                }
            }
            return minimum;
        }
    }
}