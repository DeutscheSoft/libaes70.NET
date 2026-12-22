/* Basic encoding/decoding functions */

using System;
using System.Collections;
using System.Collections.Generic;

namespace DeusO.AES70
{

    /// <summary>
    /// OCP.1 encoding functions for all basic types.
    /// </summary>
    public static class OCP1
    {

        /// <summary>
        /// Interface implemented by all classes which can be serialized using OCP.1.
        /// </summary>
        public interface IDataType
        {
            /// <summary>
            /// Returns the length of the encoding of this object.
            /// </summary>
            uint OCP1EncodedLength();

            /// <summary>
            /// Encodes this object.
            /// </summary>
            uint OCP1Encode(byte[] buffer, uint pos);
        }

        /// <summary>
        /// Delegate for OCP.1 decoding.
        /// </summary>
        /// <typeparam name="T">Datatype to decode.</typeparam>
        /// <param name="buffer">Buffer to decode from.</param>
        /// <param name="pos">Position in the buffer to start decoding at.</param>
        /// <param name="ret">The decoded data type.</param>
        /// <returns>The next position.</returns>
        public delegate uint DecodeFunc<T>(
            byte[] buffer, uint pos, out T ret);

        /* Decoder functions */

        /// <summary>
        /// Decode one <c>UInt8</c>.
        /// </summary>
        public static uint DecodeUInt8(byte[] buffer, uint pos,
                                       out System.Byte v)
        {
            v = buffer[pos];
            return pos + 1;
        }

        /// <summary>
        /// Decode one <c>UInt16</c>.
        /// </summary>
        public static uint DecodeUInt16(byte[] buffer, uint pos,
                                        out System.UInt16 v)
        {
            unchecked
            {
                int tmp = ((ushort)buffer[pos + 0] << 8) | (ushort)buffer[pos + 1];
                v = (ushort)tmp;
                return pos + 2;
            }
        }

        /// <summary>
        /// Decode one <c>Boolean</c>.
        /// </summary>
        public static uint DecodeBoolean(byte[] buffer, uint pos,
                                         out bool v)
        {
            unchecked
            {
                v = buffer[pos] != 0;
                return pos + 1;
            }
        }

        /// <summary>
        /// Decode one <c>UInt32</c>.
        /// </summary>
        public static uint DecodeUInt32(byte[] buffer, uint pos,
                                        out System.UInt32 v)
        {
            unchecked
            {
                v = ((uint)buffer[pos + 0] << 24) |
                    ((uint)buffer[pos + 1] << 16) |
                    ((uint)buffer[pos + 2] << 8) |
                     (uint)buffer[pos + 3];
                return pos + 4;
            }
        }

        /// <summary>
        /// Decode one <c>UInt64</c>.
        /// </summary>
        public static uint DecodeUInt64(byte[] buffer, uint pos,
                                        out System.UInt64 v)
        {
            unchecked
            {
                v = ((ulong)buffer[pos + 0] << 56) |
                    ((ulong)buffer[pos + 1] << 48) |
                    ((ulong)buffer[pos + 2] << 40) |
                    ((ulong)buffer[pos + 3] << 32) |
                    ((ulong)buffer[pos + 4] << 24) |
                    ((ulong)buffer[pos + 5] << 16) |
                    ((ulong)buffer[pos + 6] << 8) |
                     (ulong)buffer[pos + 7];
                return pos + 8;
            }
        }

        /// <summary>
        /// Decode one <c>Int8</c>.
        /// </summary>
        public static uint DecodeInt8(byte[] buffer, uint pos,
                                      out System.SByte v)
        {
            unchecked
            {
                byte tmp;
                pos = DecodeUInt8(buffer, pos, out tmp);
                v = (sbyte)tmp;
                return pos;
            }
        }

        /// <summary>
        /// Decode one <c>Int16</c>.
        /// </summary>
        public static uint DecodeInt16(byte[] buffer, uint pos,
                                       out System.Int16 v)
        {
            unchecked
            {
                ushort tmp;
                pos = DecodeUInt16(buffer, pos, out tmp);
                v = (short)tmp;
                return pos;
            }
        }

        /// <summary>
        /// Decode one <c>Int32</c>.
        /// </summary>
        public static uint DecodeInt32(byte[] buffer, uint pos,
                                       out System.Int32 v)
        {
            unchecked
            {
                uint tmp;
                pos = DecodeUInt32(buffer, pos, out tmp);
                v = (int)tmp;
                return pos;
            }
        }

        /// <summary>
        /// Decode one <c>Int64</c>.
        /// </summary>
        public static uint DecodeInt64(byte[] buffer, uint pos,
                                       out System.Int64 v)
        {
            unchecked
            {
                ulong tmp;
                pos = DecodeUInt64(buffer, pos, out tmp);
                v = (long)tmp;
                return pos;
            }
        }

        /// <summary>
        /// Decode one <c>Single</c>.
        /// </summary>
        public static uint DecodeSingle(byte[] buffer, uint pos,
                                        out System.Single v)
        {
            unchecked
            {
                int tmp;
                pos = DecodeInt32(buffer, pos, out tmp);
                v = BitConverter.ToSingle(BitConverter.GetBytes(tmp), 0);
                return pos;
            }
        }

        /// <summary>
        /// Decode one <c>Double</c>.
        /// </summary>
        public static uint DecodeDouble(byte[] buffer, uint pos,
                                        out System.Double v)
        {
            unchecked
            {
                long tmp;
                pos = DecodeInt64(buffer, pos, out tmp);
                v = BitConverter.Int64BitsToDouble(tmp);
                return pos;
            }
        }

        /// <summary>
        /// Decodes a <c>BlobFixedLen</c>.
        /// </summary>
        public static uint DecodeBlobFixedLen(byte[] buffer, uint pos,
          out byte[] v, ushort n)
        {
            byte[] ret = new byte[n];
            Array.Copy(buffer, pos, ret, 0, n);
            pos += n;
            v = ret;
            return pos;
        }

