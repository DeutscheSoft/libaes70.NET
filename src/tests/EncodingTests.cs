using System.Reflection;
using DeusO.AES70;
using Xunit;

/// <summary>
/// Runs all generated tests in SimpleEncodingTest.cs.
/// </summary>
public class EncodingTests
{
    public static IEnumerable<object[]> TestNames()
    {
        return typeof(SimpleEncodingTest).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(m => m.Name.StartsWith("Test"))
            .Select(m => new object[] { m.Name });
    }

    [Theory]
    [MemberData(nameof(TestNames))]
    public void EncodeDecode(string name)
    {
        int seed = Random.Shared.Next();
        var test = typeof(SimpleEncodingTest).GetMethod(name).CreateDelegate<Action<Random>>();
        Exception error = Record.Exception(() => test(new Random(seed)));

        Assert.True(error == null, $"{name} failed with seed {seed}: {error}");
    }

    /// <summary>
    /// Encodes and decodes random values and checks that the result is equal.
    /// </summary>
    public static void Check<T>(Random random,
                                TestHelpers.RandomFunc<T> generate,
                                OCP1.EncodedLengthFunc<T> encodedLength,
                                OCP1.EncodeFunc<T> encode,
                                OCP1.DecodeFunc<T> decode)
    {
        CheckValue(generate(random), encodedLength, encode, decode);
        CheckValue(TestHelpers.RandomArrayFixedLen<T>(11, generate)(random),
                   OCP1.MakeEncodedLengthArrayFixedLen<T>(11, encodedLength),
                   OCP1.MakeEncoderArrayFixedLen<T>(11, encode),
                   OCP1.DecoderArrayFixedLen<T>(11, decode));
    }

    private static void CheckValue<T>(T value,
                                      OCP1.EncodedLengthFunc<T> encodedLength,
                                      OCP1.EncodeFunc<T> encode,
                                      OCP1.DecodeFunc<T> decode)
    {
        // Use an offset in order to detect encoders which ignore the position.
        const uint OFFSET = 3;

        uint length = encodedLength(value);
        byte[] buffer = new byte[OFFSET + length];

        Assert.Equal(OFFSET + length, encode(buffer, OFFSET, value));

        T decoded;

        Assert.Equal(OFFSET + length, decode(buffer, OFFSET, out decoded));
        Assert.Equal(length, encodedLength(decoded));

        byte[] buffer2 = new byte[OFFSET + length];

        encode(buffer2, OFFSET, decoded);
        Assert.Equal(buffer, buffer2);

        if (value is OCP1.IDataType)
        {
            T decoded2;

            // Compare two decoded values since e.g. an empty blob is decoded as null.
            decode(buffer, OFFSET, out decoded2);
            Assert.True(decoded.Equals(decoded2), "Equal content is not equal.");
            Assert.Equal(decoded.GetHashCode(), decoded2.GetHashCode());
        }
    }
}
