namespace dsa.Core;

public class Sorting
{
    public static int[] BubbleSort(int[] arr)
    {
        for (int partIndex = arr.Length - 1; partIndex > 0; partIndex--)
        {
            for (int i = 0; i < partIndex; i++)
            {
                if (arr[i] < arr[i + 1])
                {
                    Swap(arr, i, i + 1);
                }
            }
        }

        return arr;

    }

    public static int[] SelectionSort(int[] arr)
    {
        for (int partIndex = arr.Length - 1; partIndex > 0; partIndex--)
        {
            int largestAt = 0;
            for (int i = 1; i <= partIndex; i++)
            {
                if (arr[i] > arr[largestAt])
                {
                    largestAt = i;
                }
            }
            Swap(arr, largestAt, partIndex);
            Console.WriteLine($"Swapped {arr[largestAt]} with {arr[partIndex]}");
        }
        return arr;
    }


    public static int[] InsertionSort(int[] arr)
    {
        for (int partIndex = 1; partIndex < arr.Length; partIndex++)
        {
            var currentUnsorted = arr[partIndex];
            Console.WriteLine($"{currentUnsorted} selected for insert.");
            int i = 0;
            for (i = partIndex; i > 0 && arr[i - 1] > currentUnsorted; i--)
            {
                arr[i] = arr[i - 1];
            }
            Console.WriteLine($"Swapped {currentUnsorted} with {arr[partIndex]}");
            arr[i] = currentUnsorted;
        }
        return arr;
    }


    private static void Swap(int[] arr, int i, int j)
    {
        int temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
    }

}
