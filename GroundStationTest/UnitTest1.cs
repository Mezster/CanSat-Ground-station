using Microsoft.VisualStudio.TestTools.UnitTesting;
using GroundStation;
using System.Collections.Generic;
using System.Linq;

namespace ConverterTest
{
    [TestClass]
    public class ConvertToUint: Converter
    {
        byte[] bytes = new byte[4] { 0x33, 0xFF, 0xAF, 0xC4 };
        [TestMethod]
        public void All()
        {
            uint res = Converter.ConvertToUint(bytes, 0, 32);
            Assert.AreEqual(0x33FFaFC4u, res);
        }
        [TestMethod]
        public void Half()
        {
            uint res = Converter.ConvertToUint(bytes, 0, 16);
            Assert.AreEqual(0x33FFu, res);
        }
        [TestMethod]
        public void LessThan1Byte()
        {
            uint res = Converter.ConvertToUint(bytes, 5, 8);
            Assert.AreEqual(0x7Fu, res);
        }
        [TestMethod]
        public void Partial()
        {
            uint res = Converter.ConvertToUint(bytes, 5, 20);
            Assert.AreEqual(0x7FF5Fu, res);
        }
    }
    [TestClass]
    public class ConvertToInt: Converter
    {
        byte[] PositiveBytes = new byte[4] { 0x53, 0xFA, 0x1F, 0xC0 };
        byte[] NegativeBytes = new byte[4] { 0xD3, 0xFA, 0x1F, 0xC0 };
        [TestMethod]
        public void AllPositive()
        {
            int res = Converter.ConvertToInt(PositiveBytes, 0, 32);
            Assert.AreEqual(0x53FA1FC0, res);
        }
        [TestMethod]
        public void AllNegative()
        {
            int res = Converter.ConvertToInt(NegativeBytes, 0, 32);
            Assert.AreEqual(-0x53FA1FC0, res);
        }
        [TestMethod]
        public void HalfPositive()
        {
            int res = Converter.ConvertToInt(PositiveBytes, 0, 16);
            Assert.AreEqual(0x53FA, res);
        }
        [TestMethod]
        public void HalfNegative()
        {
            int res = Converter.ConvertToInt(NegativeBytes, 0, 16);
            Assert.AreEqual(-0x53FA, res);
        }
        [TestMethod]
        public void LessThan1BytePositive()
        {
            int res = Converter.ConvertToInt(PositiveBytes, 5, 5);
            Assert.AreEqual(0x0F, res);
        }
        [TestMethod]
        public void LessThan1ByteNegaive()
        {
            int res = Converter.ConvertToInt(PositiveBytes, 6, 5);
            Assert.AreEqual(-0x0F, res);
        }
        [TestMethod]
        public void PartialNegativePositive()
        {
            int res = Converter.ConvertToInt(PositiveBytes, 13, 10);
            Assert.AreEqual(0x10F, res);
        }
        [TestMethod]
        public void PartialNegativeNegaive()
        {
            int res = Converter.ConvertToInt(PositiveBytes, 14, 13);
            Assert.AreEqual(-0x0FE, res);
        }
    }
    [TestClass]
    public class ExtractBits: Converter
    {
        byte[] bytes = new byte[4] { 0x23, 0x89, 0x1F, 0xC4 };

        [TestMethod]
        public void All() {
            byte[] res = Converter.ExtractBits(bytes, 0, 32);
            Assert.IsTrue(AllEqual(bytes, res));
        }
        [TestMethod]
        public void Half()
        {
            byte[] res = Converter.ExtractBits(bytes, 0, 16);
            Assert.IsTrue(AllEqual(bytes.Take(2).ToList(), res));
        }
        [TestMethod]
        public void NotZeroStart()
        {
            byte[] res = Converter.ExtractBits(bytes, 8, 8);
            Assert.IsTrue(AllEqual(bytes.Skip(1).Take(1).ToList(), res));
        }
        [TestMethod]
        public void Partial1()
        {
            byte[] exp = { 0xC4, 0x80 };
            byte[] res = Converter.ExtractBits(bytes, 7, 9);
            Assert.IsTrue(AllEqual(exp, res));
        }
        [TestMethod]
        public void Partial2()
        {
            byte[] exp = { 0x12, 0x3F };
            byte[] res = Converter.ExtractBits(bytes, 9, 16);
            Assert.IsTrue(AllEqual(exp, res));
        }
        [TestMethod]
        public void LessThan1Byte()
        {
            byte[] exp = { 0xF0 };
            byte[] res = Converter.ExtractBits(bytes, 20, 4);
            Assert.IsTrue(AllEqual(exp, res));
        }
        private bool AllEqual<T>(IList<T> a, IList<T> b)
        {
            int i = 0;
            if (a.Count != b.Count)
            {
                return false;
            }
            while (i < a.Count && a[i].Equals(b[i]))
            {
                i++;
            }
            return i == a.Count;
        }
    }
}
