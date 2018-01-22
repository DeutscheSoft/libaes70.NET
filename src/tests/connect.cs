using DeusO.AES70;
using DeusO.AES70.Controller;
using System.Net;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using System.Reflection;

public class DeviceTest {
  public int timeout = 1000;
  public int _fail = 0;
  public int _ok = 0;

  public int repeat = 2;

  public DeviceTest() { }

  public virtual async Task Run(IPAddress ip, int port) {
    Device device = null;

    try {
      device = await Device.Connect(ip, port);
      await Run(device);
    } catch (Exception e) {
      fail(String.Format("Test failed: {0}", e));
    } finally {
      if (device != null)
        device.Close();
    }
  }

  public virtual Task Run(Device device) {
    return Task.Delay(10);
  }

  protected virtual void fail(string reason) {
    throw new Exception(String.Format("Test {0} failed: {1}.", reason));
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
