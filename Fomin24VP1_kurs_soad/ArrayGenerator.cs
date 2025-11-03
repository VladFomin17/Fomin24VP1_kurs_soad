using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fomin24VP1_kurs_soad
{
    internal class ArrayGenerator
    {
        private static Random rnd = new Random();

        public static int[] generateRandom(int n)
        {
            int[] array = new int[n];
            for (int i = 0; i < n; i++)
                array[i] = rnd.Next(0, n);
            return array;
        }

        public static int[] generateOrdered(int n)
        {
            int[] array = new int[n];
            int minElement = 0;

            for (int i = 0; i < n; i++)
            {
                array[i] = rnd.Next(minElement + 1, minElement + 6);
                minElement = array[i];
            }

            return array;
        }

        public static int[] generateReverseOrdered(int n)
        {
            int[] array = new int[n];
            int maxElement = n * 5;

            for (int i = 0; i < n; i++)
            {
                array[i] = rnd.Next(maxElement - 5, maxElement);
                maxElement = array[i];
            }

            return array;
        }

        public static int[] generatePartiallyOrdered(int n, int percent)
        {
            int[] array = new int[n];
            int sortedCount = n * percent / 100;

            int minElement = 0;

            for (int i = 0; i < sortedCount; i++)
            {
                array[i] = rnd.Next(minElement + 1, minElement + 6);
                minElement = array[i];
            }

            for (int i = sortedCount; i < n; i++)
            {
                array[i] = rnd.Next(0, minElement + n);
            }

            return array;
        }
    }
}