        /// <summary>
        /// Returns a delegate which decodes a <c>BlobFixedLen</c>.
        /// </summary>
        public static DecodeFunc<byte[]> DecoderBlobFixedLen(ushort n)
        {
            return (byte[] buffer, uint pos, out byte[] v) =>
            {
                return DecodeBlobFixedLen(buffer, pos, out v, n);
            };
        }

        /// <summary>
        /// Decode one <c>Blob</c>.
        /// </summary>
        public static uint DecodeBlob(byte[] buffer, uint pos,
                                      out byte[] v)
        {
            ushort n;
            pos = DecodeUInt16(buffer, pos, out n);
            if (n > 0)
            {
                byte[] ret = new byte[n];
                Array.Copy(buffer, pos, ret, 0, n);
                pos += n;
                v = ret;
            }
            else
            {
                v = null;
            }
            return pos;
        }

        static internal uint low_decode_bitstring(byte[] buffer, uint pos, ushort len, out BitArray v)
        {
            BitArray tmp = new BitArray((int)len);

            for (ushort k = 0; k < len; k++)
            {
                tmp.Set((int)k, (buffer[pos + (k >> 3)] & (128 >> (k & 7))) != 0);
            }

            v = tmp;
            return pos + (uint)((len + 7) >> 3);
        }

        /// <summary>
        /// Decode one <c>Bitstring</c>.
        /// </summary>
        public static uint DecodeBitstring(byte[] buffer, uint pos, out BitArray v)
        {
            ushort n;
            pos = DecodeUInt16(buffer, pos, out n);
            return low_decode_bitstring(buffer, pos, n, out v);
        }

        private static uint utf8_encoded_length(byte[] buffer, uint pos, uint codepoints)
        {
            uint i = pos;

            for (uint k = 0; k < codepoints; k++)
            {
                byte c = buffer[i];
                i++;
                if (c <= 0x7f) continue;
                if (c < 0xc2)
                    throw new ArgumentException("Buffer contains unexpected continuation byte.");
                i++;
                if (c <= 0xdf) continue;
                i++;
                if (c <= 0xef) continue;
                i++;
                if (c <= 0xf4) continue;

                throw new ArgumentException("Buffer contains invalid UTF8.");
            }

            return i - pos;
        }

        /// <summary>
        /// Decode one <c>String</c>.
        /// </summary>
        public static uint DecodeString(byte[] buffer, uint pos,
                                        out string v)
        {
            ushort codepoints;
            pos = DecodeUInt16(buffer, pos, out codepoints);
            uint bytes = utf8_encoded_length(buffer, pos, codepoints);
            v = System.Text.Encoding.UTF8.GetString(buffer, (int)pos, (int)bytes);
            pos += bytes;
            return pos;
        }

        /// <summary>
        /// Decode one <c>BitSet16</c>.
        /// </summary>
        public static uint DecodeBitSet16<T>(byte[] buffer, uint pos,
                                              out T v)
          where T : OcaBitSet16, new()
        {
            ushort tmp;
            pos = DecodeUInt16(buffer, pos, out tmp);
            v = new T();
            v.set(tmp);
            return pos;
        }

        /// <summary>
        /// Decoder for a <c>Array</c>.
        /// </summary>
        public static uint DecodeArray<T>(byte[] buffer, uint pos, out T[] v,
                                          DecodeFunc<T> decode)
        {
            ushort n;
            pos = DecodeUInt16(buffer, pos, out n);
            T[] ret = new T[n];

            for (ushort i = 0; i < n; i++)
            {
                pos = decode(buffer, pos, out ret[i]);
            }

            v = ret;

            return pos;
        }

        /// <summary>
        /// Decoder for a <c>Array</c>.
        /// </summary>
        public static DecodeFunc<T[]> DecoderArray<T>(
          DecodeFunc<T> decode)
        {
            return (byte[] buffer, uint pos, out T[] v) =>
            {
                return DecodeArray<T>(buffer, pos, out v, decode);
            };
        }

        /// <summary>
        /// Decodes a fixed length <c>Array</c>.
        /// </summary>
        public static uint DecodeArrayFixedLen<T>(
          byte[] buffer, uint pos, out T[] v,
          int N,
          DecodeFunc<T> decode)
        {
            T[] ret = new T[N];

            for (ushort i = 0; i < N; i++)
            {
                pos = decode(buffer, pos, out ret[i]);
            }

            v = ret;

            return pos;
        }

        /// <summary>
        /// Decoder for a fixed length <c>Array</c>.
        /// </summary>
        public static DecodeFunc<T[]> DecoderArrayFixedLen<T>(
          int N,
          DecodeFunc<T> decode)
        {
            return (byte[] buffer, uint pos, out T[] v) =>
            {
                return DecodeArrayFixedLen<T>(buffer, pos, out v, N, decode);
            };
        }

        /// <summary>
        /// Decodes a 2-dimensional <c>Array</c>.
        /// </summary>
        public static uint DecodeMatrix<T>(byte[] buffer, uint pos, out T[,] v,
          DecodeFunc<T> decode)
        {
            ushort n;
            ushort k;
            pos = DecodeUInt16(buffer, pos, out n);
            pos = DecodeUInt16(buffer, pos, out k);

            T[,] ret = new T[n, k];

            /* FIXME: probably wrong */
            for (ushort j = 0; j < k; j++)
            {
                for (ushort i = 0; i < n; i++)
                {
                    pos = decode(buffer, pos, out ret[i, j]);
                }
            }

            v = ret;

            return pos;
        }

        /// <summary>
        /// Returns a delegate which Decodes a 2-dimensional <c>Array</c>.
        /// </summary>
        public static DecodeFunc<T[,]> DecoderMatrix<T>(
          DecodeFunc<T> decode)
        {
            return (byte[] buffer, uint pos, out T[,] v) =>
            {
                return DecodeMatrix<T>(buffer, pos, out v, decode);
            };
        }

