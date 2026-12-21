using System.Net;
using System.Net.Sockets;

/// <summary>
/// TCP proxy which forwards all data in randomly sized fragments. This tests
/// that messages are correctly reassembled.
/// </summary>
public sealed class FragmentationProxy : IDisposable
{
    private readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
    private readonly IPAddress address;
    private readonly int port;

    public IPEndPoint EndPoint
    {
        get { return (IPEndPoint)listener.LocalEndpoint; }
    }

    public FragmentationProxy(IPAddress address, int port)
    {
        this.address = address;
        this.port = port;
        listener.Start();
        _ = AcceptLoop();
    }

    private async Task AcceptLoop()
    {
        try
        {
            while (true)
                _ = Forward(await listener.AcceptTcpClientAsync());
        }
        catch (Exception)
        {
            // the listener was stopped
        }
    }

    private async Task Forward(TcpClient client)
    {
        using (client)
        using (var target = new TcpClient())
        {
            try
            {
                await target.ConnectAsync(address, port);
                client.NoDelay = true;
                target.NoDelay = true;
                await Task.WhenAny(Copy(client.GetStream(), target.GetStream()),
                                   Copy(target.GetStream(), client.GetStream()));
            }
            catch (Exception)
            {
                // both connections are closed below
            }
        }
    }

    private static async Task Copy(NetworkStream from, NetworkStream to)
    {
        byte[] buffer = new byte[2048];
        int length;

        while ((length = await from.ReadAsync(buffer, 0, buffer.Length)) > 0)
        {
            for (int pos = 0; pos < length;)
            {
                int n = Random.Shared.Next(1, length - pos + 1);
                await to.WriteAsync(buffer, pos, n);
                pos += n;
                await Task.Delay(1);
            }
        }
    }

    public void Dispose()
    {
        listener.Stop();
    }
}
