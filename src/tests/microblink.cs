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
    Console.WriteLine("Microblink started.");
    OcaObjectIdentification[] members = await device.Root.GetMembers();

    //Console.WriteLine("Found {0} objects.", members.Length);

    for (int i = 0; i < members.Length; i++) {
      /*
      Console.WriteLine("Ono: {0} Id: {1} Version: {2}",
                        members[i].ONo,
                        members[i].ClassIdentification.ClassID,
                        members[i].ClassIdentification.ClassVersion);
                        */
    }

    OcaRoot[] objects = await device.Root.GetChildren();

    for (int i = 0; i < objects.Length; i++) {

      OcaRoot o = objects[i];

      //Console.WriteLine("object: {0}", o);

      string role = await o.GetRole();
      //Console.WriteLine("Role: {0}", role);
    }

    for (int i = 0; i < objects.Length; i++) {
      OcaRoot o = objects[i];
      o.PropertyChanged += PropertyChanged;
      //Console.WriteLine("Synchronizing {0}.", o);
      await Task.WhenAll(o.FetchAllProperties());
      //Console.WriteLine("Synchronized {0}.", o);
    }

    //Console.WriteLine("Doing some random stuff.");

    Random random = new Random();

    ObjectTree tree = await device.GetAllObjects();

    foreach (ObjectBase o in tree) {
      if (o is OcaBitstringActuator) {
        ((OcaBitstringActuator)o).BitstringChanged += BitstringChanged;
      }
    }

    for (int i = 0; i < 20; i++) {
      foreach (ObjectBase o in tree) {
        if (o is OcaBitstringActuator) {
          bool v = random.Next() % 2 != 0;

          await ((OcaBitstringActuator)o).SetBit((ushort)(random.Next() % 6), v);
          await Task.Delay(10);
        }
      }
    }

    Console.WriteLine("Microblink is over.");
  }
}
