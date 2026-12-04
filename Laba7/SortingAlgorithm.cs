namespace Laba7
{
    // Алгоритмы сортировки: пузырьком, вставками, выбором
    // Каждый публичный метод возвращает отсортированную копию массива
    internal class SortingAlgorithm
    {
        private readonly ArrayHelper _arrayHelper = new ArrayHelper();

        public int[] SortBubbleDescending(int[] array)
        {
            return SortBubble(array, false);
        }

        public int[] SortBubbleAscending(int[] array)
        {
            return SortBubble(array, true);
        }

        public int[] SortInsertionDescending(int[] array)
        {
            return SortInsertion(array, false);
        }

        public int[] SortInsertionAscending(int[] array)
        {
            return SortInsertion(array, true);
        }

        public int[] SortSelectionDescending(int[] array)
        {
            return SortSelection(array, false);
        }

        public int[] SortSelectionAscending(int[] array)
        {
            return SortSelection(array, true);
        }

        // Сортировка пузырьком
        private int[] SortBubble(int[] array, bool isAscending)
        {
            int[] result = _arrayHelper.CopyArray(array);
            for (int pass = 0; pass < result.Length - 1; pass++)
            {
                for (int i = 0; i < result.Length - 1 - pass; i++)
                {
                    if (IsOutOfOrder(result[i], result[i + 1], isAscending))
                    {
                        Swap(result, i, i + 1);
                    }
                }
            }
            return result;
        }

        // Сортировка вставками
        private int[] SortInsertion(int[] array, bool isAscending)
        {
            int[] result = _arrayHelper.CopyArray(array);
            for (int i = 1; i < result.Length; i++)
            {
                int currentValue = result[i];
                int position = i - 1;
                while (position >= 0 && IsOutOfOrder(result[position], currentValue, isAscending))
                {
                    result[position + 1] = result[position];
                    position--;
                }
                result[position + 1] = currentValue;
            }
            return result;
        }

        // Сортировка выбором
        private int[] SortSelection(int[] array, bool isAscending)
        {
            int[] result = _arrayHelper.CopyArray(array);
            for (int i = 0; i < result.Length - 1; i++)
            {
                int extremeIndex = i;
                for (int j = i + 1; j < result.Length; j++)
                {
                    if (IsOutOfOrder(result[extremeIndex], result[j], isAscending))
                    {
                        extremeIndex = j;
                    }
                }
                Swap(result, i, extremeIndex);
            }
            return result;
        }

        // Нужно ли поменять местами два элемента, чтобы получить нужный порядок
        private bool IsOutOfOrder(int first, int second, bool isAscending)
        {
            return isAscending ? first > second : first < second;
        }

        private void Swap(int[] array, int firstIndex, int secondIndex)
        {
            int temp = array[firstIndex];
            array[firstIndex] = array[secondIndex];
            array[secondIndex] = temp;
        }
    }
}