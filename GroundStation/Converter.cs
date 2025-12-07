using System;
using System.Collections.Generic;

namespace GroundStation
{
    public class Converter
    {
        public static Dictionary<string, Func<byte[], int, int, int, object>> Converters = new Dictionary<string, Func<byte[], int, int, int, object>>()
        {
            {"Int",(bytes, start, length, fixedPoint) => ConvertToInt(bytes, start, length) },
            {"Uint",(bytes, start, length, fixedPoint) => ConvertToUint(bytes, start, length) },
            {"Double",(bytes, start,length, fixedPoint) => ConvertToDouble(bytes, start, length, fixedPoint) },
            {"Udouble",(bytes, start,length, fixedPoint) => ConvertToUdouble(bytes, start, length, fixedPoint) }
        };
        protected static byte[] ExtractBits(byte[] bytes, int bitStartIndex, int length)
        {
            byte mask = (byte)(255 >> (bitStartIndex % 8));
            byte revesMask = (byte)(mask ^ 0xFF);
            byte[] ret = new byte[(int)Math.Ceiling(length / 8f)];

            int i = 0;
            while (i < Math.Ceiling(length / 8f) - 1)
            {
                ret[i] = (byte)(((bytes[(bitStartIndex) / 8 + i] & mask) << bitStartIndex % 8) | ((bytes[bitStartIndex / 8 + i + 1] & revesMask) >> (8 - bitStartIndex % 8)));
                i++;
            }

            //End of a byte in source
            if (bitStartIndex / 8 + i + 1 == bytes.Length)
            {
                ret[ret.Length - 1] = bytes[bytes.Length - 1];
            }
            else
            {
                ret[i] = (byte)(((bytes[(bitStartIndex) / 8 + i] & mask) << bitStartIndex % 8) | ((bytes[bitStartIndex / 8 + i + 1] & revesMask) >> (8 - bitStartIndex % 8)));
            }

            //End mask
            ret[ret.Length - 1] &= (byte)(0xFF << (8 - length & 7));  
            return ret;
        }
        protected static int ConvertToInt(byte[] bytes, int start, int length)
        {
            int value = 0;

             byte[] extract = ExtractBits(bytes, start, length);
            bool negatvie = (extract[0] & 0x80) != 0;
            extract[0] &= 0x7F;
                
             for (int i = 0; i < extract.Length; i++)
             {
                value = (value << 8) | extract[i];
             }
             value >>= ((8 - length) & 7);
            
            if (negatvie) value *= -1;
            return value;
        }

        protected static uint ConvertToUint(byte[] bytes, int start, int length)
        {
            byte[] extract = ExtractBits(bytes, start, length);
            uint value = 0;
            for (int i = 0; i < extract.Length; i++)
            {
                value = (value << 8) | extract[i];
            }
            return value >> ((8 - length) & 7);

            //int rightShift = 8 - length & 7;
            //int baseShift = (extract.Length - 1) * 8;

            //;

            //uint uret = (uint)(extract[extract.Length - 1] >> rightShift);

            //for (int i = 0; i < extract.Length - 1; i++)
            //{
            //    uret |= (uint)(extract[i] << (baseShift - i * 8)) >> rightShift;
            //}
        }

        protected static double ConvertToDouble(byte[] bytes, int start, int length, int fixedPoint)
        {
            double ret = 0;
            ret += ConvertToInt(bytes, start, fixedPoint);
            uint frac = ConvertToUint(bytes, fixedPoint + 1, length - fixedPoint - 1);
            ret +=  frac / (frac.ToString().Length * 10f);
            return ret;
        }

        protected static double ConvertToUdouble(byte[] bytes, int start, int length, int fixedPoint)
        {
            double ret = 0;
            ret += ConvertToUint(bytes, start, fixedPoint);
            uint frac = ConvertToUint(bytes, fixedPoint + 1, length - fixedPoint - 1);
            ret += frac / (frac.ToString().Length * 10f);
            return ret;
        }

    }
}
