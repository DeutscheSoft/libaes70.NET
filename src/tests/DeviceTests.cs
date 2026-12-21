using System.Net;
using System.Reflection;
using DeusO.AES70;
using DeusO.AES70.Controller;
using Xunit;

/// <summary>
/// Generic tests which iterate over all objects in the device. They run once
/// for each type of connection.
/// </summary>
public abstract class DeviceTests : IAsyncLifetime
{
    protected Device device;
    private ObjectTree tree;

    protected abstract Task<Device> Connect();

    public virtual async Task InitializeAsync()
    {
        if (!AllClassesTarget.IsAvailable) return;
        device = await Connect();
        tree = await device.GetAllObjects();
        Assert.True(tree.HasChildren(), "The device contains no objects.");
    }

    public virtual Task DisposeAsync()
    {
        if (device != null) device.Close();
        return Task.CompletedTask;
    }

    // Calls the check for all objects in parallel, except for the root block.
    private async Task ForEachObject(Func<OcaRootBase, ObjectTree, Task> check)
    {
        await Task.WhenAll(tree.Where(node => node.Parent != null)
                               .Select(node => check((OcaRootBase)node.Item, node)));
    }

    private static async Task<object> Call(object o, string method, params object[] args)
    {
        var task = (Task)o.GetType().GetMethod(method).Invoke(o, args);
        await task;
        return task.GetType().GetProperty("Result").GetValue(task);
    }

    [DeviceFact]
    public async Task ObjectsAreConsistent()
    {
        await ForEachObject(async (o, node) =>
        {
            Assert.True(o.ObjectNumber >= 4096, $"{o} has reserved object number {o.ObjectNumber}.");
            Assert.True(await o.Exists());
            Assert.Equal(node.Parent.Item.GetObjectNumber(), await Call(o, "GetOwner"));

            var expected = (ushort[])o.GetType()
                .GetField("ClassID", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                .GetValue(null);
            ushort[] actual = (await o.GetClassIdentification()).ClassID;

            // The device may implement a sub-class.
            Assert.Equal(expected, actual.Take(expected.Length));
        });
    }

    [DeviceFact]
    public async Task RoleMapContainsAllObjects()
    {
        foreach (ObjectTree block in tree.Where(node => node.HasChildren()))
        {
            Dictionary<string, ObjectTree> map = await block.FetchRoleMap();

            Assert.Equal(block.Children.Count, map.Count);

            foreach (var entry in map)
            {
                Assert.NotEmpty(entry.Key);
                Assert.Equal(entry.Key, await ((OcaRootBase)entry.Value.Item).GetRole());
            }
        }
    }

    [DeviceFact]
    public async Task PropertyExistsMatchesFetchedProperties()
    {
        await ForEachObject(async (o, node) =>
        {
            ObjectPropertiesBase properties = await node.FetchProperties();

            foreach (var entry in properties.GetAllOcaPropertyValues())
            {
                bool exists = await o.PropertyExists(entry.Key);

                Assert.True(exists == (entry.Value != null),
                            $"{o}.{entry.Key} is '{entry.Value}' but PropertyExists() returned {exists}.");
            }
        });
    }

    // Sets every property which has a minimum and maximum to both limits and
    // checks that the new value is received as a property change.
    [DeviceFact]
    public async Task PropertyChanges()
    {
        int count = 0;

        await ForEachObject(async (o, node) =>
        {
            ObjectPropertiesBase properties = await node.FetchProperties();

            foreach (string name in o.GetAllOcaPropertyNames())
            {
                MethodInfo getter = o.GetType().GetMethod("Get" + name);
                MethodInfo setter = o.GetType().GetMethod("Set" + name);

                if (getter == null || setter == null || getter.GetParameters().Length > 0) continue;

                // Task<Arguments<T, T, T>> containing the value, minimum and maximum
                Type result = getter.ReturnType.GetGenericArguments()[0];

                if (!result.IsGenericType || result.GetGenericTypeDefinition() != typeof(Arguments<,,>)) continue;
                if (result.GetGenericArguments().Distinct().Count() != 1) continue;
                if (setter.GetParameters().Length != 1) continue;

                PropertyInfo property = properties.GetType().GetProperty(name);

                // not implemented by the device
                if (property.GetValue(properties) == null) continue;

                object current = await Call(o, getter.Name);
                object value = result.GetProperty("Item1").GetValue(current);
                object min = result.GetProperty("Item2").GetValue(current);
                object max = result.GetProperty("Item3").GetValue(current);

                Assert.NotEqual(min, max);

                foreach (object target in new object[] { min, max, value })
                {
                    await (Task)setter.Invoke(o, new object[] { target });

                    Assert.Equal(target, result.GetProperty("Item1").GetValue(await Call(o, getter.Name)));
                    await Wait.Until(() => target.Equals(property.GetValue(properties)),
                                     $"{o}.{name} did not change to {target}.");
                }

                Interlocked.Increment(ref count);
            }
        });

        Assert.True(count > 0, "The device has no properties with limits.");
    }
}

public class TcpDeviceTests : DeviceTests
{
    protected override Task<Device> Connect()
    {
        return Device.ConnectTCP(AllClassesTarget.Address, AllClassesTarget.Port);
    }
}

public class FragmentedTcpDeviceTests : DeviceTests
{
    private FragmentationProxy proxy;

    public override Task InitializeAsync()
    {
        if (AllClassesTarget.IsAvailable)
            proxy = new FragmentationProxy(AllClassesTarget.Address, AllClassesTarget.Port);
        return base.InitializeAsync();
    }

    public override async Task DisposeAsync()
    {
        await base.DisposeAsync();
        if (proxy != null) proxy.Dispose();
    }

    protected override Task<Device> Connect()
    {
        return Device.ConnectTCP(proxy.EndPoint.Address, proxy.EndPoint.Port);
    }
}

public class UdpDeviceTests : DeviceTests
{
    protected override async Task<Device> Connect()
    {
        Device device = await Device.ConnectUDP(AllClassesTarget.Address, AllClassesTarget.Port);
        device.EnableRetry();
        return device;
    }
}
