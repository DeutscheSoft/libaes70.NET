
namespace DeusO.AES70 {
  public class OcaBitSet16
  {
    ushort data;

    public OcaBitSet16()
    {
      this.data = 0;
    }

    public OcaBitSet16(ushort data)
    {
      this.data = data;
    }

    public void set(ushort data)
    {
      this.data = data;
    }

    static public explicit operator int(OcaBitSet16 bitset)
    {
      return bitset.data;
    }

    static public explicit operator ushort(OcaBitSet16 bitset)
    {
      return bitset.data;
    }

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

    public override int GetHashCode() {
      return data.GetHashCode();
    }

    public override bool Equals(System.Object o) {
      if (o == null || GetType() != o.GetType())
        return false;

      return data.Equals(data);
    }
  }
}
