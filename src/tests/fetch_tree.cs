using DeusO.AES70;
using DeusO.AES70.Controller;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Collections.Generic;

public class FetchTree : DeviceTest
{

    public FetchTree() : base()
    {
        repeat = 1;
    }

    public override async Task Run(Device device)
    {
        await device.GetAllObjects();
    }
}
