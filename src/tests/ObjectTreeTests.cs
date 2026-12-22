using DeusO.AES70;
using DeusO.AES70.Controller;
using Xunit;

/// <summary>
/// Tests for building the object tree from the result of
/// <c>OcaBlock.GetActionObjectsRecursive</c>, see GitHub issue #1.
/// </summary>
public class ObjectTreeTests
{
    private const int TIMEOUT = 30 * 1000;
    private const uint ROOT = 100;

    private static readonly OcaMethodID GetActionObjectsRecursive = new OcaMethodID(3, 6);

    private static readonly ushort[] Block = { 1, 1, 3 };
    private static readonly ushort[] Gain = { 1, 1, 1, 5 };

    private static OcaObjectIdentification Identification(uint ono, ushort[] classID)
    {
        return new OcaObjectIdentification(ono, new OcaClassIdentification(classID, 1));
    }

    private static Parameters Encode<T>(T[] values, OCP1.EncodeFunc<T> encode, OCP1.EncodedLengthFunc<T> length)
    {
        byte[] data = new byte[OCP1.EncodedLengthArray(values, length)];
        OCP1.EncodeArray(data, 0, values, encode);
        return new Parameters(1, data);
    }

    // members: object number, class ID, container
    private static async Task<ObjectTree> FetchTree(FakeDevice fake, params (uint, ushort[], uint)[] members)
    {
        var result = members.Select(m => new OcaBlockMember(Identification(m.Item1, m.Item2), m.Item3)).ToArray();

        fake.GetResult = command =>
            command.target == ROOT && command.method.Equals(GetActionObjectsRecursive)
                ? Encode(result, OcaBlockMember.OCP1Encoder, OcaBlockMember.OCP1EncodedLength)
                : null;

        return await fake.Controller.GetAllObjects();
    }

    private static ObjectTree Child(ObjectTree node, uint ono)
    {
        return Assert.Single(node.Children, child => child.Item.GetObjectNumber() == ono);
    }

    private static void CheckNestedTree(ObjectTree root)
    {
        Assert.Equal(new uint[] { 5000, 5002 }, root.Children.Select(c => c.Item.GetObjectNumber()).OrderBy(n => n));

        ObjectTree block = Child(root, 5000);
        ObjectTree inner = Child(block, 5003);
        ObjectTree gain = Child(inner, 5001);

        Assert.IsType<OcaBlock>(block.Item);
        Assert.IsType<OcaGain>(gain.Item);
        Assert.Same(root, block.Parent);
        Assert.Same(block, inner.Parent);
        Assert.Same(inner, gain.Parent);
        Assert.False(gain.HasChildren());
        // The enumeration does not contain the root itself.
        Assert.Equal(4, root.Count());
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task NestedBlocks()
    {
        using var fake = await FakeDevice.Create();

        CheckNestedTree(await FetchTree(fake,
            (5000, Block, ROOT), (5003, Block, 5000), (5001, Gain, 5003), (5002, Gain, ROOT)));
        Assert.True(fake.Controller.supports_get_members_recursive);
    }

    // This is the case reported in the issue.
    [Fact(Timeout = TIMEOUT)]
    public async Task ChildrenBeforeTheirBlock()
    {
        using var fake = await FakeDevice.Create();

        CheckNestedTree(await FetchTree(fake,
            (5001, Gain, 5003), (5002, Gain, ROOT), (5003, Block, 5000), (5000, Block, ROOT)));
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task UnknownClassesAreSkipped()
    {
        using var fake = await FakeDevice.Create();

        ObjectTree root = await FetchTree(fake, (5000, new ushort[] { 2, 1 }, ROOT), (5001, Gain, ROOT));

        Assert.Equal(5001u, Assert.Single(root.Children).Item.GetObjectNumber());
    }

    // This is a bug in the device.
    [Fact(Timeout = TIMEOUT)]
    public async Task UnknownContainerFails()
    {
        using var fake = await FakeDevice.Create();

        await Assert.ThrowsAsync<ProtocolError>(() => FetchTree(fake, (5000, Gain, 7777), (5001, Gain, ROOT)));
    }
}
