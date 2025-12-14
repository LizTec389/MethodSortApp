using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickSortApp
{

    using System;

    public class Order
    {
        // Contadores públicos (puedes consultarlos después de ordenar)
        public static long SwapCount = 0;
        public static long ComparisonCount = 0;
        // Contadores específicos de Merge Natural
        public static long Mezclas = 0;
        public static long Divisiones = 0;

        // Random estático para evitar que se regenere con la misma semilla si se llama rápido varias veces
        private static readonly Random rnd = new Random();

        /// <summary>
        /// Implementación de Gnome Sort que usa los contadores SwapCount y ComparisonCount.
        /// </summary>
        public static void GnomeSort(int[] array)
        {
            int index = 0;

            // Recorremos el array hasta ordenar
            while (index < array.Length)
            {
                // (opcional) contar la comprobación del while si quieres medirla:
                ComparisonCount++; // cuenta la comprobación index < array.Length

                // Si estamos en la primera posición, avanzamos
                if (index == 0)
                {
                    index++;
                    continue;
                }

                // Comparamos el elemento actual con el anterior
                ComparisonCount++; // cuenta la comparación array[index] >= array[index - 1]
                if (array[index] >= array[index - 1])
                {
                    // si está en orden, avanzamos
                    index++;
                }
                else
                {
                    // si no, intercambiamos y retrocedemos
                    Exchange(array, index, index - 1);
                    index--;
                }
            }
        }
        /// <summary>
        /// Implementación de Insertion Sort
        /// </summary>
        public static void InsertSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int actual = array[i];
                int j = i - 1;

                while (j >= 0)
                {
                    ComparisonCount++; // comparación array[j] > actual

                    if (array[j] > actual)
                    {
                        array[j + 1] = array[j];
                        SwapCount++; // movimiento contado como swap
                        j--;
                    }
                    else
                    {
                        break;
                    }
                }

                array[j + 1] = actual;
            }
        }
        // ================= NATURAL MERGE SORT =================

        public static void Merge(List<int> myList, List<int> left, List<int> right)
        {
            Mezclas++;

            int i = 0; // izquierda
            int j = 0; // derecha
            int k = 0; // destino

            while (i < left.Count && j < right.Count)
            {
                ComparisonCount++;

                if (left[i] < right[j])
                {
                    myList[k++] = left[i++];
                }
                else
                {
                    myList[k++] = right[j++];
                }
            }

            while (i < left.Count)
            {
                myList[k++] = left[i++];
            }

            while (j < right.Count)
            {
                myList[k++] = right[j++];
            }
        }

        public static void SortNatural(List<int> myList)
        {
            bool ordenado = false;
            bool primeraVez = true;

            while (!ordenado)
            {
                var runs = GetNaturalRuns(myList);

                if (primeraVez)
                {
                    Divisiones = runs.Count;
                    primeraVez = false;
                }

                if (runs.Count <= 1)
                {
                    ordenado = true;
                    return;
                }

                List<List<int>> nuevasSecuencias = new List<List<int>>();

                while (runs.Count > 1)
                {
                    var seq1 = runs[0];
                    runs.RemoveAt(0);

                    var seq2 = runs[0];
                    runs.RemoveAt(0);

                    List<int> mezclada = new List<int>(new int[seq1.Count + seq2.Count]);
                    Merge(mezclada, seq1, seq2);

                    nuevasSecuencias.Add(mezclada);
                }

                if (runs.Count == 1)
                    nuevasSecuencias.Add(runs[0]);

                myList.Clear();
                foreach (var seq in nuevasSecuencias)
                    myList.AddRange(seq);
            }
        }

        // ================= MÉTODO AUXILIAR =================
        private static List<List<int>> GetNaturalRuns(List<int> list)
        {
            List<List<int>> runs = new List<List<int>>();
            if (list.Count == 0) return runs;

            List<int> actual = new List<int> { list[0] };

            for (int i = 1; i < list.Count; i++)
            {
                ComparisonCount++;

                if (list[i] >= list[i - 1])
                {
                    actual.Add(list[i]);
                }
                else
                {
                    runs.Add(actual);
                    actual = new List<int> { list[i] };
                }
            }

            runs.Add(actual);
            return runs;
        }



        // ================= BUBBLE SORT =================
        public static void BubbleSort(int[] array)
        {
            int n = array.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++) // controla las pasadas
            {
                swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    ComparisonCount++;
                    if (array[j] > array[j + 1])
                    {
                        Exchange(array, j, j + 1);
                        swapped = true;
                    }
                }

                // Si no hubo intercambios, ya está ordenado
                if (!swapped)
                    break;
            }
        }

        // ================= COCKTAIL SORT =================
        public static void CocktailSort(int[] array)
        {
            bool swapped = true;
            int start = 0;
            int end = array.Length;

            while (swapped)
            {
                swapped = false;

                // ----- Ida (izquierda → derecha) -----
                for (int i = start; i < end - 1; i++)
                {
                    ComparisonCount++;
                    if (array[i] > array[i + 1])
                    {
                        Exchange(array, i, i + 1);
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;

                swapped = false;
                end--; // protegemos el final

                // ----- Vuelta (derecha → izquierda) -----
                for (int i = end - 2; i >= start; i--)
                {
                    ComparisonCount++;
                    if (array[i] > array[i + 1])
                    {
                        Exchange(array, i, i + 1);
                        swapped = true;
                    }
                }

                start++; // protegemos el inicio
            }
        }
        // ================= COUNTING / BUCKET SORT =================
        public static void CountingSort(int[] array)
        {
            if (array == null || array.Length == 0) return;

            int max = array[0];
            foreach (var num in array)
            {
                ComparisonCount++;
                if (num > max) max = num;
            }

            List<int>[] buckets = new List<int>[max + 1];
            for (int i = 0; i <= max; i++)
                buckets[i] = new List<int>();

            foreach (int num in array)
            {
                buckets[num].Add(num);
                SwapCount++;
            }

            int idx = 0;
            foreach (var bucket in buckets)
                foreach (int num in bucket)
                {
                    array[idx++] = num;
                    SwapCount++;
                }
        }

        // ================= RADIX SORT =================
        public static void RadixSort(int[] arr)
        {
            int max = arr.Max();

            for (int exp = 1; max / exp > 0; exp *= 10)
                CountingSortByDigit(arr, exp);
        }

        private static void CountingSortByDigit(int[] arr, int exp)
        {
            int[] output = new int[arr.Length];
            int[] count = new int[10];

            foreach (int num in arr)
            {
                count[(num / exp) % 10]++;
                ComparisonCount++;
            }

            for (int i = 1; i < 10; i++)
                count[i] += count[i - 1];

            for (int i = arr.Length - 1; i >= 0; i--)
            {
                int digit = (arr[i] / exp) % 10;
                output[count[digit] - 1] = arr[i];
                count[digit]--;
                SwapCount++;
            }

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = output[i];
                SwapCount++;
            }
        }


        // ================= HEAP SORT =================
        public static void HeapSort(int[] arr)
        {
            int n = arr.Length;

            // Construir Max-Heap
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(arr, n, i);

            // Extraer elementos uno por uno
            for (int i = n - 1; i > 0; i--)
            {
                Exchange(arr, 0, i); // mover raíz al final
                Heapify(arr, i, 0);  // reparar heap reducido
            }
        }

        private static void Heapify(int[] arr, int heapSize, int root)
        {
            int largest = root;
            int left = 2 * root + 1;
            int right = 2 * root + 2;

            // Comparar hijo izquierdo
            if (left < heapSize)
            {
                ComparisonCount++;
                if (arr[left] > arr[largest])
                    largest = left;
            }

            // Comparar hijo derecho
            if (right < heapSize)
            {
                ComparisonCount++;
                if (arr[right] > arr[largest])
                    largest = right;
            }

            // Si el mayor no es la raíz
            if (largest != root)
            {
                Exchange(arr, root, largest);
                Heapify(arr, heapSize, largest);
            }
        }
        // ================= SHELL SORT =================
        public static void ShellSort(int[] arr)
        {
            int n = arr.Length;

            // Comenzar con un gap grande y reducirlo
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                // Inserción con gap
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j = i;

                    while (j >= gap)
                    {
                        ComparisonCount++;
                        if (arr[j - gap] > temp)
                        {
                            arr[j] = arr[j - gap];
                            SwapCount++; // movimiento
                            j -= gap;
                        }
                        else
                        {
                            break;
                        }
                    }

                    arr[j] = temp;
                }
            }
        }



        /// <summary>
        /// Intercambia dos elementos en el array y actualiza el contador de swaps.
        /// </summary>
        private static void Exchange(int[] array, int index1, int index2)
        {
            if (index1 == index2) return;

            int temp = array[index1];
            array[index1] = array[index2];
            array[index2] = temp;

            // Incrementar contador global de swaps
            SwapCount++;
        }

     
     
    }

}


