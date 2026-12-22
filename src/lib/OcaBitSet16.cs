
namespace DeusO.AES70
{
    /// <summary>
    /// Class implementing an OcaBitSet16.
    /// </summary>
    public class OcaBitSet16
    {
        ushort data;

        /// <summary>
        /// Constructs and empty (all zero bits) bitset.
        /// </summary>
        public OcaBitSet16()
        {
            this.data = 0;
        }

        /// <summary>
        /// Constructs a bitset from a given ushort.
        /// </summary>
        /// <param name="data"></param>
        public OcaBitSet16(ushort data)
        {
            this.data = data;
        }

        /// <summary>
        /// Sets all bits in the bitset.
        /// </summary>
        /// <param name="data"></param>
        public void set(ushort data)
        {
            this.data = data;
        }

        /// <summary>
        /// Returns the bitset as an int.
        /// </summary>
        /// <param name="bitset"></param>
        static public explicit operator int(OcaBitSet16 bitset)
        {
            return bitset.data;
        }

        /// <summary>
        /// Returns the bitset as an ushort.
        /// </summary>
        /// <param name="bitset"></param>
        static public explicit operator ushort(OcaBitSet16 bitset)
        {
            return bitset.data;
        }

        /// <summary>
        /// Allows accessing individual bits in the bitset.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool this[int key]
        {
            get
            {
                return (data & (1 << key)) != 0;
            }
            set
            {
                if (value)
                {
                    data |= (ushort)(1 << key);
                }
                else
                {
                    data &= (ushort)~(1 << key);
                }
            }
        }

        /// <summary>
        /// Returns a hash code for this bitset.
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return data.GetHashCode();
        }

        /// <summary>
        /// Compares bitsets.
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public override bool Equals(System.Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            return data == ((OcaBitSet16)o).data;
        }
    }
}
