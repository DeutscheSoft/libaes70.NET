using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConnectTest
{
    class Program
    {
        public static void Main(string[] argv)
        {
            var targets = new List<Tuple<IPAddress, int, string>>();
            bool parallel = false;
            bool keep_running = false;

            for (int i = 0; i < argv.Length; i++)
            {
                if (argv[i] == "-p")
                {
                    parallel = true;
                    continue;
                }

                if (argv[i] == "--keep-running")
                {
                    keep_running = true;
                    continue;
                }

                string[] tmp = argv[i].Split(':');

                IPAddress ip;
                int port;
                string type;

                if (tmp.Length == 2)
                {
                    ip = IPAddress.Parse(tmp[0]);
                    port = int.Parse(tmp[1]);
                    type = "tcp";
                }
                else if (tmp.Length == 3)
                {
                    type = tmp[0];
                    ip = IPAddress.Parse(tmp[1]);
                    port = int.Parse(tmp[2]);
                }
                else
                {
                    throw new Exception("Could not parse parameter.");
                }

                targets.Add(Tuple.Create(ip, port, type));
            }

            do
            {
                if (parallel)
                {
                    var tasks = targets.Select(t => RunTests.run_tests(t));
                    Task.WaitAll(tasks.ToArray());
                }
                else
                {
                    foreach (var t in targets)
                    {
                        RunTests.run_tests(t).Wait();
                    }
                }
            } while (keep_running);

            Console.WriteLine("Hit Return to exit.");
            Console.ReadLine();
        }
    }
}
