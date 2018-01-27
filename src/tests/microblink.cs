using DeusO.AES70;
using DeusO.AES70.Controller;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

public class MicroBlink : DeviceTest {
  private static void PropertyChanged(object sender, PropertyChangedEventArgs args) {

    //Console.WriteLine("Property {1} changed to {2}", sender, args.PropertyName, sender.GetType().GetProperty(args.PropertyName).GetValue(sender, null));
  }

  private static void BitstringChanged(object sender, System.Collections.BitArray v) {
    //Console.WriteLine("Bitstring changed.");
  }

  public override async Task Run(Device device) {

    Random random = new Random();

    ObjectTree tree = await device.GetAllObjects();

    foreach (ObjectTree t in tree) {
      IRemoteObject o = t.Item;
      ObjectPropertiesBase p = await t.FetchProperties();

      if (o is OcaBitstringActuator) {
        ((OcaBitstringActuatorProperties)p).BitstringChanged += BitstringChanged;
      }
    }

    for (int i = 0; i < 20; i++) {
      foreach (ObjectTree t in tree) {
        IRemoteObject o = t.Item;
        if (o is OcaBitstringActuator) {
          bool v = random.Next() % 2 != 0;

          await ((OcaBitstringActuator)o).SetBit((ushort)(random.Next() % 6), v);
          await Task.Delay(10);
        }
      }
    }

  }
}
