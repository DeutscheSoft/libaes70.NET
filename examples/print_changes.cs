using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DeusO.AES70.Controller;

namespace PrintChanges
{
    class Session
    {
        TaskCompletionSource<bool> Closed = new TaskCompletionSource<bool>();

        protected void device_closed(object sender, Exception e) {
            Console.WriteLine("Connection closed by peer.");
            Closed.SetResult(true);
            Closed = null;
        }

        protected void property_changed(object sender, PropertyChangedEventArgs args)
        {
            String name = args.PropertyName;

            if (name != null)
            {
                System.Reflection.PropertyInfo property = sender.GetType().GetProperty(name);
                Console.WriteLine("Property {0} changed to {1}.",
                                  args.PropertyName, property.GetValue(sender, null));
            }
        }

        public async Task Run(IPAddress ip, int port)
        {
            Device device = await Device.Connect(ip, port);

            device.SetKeepaliveInterval(1000);

            device.OnClose += this.device_closed;

            ObjectTree tree = await device.GetAllObjects();

            foreach (ObjectTree t in tree)
            {
                IRemoteObject o = t.Item;
                ObjectPropertiesBase p = await t.FetchProperties();
                Dictionary<string,object> properties = p.GetAllOcaPropertyValues();

                foreach (KeyValuePair<string,object> entry in properties)
                {
                    bool exists = await o.PropertyExists(entry.Key);
                    if (exists)
                        Console.WriteLine("\tProperty {0} : {1}", entry.Key, entry.Value);
                }

                p.PropertyChanged += property_changed;
            }

            await Closed.Task;
        }
    }

    class Program
    {

        public static void Main(string[] argv)
        {
            if (argv.Length < 2)
            {
                Console.WriteLine("Usage: ./print_changes.exe <IP> <PORT>");
                return;
            }

            IPAddress ip = IPAddress.Parse(argv[0]);
            int port = int.Parse(argv[1]);

            Session session = new Session();

            session.Run(ip, port).Wait();
        }
    }
}
