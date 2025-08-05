namespace F.Text.Excel.Core
{
    using System;
    using System.Text;

    internal static class Helpers
    {
        public static double Int64BitsToDouble(long value)
        {
            return BitConverter.ToDouble(BitConverter.GetBytes(value), 0);
        }

        public static bool IsSingleByteEncoding(Encoding encoding)
        {
            return encoding.IsSingleByte;
        }
    }
}

