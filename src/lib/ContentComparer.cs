using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace DeusO.AES70
{
    /// <summary>
    /// Implements equality for the members of data types. Arrays and containers
    /// are equal if their content is, all other types use their own
    /// implementation of <c>Equals()</c>. The implementation is selected by the
    /// compiler based on the type of the member.
    /// </summary>
    internal static class ContentComparer
    {
        public static bool AreEqual<T>(T a, T b)
        {
            return EqualityComparer<T>.Default.Equals(a, b);
        }

        public static bool AreEqual<T>(T[] a, T[] b)
        {
            return StructuralComparisons.StructuralEqualityComparer.Equals(a, b);
        }

        public static bool AreEqual<T>(T[,] a, T[,] b)
        {
            if (a == null || b == null) return a == b;

            return a.GetLength(0) == b.GetLength(0) &&
                   a.GetLength(1) == b.GetLength(1) &&
                   a.Cast<T>().SequenceEqual(b.Cast<T>());
        }

        public static bool AreEqual(BitArray a, BitArray b)
        {
            if (a == null || b == null) return a == b;

            return a.Cast<bool>().SequenceEqual(b.Cast<bool>());
        }

        public static bool AreEqual<K, V>(Dictionary<K, V> a, Dictionary<K, V> b)
        {
            return AreEqual(a, b, AreEqual);
        }

        public static bool AreEqual<K, V>(Dictionary<K, List<V>> a, Dictionary<K, List<V>> b)
        {
            return AreEqual(a, b, (v1, v2) => v1 == null || v2 == null ? v1 == v2 : v1.SequenceEqual(v2));
        }

        private static bool AreEqual<K, V>(Dictionary<K, V> a, Dictionary<K, V> b, Func<V, V, bool> equals)
        {
            if (a == null || b == null) return a == b;

            V value;

            return a.Count == b.Count &&
                   a.All(entry => b.TryGetValue(entry.Key, out value) && equals(entry.Value, value));
        }

        public static int HashCode<T>(T o)
        {
            return o == null ? 0 : o.GetHashCode();
        }

        public static int HashCode<T>(T[] o)
        {
            return StructuralComparisons.StructuralEqualityComparer.GetHashCode(o);
        }

        // It is sufficient to use a part of the content for the types below.

        public static int HashCode<T>(T[,] o)
        {
            return o == null ? 0 : o.Length;
        }

        public static int HashCode(BitArray o)
        {
            return o == null ? 0 : o.Length;
        }

        public static int HashCode<K, V>(Dictionary<K, V> o)
        {
            // This must not depend on the order of the keys.
            return o == null ? 0 : o.Keys.Aggregate(o.Count, (hash, key) => hash ^ key.GetHashCode());
        }
    }
}
