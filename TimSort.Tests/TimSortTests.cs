using System;
using System.Collections.Generic;
using System.Linq;
using TimSort.Models;
using TimSort.Services;
using TimSortAlgorithm = TimSort.Algorithms.TimSort;

namespace TimSort.Tests
{
    public class TimSortTests
    {
        private sealed record IndexedPair(int Value, int OriginalIndex) : IComparable<IndexedPair>
        {
            public int CompareTo(IndexedPair? other)
            {
                if (other is null) return 1;
                return Value.CompareTo(other.Value);
            }
        }

        #region 1. Tipos de datos requeridos (int, double, char, string) - Ascendente y Descendente

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Sort_IntList_SortsCorrectly(bool ascending)
        {
            var rand = new Random(42);
            var data = Enumerable.Range(0, 120).Select(_ => rand.Next(-500, 500)).ToList();
            var expected = ascending
                ? data.OrderBy(x => x).ToList()
                : data.OrderByDescending(x => x).ToList();

            SortMetrics metrics = TimSortAlgorithm.Sort(data, ascending: ascending);

            Assert.True(metrics.IsSortedSuccessfully);
            Assert.Equal(expected, data);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Sort_DoubleList_SortsCorrectly(bool ascending)
        {
            var rand = new Random(42);
            var data = Enumerable.Range(0, 100)
                .Select(_ => Math.Round((rand.NextDouble() - 0.5) * 1000.0, 3))
                .ToList();
            var expected = ascending
                ? data.OrderBy(x => x).ToList()
                : data.OrderByDescending(x => x).ToList();

            SortMetrics metrics = TimSortAlgorithm.Sort(data, ascending: ascending);

            Assert.True(metrics.IsSortedSuccessfully);
            Assert.Equal(expected, data);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Sort_CharList_WithDefaultAndNormalizedComparer_SortsCorrectly(bool ascending)
        {
            var data = new List<char> { 'z', 'A', 'm', 'á', 'B', 'ñ', 'u', 'Ü', 'ú', 'a', 'N', 'o' };
            var comparer = NormalizedCharComparer.Instance;
            var expected = ascending
                ? data.OrderBy(x => x, comparer).ToList()
                : data.OrderByDescending(x => x, comparer).ToList();

            SortMetrics metrics = TimSortAlgorithm.Sort(data, ascending: ascending, comparer: comparer);

            Assert.True(metrics.IsSortedSuccessfully);
            Assert.Equal(expected, data);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Sort_StringList_WithNormalizedComparer_SortsCorrectly(bool ascending)
        {
            var data = new List<string>
            {
                "Úrsula", "último", "pingüino", "árbol", "Ángel",
                "alga", "niño", "Ñandú", "Éxito", "elefante", "Óscar", "ozono"
            };
            var comparer = NormalizedStringComparer.Instance;
            var expected = ascending
                ? data.OrderBy(x => x, comparer).ToList()
                : data.OrderByDescending(x => x, comparer).ToList();

            SortMetrics metrics = TimSortAlgorithm.Sort(data, ascending: ascending, comparer: comparer);

            Assert.True(metrics.IsSortedSuccessfully);
            Assert.Equal(expected, data);
        }

        #endregion

        #region 2. Casos borde (0 elementos, 1 elemento, todos iguales)

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Sort_EmptyList_DoesNotThrowAndRemainsEmpty(bool ascending)
        {
            var data = new List<int>();

            SortMetrics metrics = TimSortAlgorithm.Sort(data, ascending: ascending);

            Assert.True(metrics.IsSortedSuccessfully);
            Assert.Empty(data);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Sort_SingleElementList_RemainsUnchanged(bool ascending)
        {
            var data = new List<string> { "TimSort" };

            SortMetrics metrics = TimSortAlgorithm.Sort(data, ascending: ascending);

            Assert.True(metrics.IsSortedSuccessfully);
            Assert.Single(data);
            Assert.Equal("TimSort", data[0]);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Sort_AllEqualElements_RemainsValidAndPreservesCount(bool ascending)
        {
            var data = Enumerable.Repeat(77, 64).ToList();

            SortMetrics metrics = TimSortAlgorithm.Sort(data, ascending: ascending);

            Assert.True(metrics.IsSortedSuccessfully);
            Assert.Equal(64, data.Count);
            Assert.All(data, item => Assert.Equal(77, item));
        }

        #endregion

        #region 3. Prueba de estabilidad

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Sort_WithDuplicateValues_PreservesOriginalRelativeOrder(bool ascending)
        {
            // Se usan 90 elementos (> MIN_MERGE = 32) con valores repetidos para ejercitar tanto InsertionSort como Merge
            var rand = new Random(42);
            var data = Enumerable.Range(0, 90)
                .Select(idx => new IndexedPair(rand.Next(1, 10), idx))
                .ToList();

            SortMetrics metrics = TimSortAlgorithm.Sort(data, ascending: ascending);

            Assert.True(metrics.IsSortedSuccessfully);
            Assert.Equal(90, data.Count);

            for (int i = 0; i < data.Count - 1; i++)
            {
                if (ascending)
                {
                    Assert.True(data[i].Value <= data[i + 1].Value);
                }
                else
                {
                    Assert.True(data[i].Value >= data[i + 1].Value);
                }

                // Estabilidad: si los valores son iguales, el indice original debe ser estrictamente creciente
                if (data[i].Value == data[i + 1].Value)
                {
                    Assert.True(
                        data[i].OriginalIndex < data[i + 1].OriginalIndex,
                        $"Inestabilidad detectada en pos {i} y {i + 1} para valor {data[i].Value}: " +
                        $"OriginalIndex {data[i].OriginalIndex} antes de {data[i + 1].OriginalIndex}");
                }
            }
        }

        #endregion
    }
}
