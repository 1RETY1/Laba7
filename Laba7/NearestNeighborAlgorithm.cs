using System;

namespace Laba7
{
    // Алгоритм определения ближнего соседа
    internal class NearestNeighborAlgorithm
    {
        public float FindNearestNeighbor(float[] array, float sourceNumber)
        {
            float nearest = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (GetDistance(array[i], sourceNumber) < GetDistance(nearest, sourceNumber))
                {
                    nearest = array[i];
                }
            }
            return nearest;
        }
        private float GetDistance(float first, float second)
        {
            return Math.Abs(first - second);
        }
    }
}