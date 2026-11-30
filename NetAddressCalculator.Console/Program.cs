using System.Linq;
using System.Net;
using NetAddressCalculator.Core;

namespace NetAddressCalculator.Consol
{
    internal class Program
    {
        const char IpPrefixSeparatorChar = '/';
        const string ExitMark = "q";


        static void Main(string[] args)
        {
            Console.WriteLine("NetAddressCalculator");
            Console.WriteLine("Print IP/Prefix as example: 10.0.0.10/8");

            while (true)
            {
                Console.Write("Print IP/Prefix (" + ExitMark + " - for exit): ");
                var input =  Console.ReadLine().Trim().ToLower();
                if (input == ExitMark)
                {
                    Environment.Exit(0);
                }

                if (ValidateNumberOfArgs(input, out var lineArgs) &&
                    ValidateIp(lineArgs[0]) &&
                    ValidatePrefix(lineArgs[1]))
                {
                    if (IPv4Calculator.TryCalcualteNetworkAddress(lineArgs[0], uint.Parse(lineArgs[1]), out var address))
                    {
                        Console.WriteLine("Network address: "+address);
                    }
                    else
                    {
                        Console.WriteLine("Calculating error.");
                    }
                }

            }

            var ok1  = IPv4Calculator.TryCalcualteNetworkAddress("55.55.55.55", 20, out var v1);
            var ok2  = IPv4Calculator.TryCalcualteNetworkAddress("173.16.10.10", 12, out var v2);
            var ok3  = IPv4Calculator.TryCalcualteNetworkAddress("10.0.0.10", 8, out var v3);
            
        }

        private static bool ValidateNumberOfArgs(string line, out string[] lineArgs)
        {
            lineArgs = line.Split(IpPrefixSeparatorChar, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (lineArgs.Length != 2)
            {
                Console.WriteLine("Invalid line format. Expected 'IP/Prefix'.");
                return false;
            }

            return true;
        }

        private static bool ValidateIp(string ip)
        {
            if(IPAddress.TryParse(ip, out _))
            {
                return true;
            }

            Console.WriteLine("Invalid IP");

            return false;
        }

        private static bool ValidatePrefix(string prefix)
        {
            if (uint.TryParse(prefix, out var result))
            {
                if (result > 32)
                {
                    Console.WriteLine("Prefix must be less or equal 32");
                    return false;
                }

                return true;
            }

            Console.WriteLine("Invalid prefix");

            return false;
        }


        private static void TestGenerateNetmask()
        {
            uint[] arr = new uint[33];

            for (uint i = 0; i < arr.Length; i++)
            {
                arr[i] = IPv4Calculator.GenerateNetmask(i);
            }

            var masks = arr.Select(x => x.ToBinaryFormat()).ToArray();
        }
    }
}
