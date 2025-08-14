using System;
using System.Net;
using DeusO.AES70;
using DeusO.AES70.Controller;
using System.Threading.Tasks;

public class DisconnectTest : DeviceTest
{

    public DisconnectTest() : base()
    {
        repeat = 10;
    }

    public override async Task Run(Device device)
    {
        Task<ObjectTree> t = device.GetAllObjects();

        device.OnClose -= this.device_closed;
        device.Close();

        try
        {
            await t;
        }
        catch (Exception)
        {
            // good
            //Console.WriteLine("Got exception from GetAllObjects() call: {0}", e);
            return;
        }

        fail("Close exception was not returned by RPC call.");
    }
}

public class KeepaliveTest : DeviceTest
{

    public override Task Run(Device device)
    {
        device.SetKeepaliveInterval(1000);
        return Task.Delay(6000);
    }
}

public class ConnectTimeout : DeviceTest
{
    public override async Task Run(IPAddress ip, int port, string type = "tcp")
    {
        for (int i = 0; i < 10; i++)
        {
            var connect_t = TCPConnection.Connect(ip, port, 1);

            try
            {
                if (await Task.WhenAny(connect_t, Task.Delay(100)) != connect_t)
                {
                    throw new Exception("Timeout did not trigger.\n");
                }
                var connection = await connect_t;

                connection.Close();

            }
            catch (TimeoutException)
            {
            }
        }
    }
}

public class ConnectFail : DeviceTest
{
    public override async Task Run(IPAddress ip, int port, string type = "tcp")
    {
        for (int i = 0; i < 10; i++)
        {

            try
            {
                var connection = await TCPConnection.Connect(ip, port + 17);

                connection.Close();
            }
            catch (Exception)
            {
            }
        }
    }
}
