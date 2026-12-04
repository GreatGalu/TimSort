using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using TimSort.Models;
using TimSortAlgorithm = TimSort.Algorithms.TimSort;

namespace TimSort.Benchmark
{
    internal enum DataScenario
    {
        Aleatorios,
        Ordenados,
        Invertidos,
        CasiOrdenados
    }

    internal sealed class BenchmarkRow
    {
        public int Size { get; init; }
        public string Scenario { get; init; } = string.Empty;
        public double TimSortMedianMs { get; init; }
        public double MergeSortMedianMs { get; init; }
        public double ArraySortMedianMs { get; init; }
        public long TimSortComparisons { get; init; }
        public long TimSortMovements { get; init; }
        public bool AllVerified { get; init; }
    }

    internal static class Program
    {
        private const int Seed = 42;
        private const int IterationsPerCase = 5;
        private static readonly int[] Sizes = [100, 1_000, 10_000, 50_000, 100_000];
        private static readonly DataScenario[] Scenarios =
        [
            DataScenario.Aleatorios,
            DataScenario.Ordenados,
            DataScenario.Invertidos,
            DataScenario.CasiOrdenados
        ];

        private static void Main()
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.WriteLine("==============================================================================================================");
            Console.WriteLine("  BENCHMARK COMPARATIVO DE ALGORITMOS DE ORDENAMIENTO (.NET 10 / C#)");
            Console.WriteLine("  TimSort (Implementacion Propia) vs MergeSort (Referencia) vs Array.Sort (.NET)");
            Console.WriteLine($"  Semilla: Random({Seed}) | Iteraciones por caso: {IterationsPerCase} (Mediana) | Modo: Release recomendado");
            Console.WriteLine("==============================================================================================================");
            Console.WriteLine();

            Console.Write("Ejecutando calentamiento JIT (warm-up)... ");
            RunWarmUp();
            Console.WriteLine("Completado.");
            Console.WriteLine();

            var results = new List<BenchmarkRow>();

            foreach (int size in Sizes)
            {
                foreach (var scenario in Scenarios)
                {
                    int[] baseData = GenerateDataset(size, scenario, Seed);
                    var row = MeasureScenario(size, scenario, baseData);
                    results.Add(row);
                }
            }

            PrintResultsTable(results);
            PrintScenarioSummary(results);
            ExportResultsToCsv(results);
        }

        /// <summary>
        /// Ejecuta una corrida previa para calentar el compilador JIT y estabilizar las mediciones.
        /// </summary>
        private static void RunWarmUp()
        {
            int[] warmData = GenerateDataset(1_000, DataScenario.Aleatorios, Seed);

            var list = new List<int>(warmData);
            TimSortAlgorithm.Sort(list, ascending: true, recordSteps: false);

            var mergeArr = (int[])warmData.Clone();
            MergeSortReference(mergeArr);

            var netArr = (int[])warmData.Clone();
            Array.Sort(netArr);
        }

