using System;
using System.Net;
using DeusO.AES70;
using DeusO.AES70.Controller;
using System.Threading.Tasks;

public class DisconnectTest : DeviceTest {

  public DisconnectTest() : base() {
    repeat = 10;
  }

  public override async Task Run(Device device) {
    Task<ObjectTree> t = device.GetAllObjects();

    device.OnClose -= this.device_closed;
    device.Close();

    try {
      await t;
    } catch (Exception) {
      // good
      //Console.WriteLine("Got exception from GetAllObjects() call: {0}", e);
      return;
    }

    fail("Close exception was not returned by RPC call.");
  }
}

public class KeepaliveTest : DeviceTest {

  public override Task Run(Device device) {
    device.SetKeepaliveInterval(1000);
    return Task.Delay(6000);
  }
}
