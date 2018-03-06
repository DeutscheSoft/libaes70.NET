using DeusO.AES70;
using DeusO.AES70.Controller;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Collections.Generic;

public class PrintTree2 : DeviceTest {
  private static void PropertyChanged(object sender, PropertyChangedEventArgs args) {

    //Console.WriteLine("Property {1} changed to {2}", sender, args.PropertyName, sender.GetType().GetProperty(args.PropertyName).GetValue(sender, null));
  }

  private static void BitstringChanged(object sender, System.Collections.BitArray v) {
    //Console.WriteLine("Bitstring changed.");
  }

  public override async Task Run(Device device) {
    ObjectTree tree = await device.GetAllObjects();

    foreach (ObjectTree t in tree) {
      IRemoteObject o = t.Item;
      ObjectPropertiesBase p = await t.FetchProperties();
      Dictionary<string,object> properties = p.GetAllOcaPropertyValues();

      //Console.WriteLine("Object {0}({1}) has {2} properties", o, o.GetObjectNumber(), properties.Count);

      foreach (KeyValuePair<string,object> entry in properties) {
        bool exists = await o.PropertyExists(entry.Key);

        if (entry.Value != null) {
          if (!exists)
            fail(String.Format("Could fetch property {0} in {1} ({2}, but PropertyExists returned false.",
                               entry.Key, o, entry.Value));
        } else {
          if (exists)
            fail(String.Format("Could not fetch property {0} in {1}, but PropertyExists returned true.",
                               entry.Key, o));
        }
        Console.WriteLine("\tProperty {0} : {1}", entry.Key, entry.Value);
      }
    }
  }
}
