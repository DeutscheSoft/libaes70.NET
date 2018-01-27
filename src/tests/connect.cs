using DeusO.AES70.Controller;
using System.Net;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Reflection;

public class DeviceTest {
  public int _fail = 0;
  public int _ok = 0;

  public int repeat = 2;

  public DeviceTest() { }

  public virtual Task GetTimeout() {
    return Task.Delay(20000);
  }

  TaskCompletionSource<bool> Closed = null;

  protected void device_closed(object sender, Exception e) {
    Closed.SetResult(true);
    Closed = null;
  }

  public virtual async Task Run(IPAddress ip, int port) {
    Device device = null;

    try {
      Task<Device> connect_t = Device.Connect(ip, port);

      await Task.WhenAny(connect_t, Task.Delay(2000));

      if (!connect_t.IsCompleted) {
        fail("Could not connect.");
      }

      device = connect_t.Result;

      Closed = new TaskCompletionSource<bool>();

      device.OnClose += this.device_closed;

      Task run_t = Run(device);
      Task closed_t = Closed.Task;
      Task timeout_t = GetTimeout();

      await Task.WhenAny(run_t, closed_t, timeout_t);

      // wait a bit more. maybe something needs to finish.
      await Task.Delay(100);
      device.OnClose -= this.device_closed;

      if (!run_t.IsCompleted) {
        if (timeout_t.IsCompleted) {
          fail("Timeout.");
        }

        if (closed_t.IsCompleted) {
          fail("Closed by peer.");
        }
      }
    } catch (Exception e) {
      Console.WriteLine("Test failed: {0}", e);
    } finally {
      if (device != null)
        device.Close();
    }
  }

  public virtual Task Run(Device device) {
    return Task.Delay(10);
  }

  protected virtual void fail(string reason) {
    throw new Exception(String.Format("Test {0} failed: {1}.", this, reason));
  }
}

public static class RunTests {

  private static IEnumerable<Type> FindAllTests() {
    Type TestType = typeof(DeviceTest);
    Assembly assembly = Assembly.GetExecutingAssembly();
    Type[] types = assembly.GetTypes();

    return types.Where(t => t.IsSubclassOf(TestType));
  }

  private static void run_test(DeviceTest test, IPAddress ip, int port) {
    Console.WriteLine("Running test {0}.", test);
    for (int i = 0; i < test.repeat; i++) {
      test.Run(ip, port).Wait();
    }
    Console.WriteLine("Test {0} done.", test);
  }

  public static void run_tests(IPAddress ip, int port) {
    Console.WriteLine("Testing against device {0} : {1}", ip, port);

    run_test(new DeviceTest(), ip, port);

    foreach (Type Test in FindAllTests()) {
      DeviceTest test = (DeviceTest)System.Activator.CreateInstance(Test);
      run_test(test, ip, port);
    }
  }

  public static void Main(string[] argv) {
    IPAddress ip = IPAddress.Parse(argv[0]);
    int port = int.Parse(argv[1]);

    run_tests(ip, port);
  }
}
