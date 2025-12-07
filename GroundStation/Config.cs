using System;
using System.IO.Ports;

namespace GroundStation
{

    public struct OutputOptions
    {
        public string OutputDir { get; set; }
        public string FileName { get; set; }
        public string SeparetorCharacters { get; set; }
        public bool OutPutFieldNames { get; set; }
    }
    public struct SerialOptions
    {
        public int BaudRate { get; set; }
        public string Parity
        {
            set
            {
                if (System.IO.Ports.Parity.TryParse(value, out Parity ret))
                {
                    ParityEnum = ret;
                }
                else
                {
                    throw new Exception($"StopBits Value Unsuported: {value}");
                }
            }
        }
        public Parity ParityEnum;
        public int DataBits { get; set; }
        public string StopBits { set {
                if (System.IO.Ports.StopBits.TryParse(value, out StopBits ret))
                {
                    StopBitsEnum = ret;
                }
                else
                {
                    throw new Exception($"StopBits Value Unsuported: {value}");
                }
            }
        }
        public StopBits StopBitsEnum;
        public string PortName { get; set; }
        public string Handshake
        {
            set
            {
                if (System.IO.Ports.Handshake.TryParse(value, out Handshake ret))
                {
                    HandshakeEnum = ret;
                }
                else
                {
                    throw new Exception($"StopBits Value Unsuported: {value}");
                }
            }
        }
        public Handshake HandshakeEnum;
        public int ReadTimeout { get; set; }
    }
    public struct FieldInfo
    {
        public string FieldName { get; set; }
        public int BitStartIndex { get; set; }
        public int Length { get; set; }
        public string Type { get; set; }
        public int FixedPoint { get; set; }
    }
    public struct Config
    {
        public OutputOptions OutputOptions { get; set; }
        public SerialOptions SerialOptions { get; set; }
        public FieldInfo[] FieldInfo { get; set; }

        public Field[] GetFieldArray()
        {
            Field[] ret = new Field[this.FieldInfo.Length];
            for (int i = 0; i < this.FieldInfo.Length; i++)
            {
                ret[i] = new Field(this.FieldInfo[i]);
            }
            return ret;
        }

    }
}
