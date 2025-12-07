using System;

namespace GroundStation
{
    public class Field
    {
        private readonly int bitStartIndex;
        private readonly int length;
        private Func<byte[], int, int, int, object> strategy;
        private readonly int fixedPoint;

        public Func<byte[], int, int, int, object> Strategy {  get { return strategy; } set { strategy = value; } }

        public Field(FieldInfo info)
        {
            this.bitStartIndex = info.BitStartIndex;
            this.length = info.Length;
            this.fixedPoint = info.FixedPoint;
            this.strategy = Converter.Converters[info.Type];
        }

        public object Execute(byte[] data)
        {
            return strategy(data, bitStartIndex, length, fixedPoint);
        }
    }
}
