using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fomin24VP1_kurs_soad
{
    internal class Sorter
    {
        private static int[] Clone(int[] array)
        {
            int n = array.Length;
            int[] newArray = new int[n];
            for (int i = 0; i < n; i++)
            {
                newArray[i] = array[i];
            }
            return newArray;
        }

        private static void Heapify(int[] array, int n, int i)
        {
            int largest = i;       // Индекс корня поддерева
            int left = 2 * i + 1;  // Левый потомок
            int right = 2 * i + 2; // Правый потомок

            // Если левый потомок больше корня
            if (left < n && array[left] > array[largest])
                largest = left;

            // Если правый потомок больше текущего наибольшего
            if (right < n && array[right] > array[largest])
                largest = right;

            // Если наибольший элемент не корень
            if (largest != i)
            {
                // Обмен элементов
                int temp = array[i];
                array[i] = array[largest];
                array[largest] = temp;

                // Рекурсивное восстановление пирамидальности
                Heapify(array, n, largest);
            }
        }

        public static int[] sortHeap(int[] original)
        {
            int[] array = Clone(original);
            int n = array.Length;

            // Построение пирамиды 
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Heapify(array, n, i);
            }

            // Извлечение элементов из кучи по одному
            for (int i = n - 1; i > 0; i--)
            {
                // Перемещаем текущий корень (максимум) в конец
                int temp = array[0];
                array[0] = array[i];
                array[i] = temp;

                // Восстанавливаем пирамиду для оставшейся части массива
                Heapify(array, i, 0);
            }

            return array;
        }

        public static int[] sortShell(int[] original)
        {
            int[] array = Clone(original);
            int n = array.Length;

            // Вычисляем начальный шаг по формуле Кнута
            int h = 1;
            while (h < n / 3)
                h = 3 * h + 1;

            // Последовательное уменьшение шага до 1
            while (h >= 1)
            {
                // Сортировка вставками с шагом h
                for (int i = h; i < n; i++)
                {
                    int temp = array[i];
                    int j = i;

                    while (j >= h && array[j - h] > temp)
                    {
                        array[j] = array[j - h];
                        j -= h;
                    }

                    array[j] = temp;
                }

                // Уменьшаем шаг
                h /= 3;
            }

            return array;
        }

        public static int[] sortQuick(int[] original)
        {
            int[] array = (int[])original.Clone();
            sortQuickRecursive(array, 0, array.Length - 1);
            return array;
        }

        // Рекурсивный in-place quicksort (на копии)
        private static void sortQuickRecursive(int[] a, int low, int high)
        {
            if (low >= high) return;

            int p = splitArray(a, low, high);
            // p — индекс разделения (возвращаем j)
            sortQuickRecursive(a, low, p);
            sortQuickRecursive(a, p + 1, high);
        }

        // Ввозвращает индекс j такой, что
        // все элементы на [low..j] <= все элементы на [j+1..high]
        private static int splitArray(int[] a, int low, int high)
        {
            int pivot = a[(low + high) / 2];
            int i = low - 1;
            int j = high + 1;

            while (true)
            {
                do { i++; } while (a[i] < pivot);
                do { j--; } while (a[j] > pivot);

                if (i >= j) return j;

                int tmp = a[i];
                a[i] = a[j];
                a[j] = tmp;
            }
        }
    }
}
