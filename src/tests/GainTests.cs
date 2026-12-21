using System.Collections.Concurrent;
using DeusO.AES70;
using DeusO.AES70.Controller;
using Xunit;

/// <summary>
/// Tests for properties, events and errors using one OcaGain object.
/// </summary>
public class GainTests : IAsyncLifetime
{
    private Device device;
    private OcaGain gain;

    public async Task InitializeAsync()
    {
        if (!AllClassesTarget.IsAvailable) return;
        device = await Device.Connect(AllClassesTarget.Address, AllClassesTarget.Port);
        gain = await (await device.GetAllObjects()).FindObject<OcaGain>("MyActuators", "MyGain");
        Assert.NotNull(gain);
    }

    public Task DisposeAsync()
    {
        if (device != null) device.Close();
        return Task.CompletedTask;
    }

    [DeviceFact]
    public async Task PropertiesFollowRemoteValue()
    {
        var (_, min, max) = await gain.GetGain();

        await gain.SetGain(min);

        OcaGainProperties properties = await gain.FetchProperties();

        Assert.Equal(min, properties.Gain);
        Assert.Equal(min, properties.MinGain);
        Assert.Equal(max, properties.MaxGain);

        await gain.SetGain(max);
        await Wait.Until(() => properties.Gain == max, "Gain did not change.");
    }

    [DeviceFact]
    public async Task PropertySetterChangesRemoteValue()
    {
        var (_, min, max) = await gain.GetGain();

        await gain.SetGain(min);

        OcaGainProperties properties = await gain.FetchProperties();

        properties.Gain = max;
        await Wait.Until(() => properties.Gain == max, "Gain did not change.");
        Assert.Equal(max, (await gain.GetGain()).Item1);
    }

    [DeviceFact]
    public async Task UnsubscribedHandlerIsNotCalled()
    {
        var (_, min, max) = await gain.GetGain();

        await gain.SetGain(min);

        OcaGainProperties properties = await gain.FetchProperties();
        var first = new ConcurrentQueue<float>();
        var second = new ConcurrentQueue<float>();
        EventHandler<float> handler = (sender, value) => first.Enqueue(value);

        properties.GainChanged += handler;
        properties.GainChanged += (sender, value) => second.Enqueue(value);

        await gain.SetGain(max);
        await Wait.Until(() => second.Contains(max), "No event received.");
        Assert.Equal(new[] { max }, first);

        properties.GainChanged -= handler;

        await gain.SetGain(min);
        await Wait.Until(() => second.Contains(min), "No event received.");
        Assert.Equal(new[] { max }, first);
    }

    [DeviceFact]
    public async Task FetchPropertiesFailsOnClose()
    {
        Task task = gain.FetchProperties();

        device.Close();

        await Assert.ThrowsAnyAsync<Exception>(() => task);
    }

    [DeviceFact]
    public async Task UnknownObject()
    {
        var unknown = new OcaGain(device, 123456);
        var error = await Assert.ThrowsAsync<CommandError>(() => unknown.GetGain());

        Assert.Equal(OcaStatus.BadONo, error.Status);
        Assert.False(await unknown.Exists());
    }
}
