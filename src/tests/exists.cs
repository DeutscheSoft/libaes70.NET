using DeusO.AES70;
using DeusO.AES70.Controller;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

public class ObjectsExist : DeviceTest {
  private static void PropertyChanged(object sender, PropertyChangedEventArgs args) {

    //Console.WriteLine("Property {1} changed to {2}", sender, args.PropertyName, sender.GetType().GetProperty(args.PropertyName).GetValue(sender, null));
  }

  private static void BitstringChanged(object sender, System.Collections.BitArray v) {
    //Console.WriteLine("Bitstring changed.");
  }

  private static async Task PrintExists(OcaRootBase o) {
    Console.WriteLine("{0} exists? {1}", o, await o.Exists());
  }

  public override async Task Run(Device device) {
    ObjectTree tree = await device.GetAllObjects();

    foreach (ObjectTree t in tree) {
      IRemoteObject o = t.Item;

      if (o is OcaRoot) {
        if (!(await ((OcaRoot)o).Exists())) {
          fail("Exists() should return true on all objects in the device tree.\n");
        }
      }
    }

    await PrintExists(device.SecurityManager);

    await PrintExists(device.FirmwareManager);

    await PrintExists(device.SubscriptionManager);

    await PrintExists(device.PowerManager);

    await PrintExists(device.NetworkManager);
    
    await PrintExists(device.MediaClockManager);

    await PrintExists(device.LibraryManager);

    await PrintExists(device.AudioProcessingManager);

    await PrintExists(device.DeviceTimeManager);

    await PrintExists(device.TaskManager);

    await PrintExists(device.CodingManager);

    await PrintExists(device.DiagnosticManager);
  }
}
