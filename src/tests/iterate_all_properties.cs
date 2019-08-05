using DeusO.AES70;
using DeusO.AES70.Controller;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Collections.Generic;

public class IterateAllProperties : DeviceTest {

   public IterateAllProperties() : base()
   {
    repeat = 1;
    focus = true;
   }

  public override async Task Run(Device device) {
    ObjectTree tree = await device.GetAllObjects();
    List<Task> tasks = new List<Task>();
    HashSet<string> blacklist = new HashSet<string>(OcaActuator.OcaPropertyNames());

    foreach (ObjectTree t in tree) {
      tasks.Add(t.FetchProperties(blacklist));
    }

    await Task.WhenAll(tasks);
  }
}
