using DeusO.AES70;
using DeusO.AES70.Controller;
using System.Net;
using System;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Collections.Generic;

public static class ConnectTest {

  static Device device;

  private static void PropertyChanged(object sender, PropertyChangedEventArgs args) {

    Console.WriteLine("Property {1} changed to {2}", sender, args.PropertyName,
                      sender.GetType().GetProperty(args.PropertyName).GetValue(sender, null));

  }

  private static void BitstringChanged(object sender, System.Collections.BitArray v) {
    Console.WriteLine("Bitstring changed.");
  }

  public static async Task run(IPAddress ip, int port) {
    Console.WriteLine("Connecting to {0} : {1}", ip, port);
    
    device = await Device.Connect(ip, port);

    Console.WriteLine("Connected: {0}", device);

    OcaObjectIdentification[] members = await device.Root.GetMembers();

    Console.WriteLine("Found {0} objects.", members.Length);

    for (int i = 0; i < members.Length; i++) {
      Console.WriteLine("Ono: {0} Id: {1} Version: {2}",
                        members[i].ONo,
                        members[i].ClassIdentification.ClassID,
                        members[i].ClassIdentification.ClassVersion);
    }

    OcaRoot[] objects = await device.Root.GetChildren();

    for (int i = 0; i < objects.Length; i++) {

      OcaRoot o = objects[i];

      Console.WriteLine("object: {0}", o);

      Console.WriteLine("Role: {0}", await o.GetRole());
    }

    for (int i = 0; i < objects.Length; i++) {
      OcaRoot o = objects[i];
      o.PropertyChanged += PropertyChanged;
      Console.WriteLine("Synchronizing {0}.", o);
      await Task.WhenAll(o.FetchAllProperties());
      Console.WriteLine("Synchronized {0}.", o);
    }

    Console.WriteLine("Doing some random stuff.");

    Random random = new Random();

    ObjectTree tree = await device.GetAllObjects();

    foreach (ObjectBase o in tree) {
      if (o is OcaBitstringActuator) {
        ((OcaBitstringActuator)o).BitstringChanged += BitstringChanged;
      }
    }

    while (true) {
      foreach (ObjectBase o in tree) {
        if (o is OcaBitstringActuator) {
          bool v = random.Next() % 2 != 0;
          Console.WriteLine("Setting to {0}", v);

          await ((OcaBitstringActuator)o).SetBit((ushort)(random.Next() % 6), v);
          Console.WriteLine("Done");
          await Task.Delay(10);
        }
      }
    }
  }

  public static void Main(string[] argv) {
    IPAddress ip = IPAddress.Parse(argv[0]);
    int port = int.Parse(argv[1]);

    run(ip, port).Wait();
  }
}
