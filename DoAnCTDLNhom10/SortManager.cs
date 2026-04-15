using System;

namespace DoAnCTDLNhom10
{
    public class SortManager
    {
        private static int Compare(ClipboardItem a, ClipboardItem b, string sortBy)
        {
            switch (sortBy)
            {
                case "length":
                    return a.Length.CompareTo(b.Length);
                case "alpha":
                    return string.Compare(a.Content, b.Content, StringComparison.OrdinalIgnoreCase);
                case "time":
                    return a.CopiedTime.CompareTo(b.CopiedTime);
                default:
                    return a.Length.CompareTo(b.Length);
            }
        }

        private static void Swap(ClipboardItem[] arr, int i, int j)
        {
            ClipboardItem temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        // 1. BUBBLE SORT
        public static void BubbleSort(ClipboardItem[] arr, string sortBy)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (Compare(arr[j], arr[j + 1], sortBy) > 0)
                    {
                        Swap(arr, j, j + 1);
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }

        // 2. SELECTION SORT
        public static void SelectionSort(ClipboardItem[] arr, string sortBy)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (Compare(arr[j], arr[minIdx], sortBy) < 0)
                        minIdx = j;
                }
                if (minIdx != i)
                    Swap(arr, i, minIdx);
            }
        }

        // 3. INSERTION SORT
        public static void InsertionSort(ClipboardItem[] arr, string sortBy)
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                ClipboardItem key = arr[i];
                int j = i - 1;
                while (j >= 0 && Compare(arr[j], key, sortBy) > 0)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        // 4. QUICK SORT
        public static void QuickSort(ClipboardItem[] arr, int low, int high, string sortBy)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high, sortBy);
                QuickSort(arr, low, pi - 1, sortBy);
                QuickSort(arr, pi + 1, high, sortBy);
            }
        }

        private static int Partition(ClipboardItem[] arr, int low, int high, string sortBy)
        {
            ClipboardItem pivot = arr[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (Compare(arr[j], pivot, sortBy) < 0)
                {
                    i++;
                    Swap(arr, i, j);
                }
            }
            Swap(arr, i + 1, high);
            return i + 1;
        }

        // 5. MERGE SORT
        public static void MergeSort(ClipboardItem[] arr, int left, int right, string sortBy)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;
                MergeSort(arr, left, mid, sortBy);
                MergeSort(arr, mid + 1, right, sortBy);
                Merge(arr, left, mid, right, sortBy);
            }
        }

        private static void Merge(ClipboardItem[] arr, int left, int mid, int right, string sortBy)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;
            ClipboardItem[] L = new ClipboardItem[n1];
            ClipboardItem[] R = new ClipboardItem[n2];
            for (int i = 0; i < n1; i++) L[i] = arr[left + i];
            for (int j = 0; j < n2; j++) R[j] = arr[mid + 1 + j];

            int iIdx = 0, jIdx = 0, k = left;
            while (iIdx < n1 && jIdx < n2)
            {
                if (Compare(L[iIdx], R[jIdx], sortBy) <= 0)
                { arr[k] = L[iIdx]; iIdx++; }
                else
                { arr[k] = R[jIdx]; jIdx++; }
                k++;
            }
            while (iIdx < n1) { arr[k] = L[iIdx]; iIdx++; k++; }
            while (jIdx < n2) { arr[k] = R[jIdx]; jIdx++; k++; }
        }

        // 6. HEAP SORT
        public static void HeapSort(ClipboardItem[] arr, string sortBy)
        {
            int n = arr.Length;
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(arr, n, i, sortBy);
            for (int i = n - 1; i > 0; i--)
            {
                Swap(arr, 0, i);
                Heapify(arr, i, 0, sortBy);
            }
        }

        private static void Heapify(ClipboardItem[] arr, int n, int i, string sortBy)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            if (left < n && Compare(arr[left], arr[largest], sortBy) > 0) largest = left;
            if (right < n && Compare(arr[right], arr[largest], sortBy) > 0) largest = right;
            if (largest != i)
            {
                Swap(arr, i, largest);
                Heapify(arr, n, largest, sortBy);
            }
        }
    }
}