        /// <summary>
        /// Decoder for a <c>Map</c>.
        /// </summary>
        public static uint DecodeMap<TKey, TValue>(byte[] buffer, uint pos, out Dictionary<TKey, TValue> v,
          DecodeFunc<TKey> decode_key, DecodeFunc<TValue> decode_value)
        {
            ushort n;
            pos = DecodeUInt16(buffer, pos, out n);

            Dictionary<TKey, TValue> ret = new Dictionary<TKey, TValue>(n);

            for (ushort i = 0; i < n; i++)
            {
                TKey key;
                TValue value;

                pos = decode_key(buffer, pos, out key);
                pos = decode_value(buffer, pos, out value);

                ret.Add(key, value);
            }

            v = ret;

            return pos;
        }

        /// <summary>
        /// Decoder for a <c>Map</c>.
        /// </summary>
        public static DecodeFunc<Dictionary<TKey, TValue>>
        DecoderMap<TKey, TValue>(
          DecodeFunc<TKey> decode_key, DecodeFunc<TValue> decode_value)
        {
            return (byte[] buffer, uint pos, out Dictionary<TKey, TValue> v) =>
            {
                return DecodeMap<TKey, TValue>(buffer, pos, out v, decode_key, decode_value);
            };
        }

        /// <summary>
        /// Decoder for a <c>Multi-Map</c>.
        /// </summary>
        public static uint DecodeMultiMap<TKey, TValue>(byte[] buffer, uint pos, out Dictionary<TKey, List<TValue>> v,
         DecodeFunc<TKey> decode_key, DecodeFunc<TValue> decode_value)
        {
            ushort n;

            pos = DecodeUInt16(buffer, pos, out n);

            Dictionary<TKey, List<TValue>> ret = new Dictionary<TKey, List<TValue>>(n);

            for (ushort i = 0; i < n; i++)
            {
                TKey key;
                TValue value;

                pos = decode_key(buffer, pos, out key);
                pos = decode_value(buffer, pos, out value);

                List<TValue> tmp;

                if (ret.TryGetValue(key, out tmp))
                {
                    tmp.Add(value);
                }
                else
                {
                    tmp = new List<TValue>();
                    tmp.Add(value);
                    ret.Add(key, tmp);
                }
            }

            v = ret;

            return pos;
        }

        /// <summary>
        /// Decoder for a <c>Multi-Map</c>.
        /// </summary>
        public static DecodeFunc<Dictionary<TKey, List<TValue>>>
        DecoderMultiMap<TKey, TValue>(
         DecodeFunc<TKey> decode_key, DecodeFunc<TValue> decode_value)
        {
            return (byte[] buffer, uint pos, out Dictionary<TKey, List<TValue>> v)
                =>
            {
                return DecodeMultiMap<TKey, TValue>(buffer, pos, out v, decode_key, decode_value);
            };
        }

        /* Encoder functions */

        /// <summary>
        /// Delegate for calculating the length in bytes of the OCP.1 encoding of type T.
        /// </summary>
        /// <typeparam name="T">The datatype.</typeparam>
        /// <param name="v">The instance of T to encode.</param>
        /// <returns>The length in bytes of the OCP.1 encoding of v.</returns>
        public delegate uint EncodedLengthFunc<T>(T v);

        /// <summary>
        /// Returns the length of the encoding of <c>UInt8</c>.
        /// </summary>
        public static uint EncodedLengthUInt8(byte v) { return 1; }

        /// <summary>
        /// Returns the length of the encoding of <c>Int8</c>.
        /// </summary>
        public static uint EncodedLengthInt8(sbyte v) { return 1; }

        /// <summary>
        /// Returns the length of the encoding of <c>Boolean</c>.
        /// </summary>
        public static uint EncodedLengthBoolean(bool v) { return 1; }

        /// <summary>
        /// Returns the length of the encoding of <c>UInt16</c>.
        /// </summary>
        public static uint EncodedLengthUInt16(ushort v) { return 2; }

        /// <summary>
        /// Returns the length of the encoding of <c>Int16</c>.
        /// </summary>
        public static uint EncodedLengthInt16(short v) { return 2; }

        /// <summary>
        /// Returns the length of the encoding of <c>UInt32</c>.
        /// </summary>
        public static uint EncodedLengthUInt32(uint v) { return 4; }

        /// <summary>
        /// Returns the length of the encoding of <c>Int32</c>.
        /// </summary>
        public static uint EncodedLengthInt32(int v) { return 4; }

        /// <summary>
        /// Returns the length of the encoding of <c>UInt64</c>.
        /// </summary>
        public static uint EncodedLengthUInt64(ulong v) { return 8; }

        /// <summary>
        /// Returns the length of the encoding of <c>Int64</c>.
        /// </summary>
        public static uint EncodedLengthInt64(long v) { return 8; }

        /// <summary>
        /// Returns the length of the encoding of <c>Single</c>.
        /// </summary>
        public static uint EncodedLengthSingle(float v) { return 4; }

        /// <summary>
        /// Returns the length of the encoding of <c>Double</c>.
        /// </summary>
        public static uint EncodedLengthDouble(double v) { return 8; }

        /// <summary>
        /// Returns the length of the encoding of <c>BitSet16</c>.
        /// </summary>
        public static uint EncodedLengthBitSet16<T>(T v)
        {
            return 2;
        }

        /// <summary>
        /// Returns the length of the encoding of <c>Blob</c>.
        /// </summary>
        public static uint EncodedLengthBlob(byte[] v)
        {
            return 2 + (uint)((v == null) ? 0 : v.Length);
        }

        /// <summary>
        /// Returns the length of the encoding of <c>Bitstring</c>.
        /// </summary>
        public static uint EncodedLengthBitstring(BitArray v)
        {
            return 2 + (((uint)v.Length + 7) >> 3);
        }