        private static BenchmarkRow MeasureScenario(int size, DataScenario scenario, int[] baseData)
        {
            var timTimes = new double[IterationsPerCase];
            var mergeTimes = new double[IterationsPerCase];
            var arraySortTimes = new double[IterationsPerCase];

            long lastComparisons = 0;
            long lastMovements = 0;
            bool allVerified = true;

            for (int iter = 0; iter < IterationsPerCase; iter++)
            {
                // 1. TimSort (Implementacion propia)
                var timList = new List<int>(baseData);
                var sw = Stopwatch.StartNew();
                SortMetrics metrics = TimSortAlgorithm.Sort(timList, ascending: true, recordSteps: false);
                sw.Stop();

                timTimes[iter] = sw.Elapsed.TotalMilliseconds;
                lastComparisons = metrics.ComparisonCount;
                lastMovements = metrics.MovementCount;
                if (!metrics.IsSortedSuccessfully || !IsSortedAscending(timList))
                {
                    allVerified = false;
                }

                // 2. MergeSort (Referencia)
                var mergeArr = (int[])baseData.Clone();
                sw.Restart();
                MergeSortReference(mergeArr);
                sw.Stop();

                mergeTimes[iter] = sw.Elapsed.TotalMilliseconds;
                if (!IsSortedAscending(mergeArr))
                {
                    allVerified = false;
                }

                // 3. Array.Sort (.NET)
                var netArr = (int[])baseData.Clone();
                sw.Restart();
                Array.Sort(netArr);
                sw.Stop();

                arraySortTimes[iter] = sw.Elapsed.TotalMilliseconds;
                if (!IsSortedAscending(netArr))
                {
                    allVerified = false;
                }
            }

            return new BenchmarkRow
            {
                Size = size,
                Scenario = FormatScenarioName(scenario),
                TimSortMedianMs = GetMedian(timTimes),
                MergeSortMedianMs = GetMedian(mergeTimes),
                ArraySortMedianMs = GetMedian(arraySortTimes),
                TimSortComparisons = lastComparisons,
                TimSortMovements = lastMovements,
                AllVerified = allVerified
            };
        }

        private static int[] GenerateDataset(int size, DataScenario scenario, int seed)
        {
            var rand = new Random(seed);
            var data = new int[size];

            switch (scenario)
            {
                case DataScenario.Aleatorios:
                    for (int i = 0; i < size; i++)
                    {
                        data[i] = rand.Next(0, size * 10);
                    }
                    break;

                case DataScenario.Ordenados:
                    for (int i = 0; i < size; i++)
                    {
                        data[i] = i;
                    }
                    break;

                case DataScenario.Invertidos:
                    for (int i = 0; i < size; i++)
                    {
                        data[i] = size - 1 - i;
                    }
                    break;

                case DataScenario.CasiOrdenados:
                    for (int i = 0; i < size; i++)
                    {
                        data[i] = i;
                    }
                    // Aproximadamente 2% de intercambios aleatorios (minimo 1 si size >= 2)
                    int swaps = Math.Max(1, (int)(size * 0.02));
                    for (int s = 0; s < swaps; s++)
                    {
                        int idxA = rand.Next(0, size);
                        int idxB = rand.Next(0, size);
                        (data[idxA], data[idxB]) = (data[idxB], data[idxA]);
                    }
                    break;
            }

            return data;
        }

        #region MergeSort de Referencia

        private static void MergeSortReference(int[] array)
        {
            if (array.Length <= 1) return;
            var buffer = new int[array.Length];
            MergeSortRecursive(array, buffer, 0, array.Length - 1);
        }

        private static void MergeSortRecursive(int[] array, int[] buffer, int left, int right)
        {
            if (left >= right) return;

            int mid = left + (right - left) / 2;
            MergeSortRecursive(array, buffer, left, mid);
            MergeSortRecursive(array, buffer, mid + 1, right);
            MergeArrays(array, buffer, left, mid, right);
        }

        private static void MergeArrays(int[] array, int[] buffer, int left, int mid, int right)
        {
            int i = left;
            int j = mid + 1;
            int k = left;

            while (i <= mid && j <= right)
            {
                if (array[i] <= array[j])
                {
                    buffer[k++] = array[i++];
                }
                else
                {
                    buffer[k++] = array[j++];
                }
            }

            while (i <= mid) buffer[k++] = array[i++];
            while (j <= right) buffer[k++] = array[j++];

            Array.Copy(buffer, left, array, left, right - left + 1);
        }

        #endregion

        private static bool IsSortedAscending(IReadOnlyList<int> data)
        {
            for (int i = 0; i < data.Count - 1; i++)
            {
                if (data[i] > data[i + 1]) return false;
            }
            return true;
        }

