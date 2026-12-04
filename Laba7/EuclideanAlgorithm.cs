namespace Laba7
{
    // Алгоритм Евклида
    internal class EuclideanAlgorithm
    {
        public int FindGreatestCommonDivisor(int firstNumber, int secondNumber)
        {
            int bigger = firstNumber > secondNumber ? firstNumber : secondNumber;
            int smaller = firstNumber > secondNumber ? secondNumber : firstNumber;
            while (bigger % smaller != 0)
            {
                int remainder = bigger % smaller;
                bigger = smaller;
                smaller = remainder;
            }
            return smaller;
        }
    }
}