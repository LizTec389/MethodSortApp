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


