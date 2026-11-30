namespace NetAddressCalculator.Core
{
    public static class UintExtensions
    {
        public static string ToBinaryFormat(this uint value)
        {
            return value.ToString("b");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns>
        /// b[0]=[31-24];<br/>
        /// b[1]=[23-16];<br/>
        /// b[2]=[15-8];<br/>
        /// b[3]=[7-0];
        /// </returns>

        public static byte [] ToByteArray(this uint value)
        {
            const byte mask = byte.MaxValue;

            byte [] bytes = new byte[4];

            bytes[0] = (byte) ((value >> 24) & mask);
            bytes[1] = (byte) ((value >> 16) & mask);
            bytes[2] = (byte) ((value >> 8) & mask);
            bytes[3] = (byte) ((value >> 0) & mask);


            return bytes;
        }

        
    }
}
