namespace EcoCodeLab.Core
{
    public static class AlgoritmoBenchmark
    {
        public static (int[] sorted, long ops) BubbleSort(int[] data)
        {
            var arr = (int[])data.Clone();
            long ops = 0;
            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
            {
                bool intercambio = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    ops++;
                    if (arr[j] > arr[j + 1])
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                        intercambio = true;
                    }
                }
                if (!intercambio) break;
            }
            return (arr, ops);
        }
        public static (int[] sorted, long ops) QuickSort(int[] data)
        {
            var arr = (int[])data.Clone();
            long ops = 0;
            QuickSortRec(arr, 0, arr.Length - 1, ref ops);
            return (arr, ops);
        }

        private static void QuickSortRec(int[] arr, int low, int high, ref long ops)
        {
            if (low < high)
            {
                ops++;
                int pi = Partition(arr, low, high, ref ops);
                QuickSortRec(arr, low, pi - 1, ref ops);
                QuickSortRec(arr, pi + 1, high, ref ops);
            }
        }

        private static int Partition(int[] arr, int low, int high, ref long ops)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                ops++;
                if (arr[j] < pivot)
                {
                    i++;
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                }
            }
            (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
            return i + 1;
        }
        public static (int index, long ops) BusquedaLineal(int[] data, int target)
        {
            long ops = 0;
            for (int i = 0; i < data.Length; i++)
            {
                ops++;
                if (data[i] == target) return (i, ops);
            }
            return (-1, ops);
        }
        public static (int index, long ops) BusquedaBinaria(int[] data, int target)
        {
            long ops = 0;
            int left = 0, right = data.Length - 1;

            while (left <= right)
            {
                ops++;
                int mid = left + (right - left) / 2;

                if (data[mid] == target) return (mid, ops);
                if (data[mid] < target) left = mid + 1;
                else right = mid - 1;
            }
            return (-1, ops);
        }
        public static (double[,] result, long ops) MultiplicarMatrices(double[,] a, double[,] b)
        {
            int rowsA = a.GetLength(0), colsA = a.GetLength(1);
            int colsB = b.GetLength(1);
            double[,] res = new double[rowsA, colsB];
            long ops = 0;

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    for (int k = 0; k < colsA; k++)
                    {
                        ops++;
                        res[i, j] += a[i, k] * b[k, j];
                    }
                }
            }
            return (res, ops);
        }
    }
}
