using DeusO.AES70;
using DeusO.AES70.Controller;
using System.Net;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Reflection;

public class DeviceTest
{
    public int _fail = 0;
    public int _ok = 0;

    public int repeat = 1;
    public bool focus = false;

    public ConnectionStatistics stats = new ConnectionStatistics();

    public DeviceTest()
    {
    }

    public virtual Task GetTimeout()
    {
        return Task.Delay(60 * 1000);
    }

    TaskCompletionSource<bool> Closed = null;

    protected void device_closed(object sender, Exception e)
    {
        Closed.SetResult(true);
        Closed = null;
    }

    public virtual async Task Run(IPAddress ip, int port, string type = "tcp")
    {
        Device device = null;
        bool enable_retry = false;

        try
        {
            Task<Device> connect_t;

            if (type == "tcp")
            {
                connect_t = Device.Connect(ip, port);
            }
            else if (type == "udp")
            {
                // use a default packet delay of 10 ms
                connect_t = Device.ConnectUDP(ip, port, 10);
                enable_retry = true;
            }
            else
            {
                fail("Unknown type.");
                return;
            }

            if (await Task.WhenAny(connect_t, Task.Delay(2000)) != connect_t)
            {
                throw new Exception("Failed to connect.");
            }

            try
            {
                device = await connect_t;
            }
            catch (TimeoutException)
            {
                throw new Exception("Failed to connect.");
            }

            Closed = new TaskCompletionSource<bool>();

            Task run_t = Run(device);
            Task closed_t = Closed.Task;
            Task timeout_t = GetTimeout();

            if (enable_retry)
            {
                device.EnableRetry();
            }

            device.OnClose += this.device_closed;

            await Task.WhenAny(run_t, closed_t, timeout_t);

            stats.Add(device.connection.stats);

            // wait a bit more. maybe something needs to finish.
            await Task.Delay(100);
            device.OnClose -= this.device_closed;

            if (!run_t.IsCompleted)
            {
                if (timeout_t.IsCompleted)
                {
                    fail("Timeout.");
                }

                if (closed_t.IsCompleted)
                {
                    fail("Closed by peer.");
                }

            }
            if (run_t.Exception != null)
                throw run_t.Exception;
        }
        catch (Exception e)
        {
            Console.WriteLine("Test failed: {0}", e);
        }
        finally
        {
            if (device != null)
                device.Close();
        }
    }

    public virtual Task Run(Device device)
    {
        return Task.Delay(10);
    }

    protected virtual void fail(string reason)
    {
        throw new Exception(String.Format("Test {0} failed: {1}.", this, reason));
    }
}

public static class RunTests
{

    private static IEnumerable<Type> FindAllTests()
    {
        Type TestType = typeof(DeviceTest);
        Assembly assembly = Assembly.GetExecutingAssembly();
        Type[] types = assembly.GetTypes();

        return types.Where(t => t.IsSubclassOf(TestType));
    }

    private static async Task run_test(DeviceTest test, IPAddress ip, int port, string type)
    {
        int repeat = test.repeat;
        if (repeat <= 0) return;
        Console.Write("Running test {0} {1} times:", test, repeat);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < test.repeat; i++)
        {
            await test.Run(ip, port, type);
        }
        watch.Stop();
        Console.WriteLine(" {0} ms per run. Stats: {1}", watch.ElapsedMilliseconds / repeat,
                          test.stats.Format());
    }

    public static async Task run_tests(Tuple<IPAddress, int, string> target)
    {
        IPAddress ip = target.Item1;
        int port = target.Item2;
        string type = target.Item3;
        Console.WriteLine("Testing against device {0} : {1} ({2})", ip, port, type);

        List<DeviceTest> tests = new List<DeviceTest>();
        List<DeviceTest> focussed = new List<DeviceTest>();

        foreach (Type Test in FindAllTests())
        {
            DeviceTest test = (DeviceTest)System.Activator.CreateInstance(Test);
            tests.Add(test);

            if (test.focus)
                focussed.Add(test);
        }

        if (focussed.Count > 0)
        {
            Console.WriteLine("Running only focussed tests.");
            tests = focussed;
        }

        foreach (DeviceTest test in tests)
        {
            await run_test(test, ip, port, type);
        }
    }

}
