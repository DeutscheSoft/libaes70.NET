using System.Collections.Concurrent;
using DeusO.AES70;
using DeusO.AES70.Controller;
using Xunit;

/// <summary>
/// Tests for EV2 subscriptions and the fallback to EV1.
/// </summary>
public class SubscriptionTests
{
    private const int TIMEOUT = 30 * 1000;

    private static readonly OcaEvent Event1 = new OcaEvent(4096, new OcaEventID(1, 1));
    private static readonly OcaEvent Event2 = new OcaEvent(4097, new OcaEventID(1, 1));

    private static readonly EventHandler<Parameters> Ignore = (sender, p) => { };

    private static OcaStatus WithoutEV2(OcaMethodID method)
    {
        return method.Equals(FakeDevice.AddSubscription2) ? OcaStatus.NotImplemented : OcaStatus.OK;
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task UsesEV2IfSupported()
    {
        using var fake = await FakeDevice.Create();
        var received = new ConcurrentQueue<Parameters>();
        EventHandler<Parameters> handler = (sender, p) => received.Enqueue(p);

        await fake.Controller.Subscribe(Event1, handler);
        Assert.True(fake.Controller.supports_ev2);

        fake.Send(new Notification2(Event2, false, new byte[] { 9 }));
        fake.Send(new Notification2(Event1, false, new byte[] { 1, 2, 3 }));
        await Wait.Until(() => received.Count > 0, "No notification received.");
        Assert.Equal(new byte[] { 1, 2, 3 }, Assert.Single(received).data);

        await fake.Controller.Unsubscribe(Event1, handler);
        Assert.Equal(new[] { FakeDevice.AddSubscription2, FakeDevice.RemoveSubscription2 }, fake.Calls);
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task FallsBackToEV1()
    {
        using var fake = await FakeDevice.Create();
        fake.GetStatus = WithoutEV2;

        // The other subscriptions have to wait for the result of the first.
        await Task.WhenAll(fake.Controller.Subscribe(Event1, Ignore), fake.Controller.Subscribe(Event2, Ignore));
        Assert.False(fake.Controller.supports_ev2);

        await fake.Controller.Unsubscribe(Event1, Ignore);
        Assert.Equal(new[] {
            FakeDevice.AddSubscription2, FakeDevice.AddSubscription, FakeDevice.AddSubscription, FakeDevice.RemoveSubscription
        }, fake.Calls);
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task FailedSubscriptionCanBeRepeated()
    {
        using var fake = await FakeDevice.Create();
        fake.GetStatus = method => OcaStatus.BadONo;

        var error = await Assert.ThrowsAsync<CommandError>(() => fake.Controller.Subscribe(Event1, Ignore));
        Assert.Equal(OcaStatus.BadONo, error.Status);
        // This does not tell us anything about EV2.
        Assert.Null(fake.Controller.supports_ev2);

        fake.GetStatus = method => OcaStatus.OK;
        await fake.Controller.Subscribe(Event1, Ignore);
        Assert.True(fake.Controller.supports_ev2);
    }

    [Theory(Timeout = TIMEOUT)]
    [InlineData(true)]
    [InlineData(false)]
    public async Task OperationsForOneEventStayInOrder(bool ev2)
    {
        using var fake = await FakeDevice.Create();
        if (!ev2) fake.GetStatus = WithoutEV2;

        await Task.WhenAll(fake.Controller.Subscribe(Event1, Ignore),
                           fake.Controller.Unsubscribe(Event1, Ignore),
                           fake.Controller.Subscribe(Event1, Ignore));

        // The last command needs to create the subscription.
        Assert.Equal(ev2
            ? new[] { FakeDevice.AddSubscription2, FakeDevice.RemoveSubscription2, FakeDevice.AddSubscription2 }
            : new[] { FakeDevice.AddSubscription2, FakeDevice.AddSubscription, FakeDevice.RemoveSubscription, FakeDevice.AddSubscription },
            fake.Calls);
    }

    // Otherwise changes which happen in between would be lost.
    [Theory(Timeout = TIMEOUT)]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PropertiesAreFetchedAfterSubscribing(bool ev2)
    {
        using var fake = await FakeDevice.Create();
        var subscribe = ev2
            ? new[] { FakeDevice.AddSubscription2 }
            : new[] { FakeDevice.AddSubscription2, FakeDevice.AddSubscription };

        fake.GetStatus = method => method.Equals(subscribe.Last()) ? OcaStatus.OK : OcaStatus.NotImplemented;

        await new OcaGain(fake.Controller, 4096).FetchProperties();

        Assert.Equal(subscribe, fake.Calls.Take(subscribe.Length));
        Assert.True(fake.Calls.Count > subscribe.Length);
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task SubscribingAfterCloseFails()
    {
        using var fake = await FakeDevice.Create();
        var gain = new OcaGain(fake.Controller, 4096);
        var errors = new ConcurrentQueue<Exception>();

        gain.AsyncError += (sender, e) => errors.Enqueue(e);
        fake.Controller.Close();

        OcaGainProperties properties = gain.CreateProperties();

        // Adding a handler must not throw, the error is reported asynchronously.
        properties.GainChanged += (sender, value) => { };
        await Wait.Until(() => errors.Count > 0, "The error was not reported.");

        await Assert.ThrowsAnyAsync<Exception>(() => gain.FetchProperties());
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task ExceptionTerminatesSubscription()
    {
        using var fake = await FakeDevice.Create();
        var errors = new ConcurrentQueue<NotificationError>();
        int count = 0;
        EventHandler<Parameters> handler = (sender, p) => count++;

        fake.Controller.OnNotificationError += (sender, e) => errors.Enqueue(e);
        await fake.Controller.Subscribe(Event1, handler);

        fake.Send(new Notification2(Event1, true, new byte[] { 2, 1, 0, 1, 42 }));
        await Wait.Until(() => errors.Count > 0, "No error received.");
        NotificationError error = Assert.Single(errors);
        Assert.Equal(Event1, error.Event);
        Assert.Equal(NotificationExceptionType.ObjectDeleted, error.Type);
        Assert.True(error.TryAgain);
        Assert.Equal(new byte[] { 42 }, error.ExceptionData);
        Assert.Equal(0, count);

        // There is nothing to remove, but it can be subscribed again.
        await fake.Controller.Unsubscribe(Event1, handler);
        await fake.Controller.Subscribe(Event1, handler);
        Assert.Equal(new[] { FakeDevice.AddSubscription2, FakeDevice.AddSubscription2 }, fake.Calls);
    }

    private static byte[] ExceptionData(NotificationExceptionType type)
    {
        return new byte[] { (byte)type, 1, 0, 0 };
    }

    [Theory(Timeout = TIMEOUT)]
    [InlineData(NotificationExceptionType.ObjectDeleted)]
    [InlineData(NotificationExceptionType.CanceledByDevice)]
    public async Task ObjectsAreNotifiedOfExceptions(NotificationExceptionType type)
    {
        using var fake = await FakeDevice.Create();
        var sensor = new OcaIdentificationSensor(fake.Controller, 4096);
        var errors = new ConcurrentQueue<NotificationError>();
        int removed = 0;
        int changes = 0;

        sensor.SubscriptionError += (sender, e) => errors.Enqueue(e);
        sensor.ObjectRemoved += (sender, e) => Interlocked.Increment(ref removed);
        sensor.OcaPropertyChanged += (sender, e) => Interlocked.Increment(ref changes);

        OcaIdentificationSensorProperties properties = await sensor.FetchProperties();
        Assert.True(properties.IsSynchronized);

        var propertyErrors = new ConcurrentQueue<NotificationError>();
        properties.SubscriptionError += (sender, e) => propertyErrors.Enqueue(e);

        // also subscribe to a second event of the same object
        sensor.Identify += (sender, e) => { };
        await Wait.Until(() => fake.Calls.Count(m => m.Equals(FakeDevice.AddSubscription2)) == 2, "Not subscribed.");

        var event2 = new OcaEvent(4096, new OcaEventID(4, 1));

        fake.Send(new Notification2(new OcaEvent(4096, new OcaEventID(1, 1)), true, ExceptionData(type)));
        fake.Send(new Notification2(event2, true, ExceptionData(type)));
        await Wait.Until(() => errors.Count == 2, "Errors were not reported.");

        Assert.Equal(type, errors.First().Type);
        Assert.Equal(event2, errors.Last().Event);
        Assert.Equal(type == NotificationExceptionType.ObjectDeleted ? 1 : 0, removed);
        Assert.False(properties.IsSynchronized);
        Assert.Single(propertyErrors);

        // Handlers have been removed, adding one subscribes asensor.
        int count = fake.Calls.Count;
        sensor.OcaPropertyChanged += (sender, e) => Interlocked.Increment(ref changes);
        await Wait.Until(() => fake.Calls.Count == count + 1, "Not subscribed asensor.");
        Assert.Equal(FakeDevice.AddSubscription2, fake.Calls.Last());
        Assert.Equal(0, changes);
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task ObjectTreeFetchesStalePropertiesAgain()
    {
        using var fake = await FakeDevice.Create();
        var node = new ObjectTree(new OcaGain(fake.Controller, 4096));

        // concurrent calls share the result
        var results = await Task.WhenAll(node.FetchProperties(), node.FetchProperties());
        Assert.Same(results[0], results[1]);
        Assert.Same(results[0], await node.FetchProperties());

        fake.Send(new Notification2(new OcaEvent(4096, new OcaEventID(1, 1)), true,
                                    ExceptionData(NotificationExceptionType.ObjectDeleted)));
        await Wait.Until(() => !results[0].IsSynchronized, "Properties are still synchronized.");

        ObjectPropertiesBase properties = await node.FetchProperties();
        Assert.NotSame(results[0], properties);
        Assert.True(properties.IsSynchronized);
    }

    [DeviceTheory]
    [InlineData(null)]
    [InlineData(false)]
    public async Task ReceivesPropertyChanges(bool? supports_ev2)
    {
        Device device = await Device.Connect(AllClassesTarget.Address, AllClassesTarget.Port);

        try
        {
            device.supports_ev2 = supports_ev2;

            var gain = await (await device.GetAllObjects()).FindObject<OcaGain>("MyActuators", "MyGain");
            var (_, min, max) = await gain.GetGain();

            await gain.SetGain(min);
            OcaGainProperties properties = await gain.FetchProperties();
            await gain.SetGain(max);
            await Wait.Until(() => properties.Gain == max, "Gain did not change.");

            // The example device supports both.
            Assert.Equal(supports_ev2 ?? true, device.supports_ev2);
        }
        finally
        {
            device.Close();
        }
    }
}
