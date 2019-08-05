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
            IReadOnlyList<IZeroconfHost> list = await ProbeForNetworkPrinters();

            foreach (var tmp in list)
            {
                Console.WriteLine("device: {0}", tmp.IPAddress);
                foreach (var srv in tmp.Services)
                {
                    Console.WriteLine("{0}", srv.Value.Port);
                    RunTests.run_tests(IPAddress.Parse(tmp.IPAddress), srv.Value.Port);
                }
            }
        }

        static void Main(string[] args)
        {
            TestAllDevices();
            Console.ReadLine();
        }
    }
}