        /// <summary>
        /// Returns the length of the encoding of <c>String</c>.
        /// </summary>
        public static uint EncodedLengthString(string v)
        {
            uint bytes = 2;
            if (v != null)
                bytes += (uint)System.Text.Encoding.UTF8.GetByteCount(v);
            return bytes;
        }

        /// <summary>
        /// Returns the length of the encoding of fixed length <c>Blob</c>.
        /// </summary>
        public static uint EncodedLengthBlobFixedLen(byte[] v, uint n)
        {
            /* check if length is correct and throw an exception otherwise */
            return n;
        }

        /// <summary>
        /// Returns a delegate which calculates the length of the encoding of
        /// fixed length <c>Blob</c>.
        /// </summary>
        public static EncodedLengthFunc<byte[]> MakeEncodedLengthBlobFixedLen(uint n)
        {
            return (byte[] v) =>
            {
                return EncodedLengthBlobFixedLen(v, n);
            };
        }

        /// <summary>
        /// Returns the length of the encoding of fixed length <c>Bitstring</c>.
        /// </summary>
        public static EncodedLengthFunc<BitArray> MakeEncodedLengthBitstringFixedLen(ushort n)
        {
            return (BitArray v) =>
            {
                /* check if length is correct and throw an exception otherwise */
                return (uint)((n + 7) >> 3);
            };
        }

        /// <summary>
        /// Returns the length of the encoding of an <c>Array</c>.
        /// </summary>
        public static uint EncodedLengthArray<T>(T[] v, EncodedLengthFunc<T> len)
        {
            uint bytes = 2;

            if (v == null)
                return bytes;

            for (int i = 0; i < v.Length; i++)
            {
                bytes += len(v[i]);
            }
            return bytes;
        }

        /// <summary>
        /// Returns a delegate which calculates the length of the encoding
        /// of an <c>Array</c>.
        /// </summary>
        public static EncodedLengthFunc<T[]> MakeEncodedLengthArray<T>(
          EncodedLengthFunc<T> len)
        {
            return (T[] v) =>
            {
                return EncodedLengthArray<T>(v, len);
            };
        }

        /// <summary>
        /// Returns the length of the encoding of a fixed length <c>Array</c>.
        /// </summary>
        public static uint EncodedLengthArrayFixedLen<T>(T[] v, int N,
          EncodedLengthFunc<T> len)
        {
            uint bytes = 0;
            for (int i = 0; i < N; i++)
            {
                bytes += len(v[i]);
            }
            return bytes;
        }

        /// <summary>
        /// Returns a delegate which calculates the length of the encoding of a
        /// fixed length <c>Array</c>.
        /// </summary>
        public static EncodedLengthFunc<T[]> MakeEncodedLengthArrayFixedLen<T>(
          int N,
          EncodedLengthFunc<T> len)
        {
            return (T[] v) =>
            {
                return EncodedLengthArrayFixedLen<T>(v, N, len);
            };
        }

        /// <summary>
        /// Returns the length of the encoding of a 2-dimensional <c>Array</c>.
        /// </summary>
        public static uint EncodedLengthMatrix<T>(T[,] v,
          EncodedLengthFunc<T> len)
        {
            uint bytes = 2 + 2;
            for (int j = 0; j < v.GetLength(0); j++)
            {
                for (int i = 0; i < v.GetLength(1); i++)
                {
                    bytes += len(v[j, i]);
                }
            }
            return bytes;
        }


        /// <summary>
        /// Returns a delegate which calculates the length of the encoding of
        /// a 2-dimensional <c>Array</c>.
        /// </summary>
        public static EncodedLengthFunc<T[,]> MakeEncodedLengthMatrix<T>(
          EncodedLengthFunc<T> len)
        {
            return (T[,] v) =>
            {
                return EncodedLengthMatrix<T>(v, len);
            };
        }

        /// <summary>
        /// Returns the length of the encoding of a <c>Map</c>.
        /// </summary>
        public static uint EncodedLengthMap<TKey, TValue>(
          Dictionary<TKey, TValue> v,
          EncodedLengthFunc<TKey> len_key,
          EncodedLengthFunc<TValue> len_value)
        {
            uint bytes = 2;
            foreach (KeyValuePair<TKey, TValue> entry in v)
            {
                bytes += len_key(entry.Key);
                bytes += len_value(entry.Value);
            }
            return bytes;
        }

        /// <summary>
        /// Returns a delegate which calculates the length of the encoding
        /// of a <c>Map</c>.
        /// </summary>
        public static EncodedLengthFunc<Dictionary<TKey, TValue>>
        MakeEncodedLengthMap<TKey, TValue>(
          EncodedLengthFunc<TKey> len_key,
          EncodedLengthFunc<TValue> len_value)
        {
            return (Dictionary<TKey, TValue> v) =>
            {
                return EncodedLengthMap<TKey, TValue>(v, len_key, len_value);
            };
        }

        /// <summary>
        /// Returns the length of the encoding of a <c>MultiMap</c>.
        /// </summary>
        public static uint EncodedLengthMultiMap<TKey, TValue>(
          Dictionary<TKey, List<TValue>> v,
          EncodedLengthFunc<TKey> len_key,
          EncodedLengthFunc<TValue> len_value)
        {
            uint bytes = 2;
            foreach (KeyValuePair<TKey, List<TValue>> entry in v)
            {
                uint key_bytes = len_key(entry.Key);
                foreach (TValue tmp in entry.Value)
                {
                    bytes += key_bytes + len_value(tmp);
                }
            }
            return bytes;
        }

