using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using DeusO.AES70;
using DeusO.AES70.Controller;

/// <summary>
/// Minimal device which only records commands and responds with a configurable
/// status. It is used to test behavior which depends on the device.
/// </summary>
public sealed class FakeDevice : IDisposable
{
    public static readonly OcaMethodID AddSubscription = new OcaMethodID(3, 1);
    public static readonly OcaMethodID RemoveSubscription = new OcaMethodID(3, 2);
    public static readonly OcaMethodID AddSubscription2 = new OcaMethodID(3, 8);
    public static readonly OcaMethodID RemoveSubscription2 = new OcaMethodID(3, 9);

    private readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
    private TcpClient client;

    /// <summary>All methods which have been called.</summary>
    public readonly ConcurrentQueue<OcaMethodID> Calls = new ConcurrentQueue<OcaMethodID>();

    /// <summary>
    /// Returns the response status for a method of the subscription manager.
    /// All other objects do not implement any methods.
    /// </summary>
    public Func<OcaMethodID, OcaStatus> GetStatus = method => OcaStatus.OK;

    /// <summary>
    /// Returns the encoded return values for a command, or null to use
    /// <see cref="GetStatus" /> instead.
    /// </summary>
    public Func<CommandRrq, Parameters?> GetResult = command => null;

    /// <summary>The connected controller.</summary>
    public Device Controller { get; private set; }

    public static async Task<FakeDevice> Create()
    {
        var result = new FakeDevice();
        result.listener.Start();
        Task<TcpClient> accept = result.listener.AcceptTcpClientAsync();
        result.Controller = await Device.ConnectTCP(IPAddress.Loopback, ((IPEndPoint)result.listener.LocalEndpoint).Port);
        result.client = await accept;
        _ = result.Run();
        return result;
    }

    private async Task Run()
    {
        var parser = new MessageParser();
        byte[] buffer = new byte[4096];

        try
        {
            while (true)
            {
                int length = await client.GetStream().ReadAsync(buffer);

                if (length == 0) return;

                parser.Feed(buffer, (uint)length);

                for (PDUType[] message = parser.Parse(); message != null; message = parser.Parse())
                {
                    foreach (var command in message.OfType<CommandRrq>())
                    {
                        Parameters? result = GetResult(command);

                        if (result != null)
                        {
                            Calls.Enqueue(command.method);
                            Send(new Response(command.handle, OcaStatus.OK, result.Value));
                            continue;
                        }

                        bool isSubscriptionManager = command.target == OcaManagerDefaultObjectNumbers.SubscriptionManager;
                        OcaStatus status = isSubscriptionManager ? GetStatus(command.method) : OcaStatus.NotImplemented;

                        Calls.Enqueue(command.method);
                        Send(new Response(command.handle, status, new Parameters()));
                    }
                }
            }
        }
        catch (Exception) when (!client.Connected)
        {
        }
    }

    public void Send(PDUType pdu)
    {
        byte[] data = MessageWriter.EncodeMessage(new PDUType[] { pdu });
        lock (client) client.GetStream().Write(data);
    }

    public void Dispose()
    {
        Controller.Close();
        client.Dispose();
        listener.Stop();
    }
}
