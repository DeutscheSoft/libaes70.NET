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
            for (int i = 0; i < argv.Length; i++)
            {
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

              RunTests.run_tests(ip, port, type);
            }
            Console.WriteLine("Hit Return to exit.");
            Console.ReadLine();
        }
    }
}