        /// <summary>
        /// Returns the length of the encoding of a <c>MultiMap</c>.
        /// </summary>
        public static EncodedLengthFunc<Dictionary<TKey, List<TValue>>>
        MakeEncodedLengthMultiMap<TKey, TValue>(
          EncodedLengthFunc<TKey> len_key,
          EncodedLengthFunc<TValue> len_value)
        {
            return (Dictionary<TKey, List<TValue>> v) =>
            {
                return EncodedLengthMultiMap<TKey, TValue>(v, len_key, len_value);
            };
        }

        /* actual encoders */
        /// <summary>
        /// Delegate for OCP.1 encoding an instance of type T.
        /// </summary>
        /// <typeparam name="T">The datatype.</typeparam>
        /// <param name="buffer">The buffer to encode into.</param>
        /// <param name="pos">The buffer position to encode at.</param>
        /// <param name="v">The value to encode.</param>
        /// <returns>Returns the next buffer position.</returns>
        public delegate uint EncodeFunc<T>(byte[] buffer, uint pos, T v);

        /// <summary>
        /// Encodes a <c>UInt8</c>.
        /// </summary>
        public static uint EncodeUInt8(byte[] buffer, uint pos,
                                       System.Byte v)
        {
            buffer[pos] = v;
            return pos + 1;
        }

        /// <summary>
        /// Encodes a <c>UInt16</c>.
        /// </summary>
        public static uint EncodeUInt16(byte[] buffer, uint pos,
                                        System.UInt16 v)
        {
            buffer[pos + 0] = (byte)(v >> 8);
            buffer[pos + 1] = (byte)v;
            return pos + 2;
        }

        /// <summary>
        /// Encodes a <c>Boolean</c>.
        /// </summary>
        public static uint EncodeBoolean(byte[] buffer, uint pos, bool v)
        {
            buffer[pos] = (byte)(v ? 1 : 0);
            return pos + 1;
        }

        /// <summary>
        /// Encodes a <c>UInt32</c>.
        /// </summary>
        public static uint EncodeUInt32(byte[] buffer, uint pos,
                                        System.UInt32 v)
        {
            buffer[pos + 0] = (byte)(v >> 24);
            buffer[pos + 1] = (byte)(v >> 16);
            buffer[pos + 2] = (byte)(v >> 8);
            buffer[pos + 3] = (byte)(v);
            return pos + 4;
        }

        /// <summary>
        /// Encodes a <c>UInt64</c>.
        /// </summary>
        public static uint EncodeUInt64(byte[] buffer, uint pos,
                                        System.UInt64 v)
        {
            buffer[pos + 0] = (byte)(v >> 56);
            buffer[pos + 1] = (byte)(v >> 48);
            buffer[pos + 2] = (byte)(v >> 40);
            buffer[pos + 3] = (byte)(v >> 32);
            buffer[pos + 4] = (byte)(v >> 24);
            buffer[pos + 5] = (byte)(v >> 16);
            buffer[pos + 6] = (byte)(v >> 8);
            buffer[pos + 7] = (byte)(v);
            return pos + 8;
        }

        /// <summary>
        /// Encodes a <c>Int8</c>.
        /// </summary>
        public static uint EncodeInt8(byte[] buffer, uint pos,
                                      System.SByte v)
        {
            byte tmp = (byte)v;
            return EncodeUInt8(buffer, pos, tmp);
        }

        /// <summary>
        /// Encodes a <c>Int16</c>.
        /// </summary>
        public static uint EncodeInt16(byte[] buffer, uint pos,
                                       System.Int16 v)
        {
            ushort tmp = (ushort)v;
            return EncodeUInt16(buffer, pos, tmp);
        }

        /// <summary>
        /// Encodes a <c>Int32</c>.
        /// </summary>
        public static uint EncodeInt32(byte[] buffer, uint pos,
                                       System.Int32 v)
        {
            uint tmp = (uint)v;
            return EncodeUInt32(buffer, pos, tmp);
        }

        /// <summary>
        /// Encodes a <c>Int64</c>.
        /// </summary>
        public static uint EncodeInt64(byte[] buffer, uint pos,
                                       System.Int64 v)
        {
            ulong tmp = (ulong)v;
            return EncodeUInt64(buffer, pos, tmp);
        }

        /// <summary>
        /// Encodes a <c>Single</c>.
        /// </summary>
        public static uint EncodeSingle(byte[] buffer, uint pos,
                                        System.Single v)
        {
            int tmp = BitConverter.ToInt32(BitConverter.GetBytes(v), 0);
            return EncodeInt32(buffer, pos, tmp);
        }

        /// <summary>
        /// Encodes a <c>Double</c>.
        /// </summary>
        public static uint EncodeDouble(byte[] buffer, uint pos,
                                        System.Double v)
        {
            long tmp = BitConverter.DoubleToInt64Bits(v);
            return EncodeInt64(buffer, pos, tmp);
        }

        /// <summary>
        /// Encodes a fixed length <c>Blob</c>.
        /// </summary>
        public static uint EncodeBlobFixedLen(byte[] buffer,
          uint pos, byte[] v, ushort n)
        {
            Array.Copy(v, 0, buffer, pos, n);
            pos += n;
            return pos;
        }

        /// <summary>
        /// Returns a delegate which encodes a fixed length <c>Blob</c>.
        /// </summary>
        public static EncodeFunc<byte[]> MakeEncoderBlobFixedLen(ushort n)
        {
            return (byte[] buffer, uint pos, byte[] v) =>
            {
                return EncodeBlobFixedLen(buffer, pos, v, n);
            };
        }

        /// <summary>
        /// Encodes a <c>Blob</c>.
        /// </summary>
        public static uint EncodeBlob(byte[] buffer, uint pos,
                                      byte[] v)
        {
            /* FIXME: check length */
            ushort n = (ushort)((v != null) ? v.Length : 0);
            pos = EncodeUInt16(buffer, pos, n);
            if (n > 0)
            {
                Array.Copy(v, 0, buffer, pos, n);
                pos += n;
            }
            return pos;
        }

