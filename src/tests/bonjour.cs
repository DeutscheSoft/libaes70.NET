using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Zeroconf;


namespace BonjourTest
{
    public static class Program
    {
        public static async Task<IReadOnlyList<IZeroconfHost>> ProbeForNetworkPrinters()
        {
            IReadOnlyList<IZeroconfHost> results = await
            ZeroconfResolver.ResolveAsync("_oca._tcp.local.");
            return results;
        }

        public static async Task TestAllDevices()
        {
            var targets = new List<Tuple<IPAddress, int, string>>();
            IReadOnlyList<IZeroconfHost> list = await ProbeForNetworkPrinters();

            Console.WriteLine("Found {0} devices.", list.Count);

            foreach (var tmp in list)
            {
                Console.WriteLine("device: {0}", tmp.IPAddress);
                foreach (var srv in tmp.Services)
                {
                    Console.WriteLine("{0}", srv.Value.Port);
                    targets.Add(Tuple.Create(IPAddress.Parse(tmp.IPAddress), srv.Value.Port, "tcp"));
                }
            }

            foreach (var t in targets)
            {
                RunTests.run_tests(t).Wait();
            }
        }

        static void Main(string[] args)
        {
            TestAllDevices().Wait();
            Console.WriteLine("Done.");
            Console.ReadLine();
        }
    }
}
