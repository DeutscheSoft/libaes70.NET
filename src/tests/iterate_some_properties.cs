using DeusO.AES70;
using DeusO.AES70.Controller;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Collections.Generic;

public class IterateSomeProperties : DeviceTest
{

    public IterateSomeProperties() : base()
    {
        repeat = 1;
    }

    public override async Task Run(Device device)
    {
        ObjectTree tree = await device.GetAllObjects();
        List<Task> tasks = new List<Task>();
        HashSet<string> blacklist = new HashSet<string>();
        blacklist.UnionWith(OcaActuator.OcaPropertyNames());
        blacklist.UnionWith(OcaSensor.OcaPropertyNames());
        blacklist.UnionWith(OcaBlock.OcaPropertyNames());

        foreach (ObjectTree t in tree)
        {
            tasks.Add(t.FetchProperties(blacklist));
        }

        await Task.WhenAll(tasks);
    }
}