        internal static uint low_encode_bitstring(byte[] buffer, uint pos, BitArray v,
                                         ushort len)
        {
            int bytes = (len + 7) >> 3;

            int k = 0;

            for (int i = 0; i < bytes; i++)
            {
                byte tmp = 0;

                for (int j = 0; j < 8 && k < len; k++, j++)
                {
                    if (v.Get(k))
                    {
                        tmp |= (byte)(128 >> j);
                    }
                }

                buffer[pos + i] = tmp;
            }

            return pos + (uint)bytes;
        }

        /// <summary>
        /// Encodes a <c>Bitstring</c>.
        /// </summary>
        public static uint EncodeBitstring(byte[] buffer, uint pos, BitArray v)
        {
            ushort n = (ushort)v.Length;
            pos = EncodeUInt16(buffer, pos, n);
            return low_encode_bitstring(buffer, pos, v, n);
        }

        /// <summary>
        /// Encodes a fixed length <c>Bitstring</c>.
        /// </summary>
        public static uint EncodeBitstringFixedLen(byte[] buffer, uint pos,
          BitArray v, ushort n)
        {
            return low_encode_bitstring(buffer, pos, v, n);
        }

        /// <summary>
        /// Returns a delegate which encodes a fixed length <c>Bitstring</c>.
        /// </summary>
        public static EncodeFunc<BitArray> MakeEncoderBitstringFixedLen(ushort n)
        {
            return (byte[] buffer, uint pos, BitArray v) =>
            {
                return low_encode_bitstring(buffer, pos, v, n);
            };
        }

        /// <summary>
        /// Encodes a <c>String</c>.
        /// </summary>
        public static uint EncodeString(byte[] buffer, uint pos,
                                        string v)
        {
            /* FIXME: check length */
            ushort codepoints = (v == null)
                ? (ushort)0
                : (ushort)(System.Text.Encoding.UTF32.GetByteCount(v) / 4);
            pos = EncodeUInt16(buffer, pos, codepoints);
            if (codepoints > 0)
                pos += (uint)System.Text.Encoding.UTF8.GetBytes(
                  v, 0, (int)v.Length, buffer, (int)pos);
            return pos;
        }

        /// <summary>
        /// Encodes an <c>BitSet16</c>.
        /// </summary>
        public static uint EncodeBitSet16<T>(byte[] buffer, uint pos,
                                           T v)
          where T : OcaBitSet16
        {
            ushort tmp = (ushort)v;
            return EncodeUInt16(buffer, pos, tmp);
        }

        /// <summary>
        /// Encodes an <c>Array</c>.
        /// </summary>
        public static uint EncodeArray<T>(byte[] buffer, uint pos, T[] v,
          EncodeFunc<T> encode)
        {
            ushort n = (v == null) ? (ushort)0 : (ushort)v.Length;
            pos = EncodeUInt16(buffer, pos, n);

            for (ushort i = 0; i < n; i++)
            {
                pos = encode(buffer, pos, v[i]);
            }

            return pos;
        }

        /// <summary>
        /// Returns a delegate which encodes for an <c>Array</c>.
        /// </summary>
        public static EncodeFunc<T[]> MakeEncoderArray<T>(
          EncodeFunc<T> encode)
        {
            return (byte[] buffer, uint pos, T[] v) =>
            {
                return EncodeArray<T>(buffer, pos, v, encode);
            };
        }

        /// <summary>
        /// Encodes a fixed length <c>Array</c>.
        /// </summary>
        public static uint EncodeArrayFixedLen<T>(byte[] buffer, uint pos, T[] v,
          int N, EncodeFunc<T> encode)
        {
            for (ushort i = 0; i < N; i++)
            {
                pos = encode(buffer, pos, v[i]);
            }

            return pos;
        }

        /// <summary>
        /// Returns a delegate which encodes a fixed length <c>Array</c>.
        /// </summary>
        public static EncodeFunc<T[]> MakeEncoderArrayFixedLen<T>(
          int N,
          EncodeFunc<T> encode)
        {
            return (byte[] buffer, uint pos, T[] v) =>
            {
                return EncodeArrayFixedLen<T>(buffer, pos, v, N, encode);
            };
        }

        /// <summary>
        /// Encodes a 2-dimensional <c>Array</c>.
        /// </summary>
        public static uint EncodeMatrix<T>(byte[] buffer, uint pos, T[,] v,
          EncodeFunc<T> encode)
        {
            /* FIXME: check length */
            ushort n = (ushort)v.GetLength(0);
            ushort k = (ushort)v.GetLength(1);
            pos = EncodeUInt16(buffer, pos, n);
            pos = EncodeUInt16(buffer, pos, k);

            /* FIXME: probably wrong */
            for (ushort j = 0; j < k; j++)
            {
                for (ushort i = 0; i < n; i++)
                {
                    pos = encode(buffer, pos, v[i, j]);
                }
            }

            return pos;
        }


        /// <summary>
        /// Returns a delegate which encodes a 2-dimensional <c>Array</c>.
        /// </summary>
        public static EncodeFunc<T[,]> MakeEncoderMatrix<T>(
          EncodeFunc<T> encode)
        {
            return (byte[] buffer, uint pos, T[,] v) =>
            {
                return EncodeMatrix<T>(buffer, pos, v, encode);
            };
        }

        /// <summary>
        /// Encodes a <c>Map</c>.
        /// </summary>
        public static uint EncodeMap<TKey, TValue>(
          byte[] buffer, uint pos, Dictionary<TKey, TValue> v,
          EncodeFunc<TKey> encode_key, EncodeFunc<TValue> encode_value)
        {
            ushort n = (ushort)v.Count;
            pos = EncodeUInt16(buffer, pos, n);

            foreach (KeyValuePair<TKey, TValue> entry in v)
            {
                pos = encode_key(buffer, pos, entry.Key);
                pos = encode_value(buffer, pos, entry.Value);
            }

            return pos;
        }

