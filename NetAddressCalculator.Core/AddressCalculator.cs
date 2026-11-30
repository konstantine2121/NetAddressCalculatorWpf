using System.Net;

namespace NetAddressCalculator.Core
{
    public class IPv4Calculator
    {
        public static bool TryCalcualteNetworkAddress(string ipAddress, uint prefixLenght, out IPAddress networkAddress)
        {       
            if (IPAddress.TryParse(ipAddress, out var address))
            {
                var addressBytes = address.GetAddressBytes();
                
                var netmask = GenerateNetmask(prefixLenght);
                var netmaskBytes = netmask.ToByteArray();

                networkAddress = new IPAddress(
                    new byte[] {
                        (byte)(addressBytes[0] & netmaskBytes[0]),
                        (byte)(addressBytes[1] & netmaskBytes[1]),
                        (byte)(addressBytes[2] & netmaskBytes[2]),
                        (byte)(addressBytes[3] & netmaskBytes[3])
                    });

                return true;
            }

            networkAddress = IPAddress.None;
            return false;
        }

        public static uint GenerateNetmask(uint lenght)
        {
            const int bit = 1;
            const int maskLenght = 32;


            uint mask = 0;

            for (int i = 0; i < lenght; i++)
            {
                int leftOffset = (maskLenght - i - 1);
                mask = mask + (uint)(bit << leftOffset);
            }

            return mask;
        }
    }
}
