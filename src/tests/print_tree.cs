using DeusO.AES70;
using DeusO.AES70.Controller;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Collections.Generic;

public class PrintTree1 : DeviceTest
{

    public PrintTree1() : base()
    {
        repeat = 1;
    }

    private async Task PrintObject(ObjectTree t)
    {
        IRemoteObject o = t.Item;
        ObjectPropertiesBase p = await t.FetchProperties();
        List<string> names = o.GetAllOcaPropertyNames();

        //Console.WriteLine("Object {0}({1}) has {2} properties", o, o.GetObjectNumber(), names.Count);

        foreach (string name in names)
        {
            System.Reflection.PropertyInfo property = p.GetType().GetProperty(name);

            bool exists = await o.PropertyExists(name);

            if (property != null)
            {
                Object val = property.GetValue(p, null);
                if (val != null && !exists)
                    fail(String.Format("Could fetch property {0} in {1} ({2}, but PropertyExists returned false.",
                                       name, o, val));
                else if (val == null && exists)
                    fail(String.Format("Could not fetch property {0} in {1}, but PropertyExists returned true.",
                                       name, o));
                if (exists)
                {
                    //Console.WriteLine("\tProperty {0} : {1}", name, val);
                }
            }
            else
            {
                fail(String.Format("Could not find property {0}", name));
            }
        }
    }

    public override async Task Run(Device device)
    {
        ObjectTree tree = await device.GetAllObjects();

        List<Task> tasks = new List<Task>();

        foreach (ObjectTree t in tree)
        {
            tasks.Add(PrintObject(t));
        }

        await Task.WhenAll(tasks);
    }
}