        private static double GetMedian(double[] values)
        {
            Array.Sort(values);
            int mid = values.Length / 2;
            return values.Length % 2 == 0
                ? (values[mid - 1] + values[mid]) / 2.0
                : values[mid];
        }

        private static string FormatScenarioName(DataScenario scenario) => scenario switch
        {
            DataScenario.Aleatorios => "Aleatorios",
            DataScenario.Ordenados => "Ordenados",
            DataScenario.Invertidos => "Invertidos",
            DataScenario.CasiOrdenados => "Casi ordenados",
            _ => scenario.ToString()
        };

        private static void PrintResultsTable(List<BenchmarkRow> rows)
        {
            const string headerFormat = "| {0,8} | {1,-15} | {2,12} | {3,14} | {4,15} | {5,15} | {6,15} | {7,-6} |";
            string separator = new string('-', 121);

            Console.WriteLine("RESULTADOS GENERALES (Mediana en milisegundos):");
            Console.WriteLine(separator);
            Console.WriteLine(string.Format(
                headerFormat,
                "N",
                "Escenario",
                "TimSort (ms)",
                "MergeSort (ms)",
                "Array.Sort (ms)",
                "Comparaciones",
                "Movimientos",
                "Estado"));
            Console.WriteLine(separator);

            foreach (var r in rows)
            {
                Console.WriteLine(string.Format(
                    headerFormat,
                    r.Size.ToString("N0"),
                    r.Scenario,
                    r.TimSortMedianMs.ToString("F4"),
                    r.MergeSortMedianMs.ToString("F4"),
                    r.ArraySortMedianMs.ToString("F4"),
                    r.TimSortComparisons.ToString("N0"),
                    r.TimSortMovements.ToString("N0"),
                    r.AllVerified ? "OK" : "ERROR"));
            }

            Console.WriteLine(separator);
            Console.WriteLine();
        }

        private static void PrintScenarioSummary(List<BenchmarkRow> rows)
        {
            Console.WriteLine("RESUMEN POR ESCENARIO (N = 100,000):");
            Console.WriteLine(new string('-', 86));
            Console.WriteLine($"| {"Escenario",-15} | {"TimSort (ms)",12} | {"MergeSort (ms)",14} | {"Array.Sort (ms)",15} | {"Ratio vs Array.Sort",19} |");
            Console.WriteLine(new string('-', 86));

            foreach (var r in rows.Where(x => x.Size == 100_000))
            {
                double ratio = r.ArraySortMedianMs > 0 ? r.TimSortMedianMs / r.ArraySortMedianMs : 0;
                Console.WriteLine($"| {r.Scenario,-15} | {r.TimSortMedianMs,12:F4} | {r.MergeSortMedianMs,14:F4} | {r.ArraySortMedianMs,15:F4} | {ratio,18:F2}x |");
            }

            Console.WriteLine(new string('-', 86));
            Console.WriteLine();
            Console.WriteLine($"Verificacion global: {(rows.All(r => r.AllVerified) ? "100% de las corridas ordenadas correctamente." : "Se detectaron errores de ordenamiento.")}");
        }

        private static void ExportResultsToCsv(List<BenchmarkRow> rows)
        {
            string csvPath = Path.GetFullPath("benchmark_results.csv");
            var sb = new StringBuilder();
            sb.AppendLine("N,Escenario,TimSort_ms,MergeSort_ms,ArraySort_ms,Comparaciones,Movimientos,Estado");

            foreach (var r in rows)
            {
                string estado = r.AllVerified ? "OK" : "ERROR";
                sb.AppendLine(string.Create(
                    CultureInfo.InvariantCulture,
                    $"{r.Size},{r.Scenario},{r.TimSortMedianMs:F4},{r.MergeSortMedianMs:F4},{r.ArraySortMedianMs:F4},{r.TimSortComparisons},{r.TimSortMovements},{estado}"));
            }

            File.WriteAllText(csvPath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"Resultados exportados a CSV: {csvPath}");
        }
    }
}
