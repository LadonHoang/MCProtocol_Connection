using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace MCProtocol_Connection.MCUltility
{
    internal static class MCUtility
    {
        
        public static byte[] StringToByte(string[] dataString)
        {
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                foreach (var str in dataString)
                {
                    ushort value = parseNumber(str);
                    writer.Write(value);
                }
                return ms.ToArray();
            }

        }

        public static byte[] StringToByte_Hex(string[] dataString)
        {
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                foreach (var str in dataString)
                {
                    ushort value = Convert.ToUInt16(str, 16); // HEX parse
                    writer.Write(value);
                }
                return ms.ToArray();
            }
        }
        public static byte[] StringToBit(string[] dataString)
        {
            int packedLen = (dataString.Length + 1) / 2; // two per byte
            byte[] result = new byte[packedLen];

            for (int i = 0; i < dataString.Length; i += 2)
            {
                byte first = (byte)(parseNumber(dataString[i]) != 0 ? 1 : 0);
                byte second = (byte)(i + 1 < dataString.Length && parseNumber(dataString[i + 1]) != 0 ? 1 : 0);
                result[i / 2] = (byte)((first << 4) | second);
            }

            return result;
        }

        //detect hex or decimal (16 or 10)
        public static ushort parseNumber(string str)
        {
            if (str.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                return Convert.ToUInt16(str.Substring(2), 16); // "0x7E" → 126 (0x7E)
            // If contains hex letters → treat as hex
            if (str.Any(c => "ABCDEFabcdef".Contains(c)))
                return Convert.ToUInt16(str, 16);              // "7E" → 126 (0x7E)
            // Otherwise treat as decimal
            return Convert.ToUInt16(str, 10);
        }

        public static ushort monitoringTimeConvert(int time)
        {
            int units = (time+249)/ 250;
            if (units < 1) units = 1;
            if (units > 0xFFFF) units = 0xFFFF;
            ushort monitoringTimer = (ushort)units;
            return monitoringTimer;
         }


        public static List<string> ReadWordUnits(byte[] respond)
        {
            List<string> wordsHex = new List<string>();

            for (int i = 2; i + 1 < respond.Length; i += 2)
            {
                ushort word = BitConverter.ToUInt16(respond, i);
                wordsHex.Add($"0x{word:X4}"); 
            }

            Console.WriteLine("Read Word Units: " + string.Join(", ", wordsHex));
            return wordsHex;
        }

        public static List<string> ReadBitUnits(byte[] response)
        {
            byte[] data = response.Skip(2).ToArray();

            List<string> bitReturn = new List<string>();

            var res = BitConverter.ToString(response, 0, response.Length).Split('-');
            for (int i = 2; i < response.Length; i ++)
            {
                foreach(char r in res[i])
                {
                    bitReturn.Add(r.ToString());
                }
            }

            Console.WriteLine("Read Bit Units: " + string.Join(", ", bitReturn));
            return bitReturn;
        }

        // FloatToWords and WordsToFloat is used for float number writing, reading to PLC
        // Convert float (REAL) into 2 words (UInt16)
        public static ushort[] FloatToWords(float value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            // Split into words
            ushort wordLow = BitConverter.ToUInt16(bytes, 0);
            ushort wordHigh = BitConverter.ToUInt16(bytes, 2);

            return new ushort[] { wordHigh, wordLow };
        }

        // Convert 2 words (UInt16) into float (REAL)
        public static float WordsToFloat(ushort wordHigh, ushort wordLow)
        {
            byte[] bytes = new byte[4];
            BitConverter.GetBytes(wordLow).CopyTo(bytes, 0); 
            BitConverter.GetBytes(wordHigh).CopyTo(bytes, 2);
            return BitConverter.ToSingle(bytes, 0);
        }

        public static float ParseRealFromResponse(byte[] response, int startIndex = 2)
        {
            ushort wordHigh = BitConverter.ToUInt16(response, startIndex);    
            ushort wordLow = BitConverter.ToUInt16(response, startIndex + 2); 
            return WordsToFloat(wordHigh, wordLow);
        }

        public static ushort[] StringToWords(string value)
        {
            
            byte[] bytes = Encoding.ASCII.GetBytes(value);

            if (bytes.Length % 2 != 0)
            {
                Array.Resize(ref bytes, bytes.Length + 1);
                bytes[bytes.Length - 1] = 0x00;
            }

            
            ushort[] words = new ushort[bytes.Length / 2];
            for (int i = 0; i < words.Length; i++)
            {
                words[i] = BitConverter.ToUInt16(bytes, i * 2);
            }

            return words;

            //Debug.WriteLine($"[StringToWords_Debug] Input string: \"{value}\"");

            //// ASCII bytes
            //byte[] bytes = Encoding.ASCII.GetBytes(value);
            //Debug.WriteLine("[StringToWords_Debug] ASCII bytes: " + string.Join(" ", bytes.Select(b => b.ToString("X2"))));

            //// Pad to even length
            //if (bytes.Length % 2 != 0)
            //{
            //    Array.Resize(ref bytes, bytes.Length + 1);
            //    bytes[bytes.Length - 1] = 0x00;
            //}
            //Debug.WriteLine("[StringToWords_Debug] Padded bytes: " + string.Join(" ", bytes.Select(b => b.ToString("X2"))));

            //// Convert every 2 bytes into a ushort (little-endian)
            //ushort[] words = new ushort[bytes.Length / 2];
            //for (int i = 0; i < words.Length; i++)
            //{
            //    words[i] = BitConverter.ToUInt16(bytes, i * 2); // low byte = bytes[i*2], high byte = bytes[i*2+1]
            //}

            //Debug.WriteLine("[StringToWords_Debug] Words (ushort decimal): " + string.Join(" ", words.Select(w => w.ToString())));
            //Debug.WriteLine("[StringToWords_Debug] Words (hex 4-digit): " + string.Join(" ", words.Select(w => w.ToString("X4"))));

            //// Also show each word low/high bytes for clarity
            //Debug.WriteLine("[StringToWords_Debug] Words bytes (low,high): " +
            //    string.Join(" | ", words.Select(w => $"{(w & 0xFF):X2},{(w >> 8):X2}")));

            //return words;
        }

        public static string BytesToString(byte[] data)
        {
            // Trim any trailing 0x00 padding
            int length = data.Length;
            while (length > 0 && data[length - 1] == 0x00)
                length--;

            return Encoding.ASCII.GetString(data, 0, length);
        }


    }
}
