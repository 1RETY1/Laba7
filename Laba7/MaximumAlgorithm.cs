namespace Laba7
{
    // Алгоритм нахождения максимального значения
    internal class MaximumAlgorithm
    {
        public int FindMaximum(int[] array)
        {
            int maximum = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > maximum)
                {
                    maximum = array[i];
                }
            }
            return maximum;
        }
    }
}