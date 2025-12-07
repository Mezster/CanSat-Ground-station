using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.IO.Ports;

namespace GroundStation
{
    internal class Program
    {
        static Config config;
        static Field[] fields;
        static StreamWriter sw;
        static SerialPort sp;
        static void Write(IEnumerable<string> data)
        {
            sw.Write(string.Join(config.OutputOptions.SeparetorCharacters, data));
        }
        static void ReadConfig(string path) {
            using (StreamReader sr = new StreamReader(new FileStream(path, FileMode.Open), Encoding.UTF8))
            {
                config = JsonSerializer.Deserialize<Config>(sr.ReadToEnd());
            }
            
        }

        static void Main()
        {
            Console.WriteLine("Config file path: ");
            ReadConfig(Console.ReadLine());
            sw = new StreamWriter(new FileStream(config.OutputOptions.OutputDir + "\\" + config.OutputOptions.FileName, FileMode.Create), Encoding.UTF8);
            if (config.OutputOptions.OutPutFieldNames)
            {
                Write(config.FieldInfo.Select((v) => v.FieldName));
            }

            fields = config.GetFieldArray();

            sp = new SerialPort(config.SerialOptions.PortName, config.SerialOptions.BaudRate, config.SerialOptions.ParityEnum, config.SerialOptions.DataBits, config.SerialOptions.StopBitsEnum)
            {
                Handshake = config.SerialOptions.HandshakeEnum,
                ReadTimeout = config.SerialOptions.ReadTimeout
            };
            sp.DataReceived += (object sender, SerialDataReceivedEventArgs e) => { ProcessData((SerialPort)sender); };

            sp.Open();

            Console.CancelKeyPress += (object sender, ConsoleCancelEventArgs e) =>
            {
                e.Cancel = true;
                sp.Close();
                sw.Close();
            };

            while (true)
            {
                Console.Write("Press Crtl+C to exit");
                Console.ReadKey();
            }
        }

        static void ProcessData(SerialPort data) {
            byte[] bytes = new byte[data.BytesToRead];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = (byte)data.ReadByte();
            }
            Write(fields.Select((v) => v.Execute(bytes).ToString()));
        }
    }
}
