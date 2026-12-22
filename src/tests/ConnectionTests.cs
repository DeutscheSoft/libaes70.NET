using System.Net;
using System.Net.Sockets;
using DeusO.AES70;
using DeusO.AES70.Controller;
using Xunit;

/// <summary>
/// Tests for connection handling. Those which do not need a device use a local
/// socket which never responds.
/// </summary>
public class ConnectionTests
{
    private const int TIMEOUT = 60 * 1000;

    private static async Task WithSilentServer(Func<Device, TcpClient, Task> test)
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        try
        {
            Task<TcpClient> accept = listener.AcceptTcpClientAsync();
            Device device = await Device.ConnectTCP(IPAddress.Loopback, ((IPEndPoint)listener.LocalEndpoint).Port);

            using (TcpClient client = await accept)
            {
                try
                {
                    await test(device, client);
                }
                finally
                {
                    device.Close();
                }
            }
        }
        finally
        {
            listener.Stop();
        }
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task TcpConnectionRefused()
    {
        // find a port which is not in use
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();

        await Assert.ThrowsAnyAsync<Exception>(() => Device.ConnectTCP(IPAddress.Loopback, port));
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task UdpConnectWithoutResponse()
    {
        using (var socket = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)))
        {
            int port = ((IPEndPoint)socket.Client.LocalEndPoint).Port;

            await Assert.ThrowsAsync<TimeoutException>(
                () => Device.ConnectUDP(IPAddress.Loopback, port, timeout: 200));
        }
    }

    [Fact(Timeout = TIMEOUT)]
    public Task MissingKeepaliveClosesConnection()
    {
        return WithSilentServer(async (device, client) =>
        {
            var closed = new TaskCompletionSource<Exception>();

            device.OnClose += (sender, e) => closed.TrySetResult(e);
            device.SetKeepaliveInterval(100);

            Assert.IsType<TimeoutException>(await closed.Task);
        });
    }

    [Theory(Timeout = TIMEOUT)]
    [InlineData(1)]
    [InlineData(3)]
    public Task CommandsAreRetriedUntilTimeout(uint retry_limit)
    {
        return WithSilentServer(async (device, client) =>
        {
            device.EnableRetry(retry_interval: 100, command_limit: 2, retry_limit: retry_limit);

            var watch = System.Diagnostics.Stopwatch.StartNew();

            Task task = device.Root.GetRole();

            await Wait.Until(() => task.IsCompleted, "Command did not time out.");
            await Assert.ThrowsAsync<TimeoutException>(() => task);

            Assert.Equal(retry_limit, device.connection.stats.Retries);
            Assert.Equal(1, device.connection.stats.Timeouts);
            // one initial attempt and all retries
            Assert.True(watch.ElapsedMilliseconds >= 100 * (retry_limit + 1), $"Timeout after {watch.ElapsedMilliseconds} ms.");
        });
    }

    [Fact(Timeout = TIMEOUT)]
    public Task CloseRejectsPendingAndQueuedCommands()
    {
        return WithSilentServer(async (device, client) =>
        {
            device.EnableRetry(retry_interval: 30 * 1000, command_limit: 2);

            Task[] tasks = Enumerable.Range(0, 6).Select(i => (Task)device.Root.GetRole()).ToArray();

            Assert.Equal(2, device.PendingCommands);
            Assert.Equal(4, device.QueuedCommands);

            client.Close();

            await Wait.Until(() => tasks.All(task => task.IsFaulted), "Not all commands were rejected.");

            Assert.Equal(0, device.PendingCommands);
            Assert.Equal(0, device.QueuedCommands);
        });
    }

    [Theory(Timeout = TIMEOUT)]
    [InlineData(true)]
    [InlineData(false)]
    public Task CommandsAfterCloseFail(bool closed_by_device)
    {
        return WithSilentServer(async (device, client) =>
        {
            Task pending = device.Root.GetRole();

            if (closed_by_device)
                client.Close();
            else
                device.Close();

            // Pending commands are rejected at the end of the close handling.
            await Wait.Until(() => pending.IsFaulted, "Pending command was not rejected.");

            Task task = device.Root.GetRole();

            await Wait.Until(() => task.IsCompleted, "Command did not complete.");
            Assert.True(task.IsFaulted);
            Assert.Equal(0, device.PendingCommands);
        });
    }

    private static async Task CheckKeepalive(Device device)
    {
        bool closed = false;

        device.OnClose += (sender, e) => closed = true;

        try
        {
            device.SetKeepaliveInterval(1000);
            // The connection would be closed after three intervals.
            await Task.Delay(4000);

            Assert.False(closed);
            Assert.InRange(device.connection.GetRxIdleTime(), 0, 2000);
            Assert.InRange(device.connection.GetTxIdleTime(), 0, 2000);
        }
        finally
        {
            device.Close();
        }
    }

    [DeviceFact]
    public async Task TcpKeepalive()
    {
        await CheckKeepalive(await Device.ConnectTCP(AllClassesTarget.Address, AllClassesTarget.Port));
    }

    [DeviceFact]
    public async Task UdpKeepalive()
    {
        await CheckKeepalive(await Device.ConnectUDP(AllClassesTarget.Address, AllClassesTarget.Port));
    }

    // Commands must not time out only because they are waiting to be sent.
    [DeviceFact]
    public async Task UdpOverload()
    {
        Device device = await Device.ConnectUDP(AllClassesTarget.Address, AllClassesTarget.Port, delay: 100);

        try
        {
            device.EnableRetry(retry_interval: 200, retry_limit: 3);

            await Task.WhenAll(Enumerable.Range(0, 500).Select(i => device.Root.GetRole()));
        }
        finally
        {
            device.Close();
        }
    }
}
