using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickSortApp
{

  public class Order
  {

    public static long SwapCount = 0;
    public static long ComparisonCount = 0;
    
    public static void QuickSort(int[] array, int leftIndex, int rightIndex)
    {
      var i = leftIndex;
      var j = rightIndex;

      // Select pivot (middle element)
      var pivot = array[leftIndex + (rightIndex - leftIndex) / 2];

      while (i <= j)
      {
        // Increment comparison count for the while checks below
        ComparisonCount++;
        while (array[i] < pivot)
        {
          i++;
          ComparisonCount++;
        }

        ComparisonCount++;
        while (array[j] > pivot)
        {
          j--;
          ComparisonCount++;
        }

        if (i <= j)
        {
          // Swap elements
          Exchange(array, i, j);
          i++;
          j--;
        }
      }

      // Recursive calls
      if (leftIndex < j)
        QuickSort(array, leftIndex, j);

      if (i < rightIndex)
        QuickSort(array, i, rightIndex);
    }

    /// <summary>
    /// Helper method to swap two elements in an array.
    /// </summary>
    private static void Exchange(int[] array, int index1, int index2)
    {
      if (index1 == index2) return;

      int temp = array[index1];
      array[index1] = array[index2];
      array[index2] = temp;

      // Increment global swap counter
      SwapCount++;
    }



  }

}
