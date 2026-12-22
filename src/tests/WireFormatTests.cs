using System.Collections;
using DeusO.AES70;
using Xunit;

/// <summary>
/// Compares handwritten encoders with the expected bytes.
/// </summary>
public class WireFormatTests
{
    private static void Check<T>(byte[] expected, T value, OCP1.EncodedLengthFunc<T> length,
                                 OCP1.EncodeFunc<T> encode, OCP1.DecodeFunc<T> decode)
    {
        Assert.Equal((uint)expected.Length, length(value));

        byte[] buffer = new byte[expected.Length];

        Assert.Equal((uint)expected.Length, encode(buffer, 0, value));
        Assert.Equal(expected, buffer);
        Assert.Equal((uint)expected.Length, decode(expected, 0, out T decoded));
        Assert.Equal(value, decoded);
    }

    private static void CheckVariant(byte[] expected, OneOf.OneOf<ushort, string> value)
    {
        Check(expected, value,
              OCP1.MakeEncodedLengthVariant<ushort, string>(OCP1.EncodedLengthUInt16, OCP1.EncodedLengthString),
              OCP1.MakeEncoderVariant<ushort, string>(OCP1.EncodeUInt16, OCP1.EncodeString),
              OCP1.DecoderVariant<ushort, string>(OCP1.DecodeUInt16, OCP1.DecodeString));
    }

    [Fact]
    public void Variant()
    {
        CheckVariant(new byte[] { 0, 0x12, 0x34 }, OneOf.OneOf<ushort, string>.FromT0(0x1234));
        CheckVariant(new byte[] { 1, 0, 1, 65 }, OneOf.OneOf<ushort, string>.FromT1("A"));
        Assert.Throws<ProtocolError>(
            () => OCP1.DecodeVariant<ushort, string>(new byte[] { 2, 0, 0 }, 0, out _, OCP1.DecodeUInt16, OCP1.DecodeString));
        Assert.Throws<InvalidOperationException>(() => OneOf.OneOf<ushort, string>.FromT0(1).AsT1);
        // the index matters even if both types are the same
        Assert.NotEqual(OneOf.OneOf<uint, uint>.FromT0(1), OneOf.OneOf<uint, uint>.FromT1(1));
    }

    [Fact]
    public void Array32()
    {
        Check(new byte[] { 0, 0, 0, 2, 0, 1, 0, 2 }, new ushort[] { 1, 2 },
              OCP1.MakeEncodedLengthArray32<ushort>(OCP1.EncodedLengthUInt16),
              OCP1.MakeEncoderArray32<ushort>(OCP1.EncodeUInt16),
              OCP1.DecoderArray32<ushort>(OCP1.DecodeUInt16));
        Assert.Throws<ProtocolError>(
            () => OCP1.DecodeArray32<ushort>(new byte[] { 255, 255, 255, 255 }, 0, out _, OCP1.DecodeUInt16));
    }

    [Fact]
    public void LongBlob()
    {
        Check(new byte[] { 0, 0, 0, 2, 7, 8 }, new byte[] { 7, 8 },
              OCP1.EncodedLengthLongBlob, OCP1.EncodeLongBlob, OCP1.DecodeLongBlob);
        Assert.Throws<ProtocolError>(() => OCP1.DecodeLongBlob(new byte[] { 255, 255, 255, 255 }, 0, out _));

        // longer than the maximum length of a Blob
        byte[] value = new byte[70000];
        byte[] buffer = new byte[OCP1.EncodedLengthLongBlob(value)];
        value[69999] = 1;
        OCP1.EncodeLongBlob(buffer, 0, value);
        OCP1.DecodeLongBlob(buffer, 0, out byte[] decoded);
        Assert.Equal(value, decoded);
    }

    [Fact]
    public void Interval()
    {
        Check(new byte[] { 0, 1, 0, 2, 0, 12 },
              new OcaInterval<ushort>(1, 2, new OcaIntervalBounds { MinInclusive = true, MaxInclusive = true }),
              OCP1.MakeEncodedLengthInterval<ushort>(OCP1.EncodedLengthUInt16),
              OCP1.MakeEncoderInterval<ushort>(OCP1.EncodeUInt16),
              OCP1.DecoderInterval<ushort>(OCP1.DecodeUInt16));
    }

    [Fact]
    public void Notification2Message()
    {
        byte[] message = {
            0x3b, 0, 1, 0, 0, 0, 24, 5, 0, 1, // header
            0, 0, 0, 15, 0, 0, 0x10, 0, 0, 1, 0, 2, 0, 7, 8
        };
        var notification = new Notification2(new OcaEvent(4096, new OcaEventID(1, 2)), false, new byte[] { 7, 8 });

        Assert.Equal(message, MessageWriter.EncodeMessage(new PDUType[] { notification }));

        var decoded = (Notification2)Assert.Single(new MessageParser().Parse(message));

        Assert.Equal(notification.Event, decoded.Event);
        Assert.False(decoded.IsException);
        Assert.Equal(new byte[] { 7, 8 }, decoded.parameters.data);

        foreach (byte size in new byte[] { 12, 16 })
        {
            message[13] = size;
            Assert.Throws<ProtocolError>(() => new MessageParser().Parse(message));
        }
    }

    [Fact]
    public void DictionariesAreComparedByContent()
    {
        Func<ushort, ushort, ushort, OcaMediaSinkConnector> create = (key1, key2, index) => new OcaMediaSinkConnector
        {
            ChannelPinMap = new Dictionary<ushort, List<OcaPortID>>
            {
                { key1, new List<OcaPortID> { new OcaPortID(default, 1) } },
                { key2, new List<OcaPortID> { new OcaPortID(default, index) } },
            }
        };

        // different order
        var other = create(2, 1, 1);

        Assert.True(create(1, 2, 1).Equals(other));
        Assert.Equal(create(1, 2, 1).GetHashCode(), other.GetHashCode());
        Assert.False(create(1, 2, 1).Equals(create(1, 2, 3)));
        Assert.False(create(1, 2, 1).Equals(create(1, 3, 1)));
        Assert.False(create(1, 2, 1).Equals(new OcaMediaSinkConnector()));
        Assert.False(new OcaMediaSinkConnector().Equals(create(1, 2, 1)));
    }

    [Fact]
    public void StructsAreComparedByContent()
    {
        Func<ushort, OcaClassIdentification> create = field => new OcaClassIdentification(new ushort[] { 1, field }, 2);

        Assert.True(create(1).Equals(create(1)));
        Assert.Equal(create(1).GetHashCode(), create(1).GetHashCode());
        Assert.False(create(1).Equals(create(2)));
        Assert.True(new OcaClassIdentification().Equals(new OcaClassIdentification()));
        Assert.False(new OcaClassIdentification().Equals(create(1)));
        new OcaClassIdentification().GetHashCode();

        Assert.False(new OcaDeviceState(1).Equals(new OcaDeviceState(2)));
        Assert.True(new OcaDeviceState(1).Equals(new OcaDeviceState(1)));
    }
}
