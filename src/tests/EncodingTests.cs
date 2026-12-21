using System.Reflection;
using Xunit;

/// <summary>
/// Runs all generated tests in SimpleEncodingTest.cs.
/// </summary>
public class EncodingTests
{
    public static IEnumerable<object[]> TestNames()
    {
        return typeof(TestApp).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(m => m.Name.StartsWith("Test"))
            .Select(m => new object[] { m.Name });
    }

    [Theory]
    [MemberData(nameof(TestNames))]
    public void EncodeDecode(string name)
    {
        int seed = Random.Shared.Next();
        var test = typeof(TestApp).GetMethod(name).CreateDelegate<TestApp.TestFunction>();
        Exception error = Record.Exception(() => test(new Random(seed)));

        Assert.True(error == null, $"{name} failed with seed {seed}: {error}");
    }
}
