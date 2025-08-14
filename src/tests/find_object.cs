using DeusO.AES70;
using DeusO.AES70.Controller;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Collections.Generic;

public class FindObject : DeviceTest
{

    public FindObject() : base()
    {
        repeat = 1;
    }

    private async Task compare_size(ObjectTree tree, Dictionary<string, ObjectTree> map)
    {
        var my_map = await tree.FetchRoleMap();

        if (my_map.Count != map.Count)
        {
            fail("Mismatch in maps.");
        }
    }

    public override async Task Run(Device device)
    {
        ObjectTree tree2 = await device.GetAllObjects();
        ObjectTree tree = await device.GetAllObjects();

        var map = await tree.FetchRoleMap();

        List<Task> tasks = new List<Task>();

        for (int i = 0; i < 100; i++)
            tasks.Add(compare_size(tree2, map));

        await Task.WhenAll(tasks);
    }
}