        /// <summary>
        /// Returns a delegate which encodes a <c>Map</c>.
        /// </summary>
        public static EncodeFunc<Dictionary<TKey, TValue>>
        MakeEncoderMap<TKey, TValue>(
          EncodeFunc<TKey> encode_key, EncodeFunc<TValue> encode_value)
        {
            return (byte[] buffer, uint pos, Dictionary<TKey, TValue> v) =>
            {
                return EncodeMap<TKey, TValue>(buffer, pos, v, encode_key, encode_value);
            };
        }

        /// <summary>
        /// Encodes a <c>MultiMap</c>.
        /// </summary>
        public static uint EncodeMultiMap<TKey, TValue>(
          byte[] buffer, uint pos, Dictionary<TKey, List<TValue>> v,
          EncodeFunc<TKey> encode_key, EncodeFunc<TValue> encode_value)
        {
            ushort n = 0;

            uint len_pos = pos;

            pos += 2;

            foreach (KeyValuePair<TKey, List<TValue>> entry in v)
            {
                foreach (TValue value in entry.Value)
                {
                    pos = encode_key(buffer, pos, entry.Key);
                    pos = encode_value(buffer, pos, value);
                    n++;
                }
            }

            EncodeUInt16(buffer, len_pos, n);

            return pos;
        }

        /// <summary>
        /// Encoder for a <c>MultiMap</c>.
        /// </summary>
        public static EncodeFunc<Dictionary<TKey, List<TValue>>>
        MakeEncoderMultiMap<TKey, TValue>(
         EncodeFunc<TKey> encode_key, EncodeFunc<TValue> encode_value)
        {
            return (byte[] buffer, uint pos, Dictionary<TKey, List<TValue>> v) =>
            {
                return EncodeMultiMap<TKey, TValue>(buffer, pos, v, encode_key, encode_value);
            };
        }

        /*
         * Types added in AES70-2024.
         */

        // Prevents the allocation of large buffers for invalid length fields.
        // The encoding of each entry has at least one byte.
        private static int CheckLength(byte[] buffer, uint pos, uint n)
        {
            if (n > buffer.Length - pos)
                throw new ProtocolError("Length field exceeds the available data.");
            return (int)n;
        }

        /// <summary>
        /// Decodes one <c>LongBlob</c>.
        /// </summary>
        public static uint DecodeLongBlob(byte[] buffer, uint pos, out byte[] v)
        {
            uint n;
            pos = DecodeUInt32(buffer, pos, out n);
            v = new byte[CheckLength(buffer, pos, n)];
            Array.Copy(buffer, pos, v, 0, n);
            return pos + n;
        }

        /// <summary>
        /// Returns the length of the encoding of <c>LongBlob</c>.
        /// </summary>
        public static uint EncodedLengthLongBlob(byte[] v)
        {
            return 4 + (uint)((v == null) ? 0 : v.Length);
        }

        /// <summary>
        /// Encodes a <c>LongBlob</c>.
        /// </summary>
        public static uint EncodeLongBlob(byte[] buffer, uint pos, byte[] v)
        {
            uint n = (uint)((v == null) ? 0 : v.Length);
            pos = EncodeUInt32(buffer, pos, n);
            if (n > 0) Array.Copy(v, 0, buffer, pos, n);
            return pos + n;
        }

        /// <summary>
        /// Decodes an <c>Array</c> with a 32 bit length field.
        /// </summary>
        public static uint DecodeArray32<T>(byte[] buffer, uint pos, out T[] v, DecodeFunc<T> decode)
        {
            uint n;
            pos = DecodeUInt32(buffer, pos, out n);
            T[] ret = new T[CheckLength(buffer, pos, n)];

            for (uint i = 0; i < n; i++)
            {
                pos = decode(buffer, pos, out ret[i]);
            }

            v = ret;
            return pos;
        }

        /// <summary>
        /// Returns a delegate which decodes an <c>Array</c> with a 32 bit length field.
        /// </summary>
        public static DecodeFunc<T[]> DecoderArray32<T>(DecodeFunc<T> decode)
        {
            return (byte[] buffer, uint pos, out T[] v) => DecodeArray32<T>(buffer, pos, out v, decode);
        }

        /// <summary>
        /// Returns the length of the encoding of an <c>Array</c> with a 32 bit length field.
        /// </summary>
        public static uint EncodedLengthArray32<T>(T[] v, EncodedLengthFunc<T> len)
        {
            // The only difference is the size of the length field.
            return 2 + EncodedLengthArray<T>(v, len);
        }

        /// <summary>
        /// Returns a delegate which calculates the length of the encoding of an
        /// <c>Array</c> with a 32 bit length field.
        /// </summary>
        public static EncodedLengthFunc<T[]> MakeEncodedLengthArray32<T>(EncodedLengthFunc<T> len)
        {
            return (T[] v) => EncodedLengthArray32<T>(v, len);
        }

        /// <summary>
        /// Encodes an <c>Array</c> with a 32 bit length field.
        /// </summary>
        public static uint EncodeArray32<T>(byte[] buffer, uint pos, T[] v, EncodeFunc<T> encode)
        {
            uint n = (uint)((v == null) ? 0 : v.Length);
            pos = EncodeUInt32(buffer, pos, n);

            for (uint i = 0; i < n; i++)
            {
                pos = encode(buffer, pos, v[i]);
            }

            return pos;
        }

        /// <summary>
        /// Returns a delegate which encodes an <c>Array</c> with a 32 bit length field.
        /// </summary>
        public static EncodeFunc<T[]> MakeEncoderArray32<T>(EncodeFunc<T> encode)
        {
            return (byte[] buffer, uint pos, T[] v) => EncodeArray32<T>(buffer, pos, v, encode);
        }

