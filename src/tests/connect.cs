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
            IPAddress ip = IPAddress.Parse(argv[0]);
            int port = int.Parse(argv[1]);

            RunTests.run_tests(ip, port);
        }
    }
}
