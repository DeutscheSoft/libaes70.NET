using DeusO.AES70;
using DeusO.AES70.Controller;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Collections.Generic;

public class IterateTree : DeviceTest
{

    public IterateTree() : base()
    {
        repeat = 1;
    }

    public override async Task Run(Device device)
    {
        ObjectTree tree = await device.GetAllObjects();

        int count = 0;

        foreach (ObjectTree t in tree)
        {
            count++;
        }
    }
}
