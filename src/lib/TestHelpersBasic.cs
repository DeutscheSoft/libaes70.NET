using System;
using System.Collections;
using System.Collections.Generic;

namespace DeusO.AES70
{
    /// <summary>
    /// Generates random values of the basic data types. The functions for all other
    /// types are generated, see TestHelpers.cs.
    /// </summary>
    public static partial class TestHelpers
    {
        public static System.Boolean RandomBoolean(Random random)
        {
            return (random.Next() & 1) == 0;
        }

        public static byte RandomUInt8(Random random)
        {
            return (byte)random.Next();
        }

        public static ushort RandomUInt16(Random random)
        {
            return (ushort)random.Next();
        }

        public static uint RandomUInt32(Random random)
        {
            return (uint)random.Next();
        }

        public static ulong RandomUInt64(Random random)
        {
            var tmp = new byte[8];
            random.NextBytes(tmp);
            return (ulong)System.BitConverter.ToInt64(tmp, 0);
        }

        public static sbyte RandomInt8(Random random)
        {
            return (sbyte)RandomUInt8(random);
        }

        public static short RandomInt16(Random random)
        {
            return (short)RandomUInt16(random);
        }

        public static int RandomInt32(Random random)
        {
            return (int)RandomUInt32(random);
        }

        public static long RandomInt64(Random random)
        {
            return (long)RandomUInt64(random);
        }

        public static float RandomSingle(Random random)
        {
            return (float)random.NextDouble();
        }

        public static double RandomDouble(Random random)
        {
            return random.NextDouble();
        }

        public static T RandomBitSet16<T>(Random random)
          where T : OcaBitSet16, new()
        {
            T ret = new T();
            ret.set(RandomUInt16(random));
            return ret;
        }

        public static byte[] RandomBlob(Random random, ushort len)
        {
            var tmp = new byte[len];
            random.NextBytes(tmp);
            return tmp;
        }

        public static byte[] RandomBlob(Random random)
        {
            return RandomBlob(random, (ushort)(random.Next() & 0xff));
        }

        public static string RandomString(Random random)
        {
            return System.Text.Encoding.Unicode.GetString(RandomBlob(random));
        }

        public static BitArray RandomBitstring(Random random)
        {
            return new BitArray(RandomBlob(random, (ushort)(random.Next() & 0xff)));
        }

        public delegate T RandomFunc<T>(Random random);

        public static RandomFunc<BitArray> RandomBitstringFixedLen(ushort len)
        {
            return (Random random) =>
            {
                var ret = new BitArray((int)len);
                for (ushort i = 0; i < len; i++)
                {
                    ret.Set((int)i, RandomBoolean(random));
                }
                return ret;
            };
        }

        public static RandomFunc<byte[]> RandomBlobFixedLen(ushort len)
        {
            return (Random random) => RandomBlob(random, len);
        }

        public static RandomFunc<T[]> RandomArray<T>(RandomFunc<T> gen)
        {
            return (Random random) =>
            {
                int n = RandomUInt16(random) & 63;
                var ret = new T[n];
                for (int i = 0; i < n; i++)
                {
                    ret[i] = gen(random);
                }
                return ret;
            };
        }

        public static RandomFunc<T[]> RandomArrayFixedLen<T>(int N, RandomFunc<T> gen)
        {
            return (Random random) =>
            {
                var ret = new T[N];
                for (int i = 0; i < N; i++)
                {
                    ret[i] = gen(random);
                }
                return ret;
            };
        }

        public static RandomFunc<T[,]> RandomMatrix<T>(RandomFunc<T> gen)
        {
            return (Random random) =>
            {
                int n = RandomUInt16(random) & 7;
                int k = RandomUInt16(random) & 7;
                var ret = new T[n, k];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < k; j++)
                    {
                        ret[i, j] = gen(random);
                    }
                }
                return ret;
            };
        }

        public static RandomFunc<Dictionary<TKey, TValue>>
          RandomMap<TKey, TValue>(RandomFunc<TKey> gen_key,
                                  RandomFunc<TValue> gen_value)
        {
            return (Random random) =>
            {
                int n = RandomUInt16(random) & 63;
                var ret = new Dictionary<TKey, TValue>(n);
                for (int i = 0; i < n; i++)
                {
                    TKey key;
                    do
                    {
                        key = gen_key(random);
                    } while (ret.ContainsKey(key));
                    ret.Add(key, gen_value(random));
                }
                return ret;
            };
        }

        public static RandomFunc<Dictionary<TKey, List<TValue>>>
          RandomMultiMap<TKey, TValue>(RandomFunc<TKey> gen_key,
                                  RandomFunc<TValue> gen_value)
        {
            return (Random random) =>
            {
                int n = RandomUInt16(random) & 63;
                var ret = new Dictionary<TKey, List<TValue>>(n);
                for (ushort i = 0; i < n; i++)
                {
                    var tmp = new List<TValue>();

                    do
                    {
                        tmp.Add(gen_value(random));
                    } while (RandomBoolean(random));

                    TKey key;

                    do
                    {
                        key = gen_key(random);
                    } while (ret.ContainsKey(key));

                    ret.Add(key, tmp);
                }
                return ret;
            };
        }

        public static byte[] RandomLongBlob(Random random)
        {
            return RandomBlob(random);
        }

        public static RandomFunc<T[]> RandomArray32<T>(RandomFunc<T> gen)
        {
            return RandomArray<T>(gen);
        }

        public static RandomFunc<OcaInterval<T>> RandomInterval<T>(RandomFunc<T> gen)
        {
            return (Random random) => new OcaInterval<T>(gen(random), gen(random), RandomBitSet16<OcaIntervalBounds>(random));
        }

        public static RandomFunc<OneOf.OneOf<T1, T2>> RandomVariant<T1, T2>(RandomFunc<T1> gen1, RandomFunc<T2> gen2)
        {
            return (Random random) =>
            {
                if (RandomBoolean(random))
                    return OneOf.OneOf<T1, T2>.FromT0(gen1(random));
                return OneOf.OneOf<T1, T2>.FromT1(gen2(random));
            };
        }
    }
}