        /// <summary>
        /// Decodes an <see cref="OcaInterval{T}" />.
        /// </summary>
        public static uint DecodeInterval<T>(byte[] buffer, uint pos, out OcaInterval<T> v, DecodeFunc<T> decode)
        {
            T min, max;
            OcaIntervalBounds bounds;
            pos = decode(buffer, pos, out min);
            pos = decode(buffer, pos, out max);
            pos = DecodeBitSet16<OcaIntervalBounds>(buffer, pos, out bounds);
            v = new OcaInterval<T>(min, max, bounds);
            return pos;
        }

        /// <summary>
        /// Returns a delegate which decodes an <see cref="OcaInterval{T}" />.
        /// </summary>
        public static DecodeFunc<OcaInterval<T>> DecoderInterval<T>(DecodeFunc<T> decode)
        {
            return (byte[] buffer, uint pos, out OcaInterval<T> v) => DecodeInterval<T>(buffer, pos, out v, decode);
        }

        /// <summary>
        /// Returns the length of the encoding of an <see cref="OcaInterval{T}" />.
        /// </summary>
        public static uint EncodedLengthInterval<T>(OcaInterval<T> v, EncodedLengthFunc<T> len)
        {
            return len(v.Min) + len(v.Max) + 2;
        }

        /// <summary>
        /// Returns a delegate which calculates the length of the encoding of an
        /// <see cref="OcaInterval{T}" />.
        /// </summary>
        public static EncodedLengthFunc<OcaInterval<T>> MakeEncodedLengthInterval<T>(EncodedLengthFunc<T> len)
        {
            return (OcaInterval<T> v) => EncodedLengthInterval<T>(v, len);
        }

        /// <summary>
        /// Encodes an <see cref="OcaInterval{T}" />.
        /// </summary>
        public static uint EncodeInterval<T>(byte[] buffer, uint pos, OcaInterval<T> v, EncodeFunc<T> encode)
        {
            pos = encode(buffer, pos, v.Min);
            pos = encode(buffer, pos, v.Max);
            return EncodeBitSet16<OcaIntervalBounds>(buffer, pos, v.Bounds);
        }

        /// <summary>
        /// Returns a delegate which encodes an <see cref="OcaInterval{T}" />.
        /// </summary>
        public static EncodeFunc<OcaInterval<T>> MakeEncoderInterval<T>(EncodeFunc<T> encode)
        {
            return (byte[] buffer, uint pos, OcaInterval<T> v) => EncodeInterval<T>(buffer, pos, v, encode);
        }

        /// <summary>
        /// Decodes an <see cref="OneOf.OneOf{T1, T2}" />.
        /// </summary>
        public static uint DecodeVariant<T1, T2>(byte[] buffer, uint pos, out OneOf.OneOf<T1, T2> v,
                                                 DecodeFunc<T1> decode1, DecodeFunc<T2> decode2)
        {
            byte index;
            pos = DecodeUInt8(buffer, pos, out index);

            switch (index)
            {
                case 0:
                    {
                        T1 value;
                        pos = decode1(buffer, pos, out value);
                        v = OneOf.OneOf<T1, T2>.FromT0(value);
                        return pos;
                    }
                case 1:
                    {
                        T2 value;
                        pos = decode2(buffer, pos, out value);
                        v = OneOf.OneOf<T1, T2>.FromT1(value);
                        return pos;
                    }
                default:
                    throw new ProtocolError("Invalid index in variant.");
            }
        }

        /// <summary>
        /// Returns a delegate which decodes an <see cref="OneOf.OneOf{T1, T2}" />.
        /// </summary>
        public static DecodeFunc<OneOf.OneOf<T1, T2>> DecoderVariant<T1, T2>(DecodeFunc<T1> decode1, DecodeFunc<T2> decode2)
        {
            return (byte[] buffer, uint pos, out OneOf.OneOf<T1, T2> v) =>
                DecodeVariant<T1, T2>(buffer, pos, out v, decode1, decode2);
        }

        /// <summary>
        /// Returns the length of the encoding of an <see cref="OneOf.OneOf{T1, T2}" />.
        /// </summary>
        public static uint EncodedLengthVariant<T1, T2>(OneOf.OneOf<T1, T2> v,
                                                        EncodedLengthFunc<T1> len1, EncodedLengthFunc<T2> len2)
        {
            return 1 + (v.Index == 0 ? len1(v.AsT0) : len2(v.AsT1));
        }

        /// <summary>
        /// Returns a delegate which calculates the length of the encoding of an
        /// <see cref="OneOf.OneOf{T1, T2}" />.
        /// </summary>
        public static EncodedLengthFunc<OneOf.OneOf<T1, T2>> MakeEncodedLengthVariant<T1, T2>(EncodedLengthFunc<T1> len1,
                                                                                             EncodedLengthFunc<T2> len2)
        {
            return (OneOf.OneOf<T1, T2> v) => EncodedLengthVariant<T1, T2>(v, len1, len2);
        }

        /// <summary>
        /// Encodes an <see cref="OneOf.OneOf{T1, T2}" />.
        /// </summary>
        public static uint EncodeVariant<T1, T2>(byte[] buffer, uint pos, OneOf.OneOf<T1, T2> v,
                                                 EncodeFunc<T1> encode1, EncodeFunc<T2> encode2)
        {
            pos = EncodeUInt8(buffer, pos, (byte)v.Index);
            return v.Index == 0 ? encode1(buffer, pos, v.AsT0) : encode2(buffer, pos, v.AsT1);
        }

        /// <summary>
        /// Returns a delegate which encodes an <see cref="OneOf.OneOf{T1, T2}" />.
        /// </summary>
        public static EncodeFunc<OneOf.OneOf<T1, T2>> MakeEncoderVariant<T1, T2>(EncodeFunc<T1> encode1, EncodeFunc<T2> encode2)
        {
            return (byte[] buffer, uint pos, OneOf.OneOf<T1, T2> v) =>
                EncodeVariant<T1, T2>(buffer, pos, v, encode1, encode2);
        }
    }
}
