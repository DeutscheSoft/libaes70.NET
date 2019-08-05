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

            for (int i = 0; i < argv.Length; i++)
            {
              if (argv[i] == "-p")
              {
                parallel = true;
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
              else
              {
                type = tmp[0];
                ip = IPAddress.Parse(tmp[1]);
                port = int.Parse(tmp[2]);
              }

              targets.Add(Tuple.Create(ip, port, type));
            }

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

            Console.WriteLine("Hit Return to exit.");
            Console.ReadLine();
        }
    }
}
