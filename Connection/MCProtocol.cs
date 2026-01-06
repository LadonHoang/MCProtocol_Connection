using MCProtocol_Connection.MCUltility;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace MCProtocol_Connection.Connection
{
    internal class MCProtocol
    {
        private TcpClient _client;
        private NetworkStream _stream;

        public string Ip { get; }
        public int Port { get; }
        public int monitorTime;

        private class DeviceCode
        {
            //device code
            public const ushort X = 0x5820; // Example: input relay
            public const ushort Y = 0x5920; // Example: output relay
            public const ushort M = 0x4D20; // Example: internal relay
            public const ushort S = 0x5320; // Example: step relay
            public const ushort D = 0x4420; // Example: data register
            public const ushort C = 0x4320; // Example: counter
            public const ushort R = 0x5220; // Example: file register
            public const ushort TN = 0x544E; // Example: timer current value
            public const ushort TS = 0x5453; // Example: timer contact
            public const ushort T = 0x5420; // Example to take error respond

            public DeviceCode() { }
        }

        private class PLCCommand
        {
            // Batch Read
            public const byte BatchRead_BitUnits = 0x00;
            public const byte BatchRead_WordUnits = 0x01;

            // Batch Write
            public const byte BatchWrite_BitUnits = 0x02;
            public const byte BatchWrite_WordUnits = 0x03;

            // Test (Random Write)
            public const byte Test_BitUnits = 0x04;
            public const byte Test_WordUnits = 0x05;

            //RUN/STOP Remote
            public const byte remoteRun = 0x13;
            public const byte remoteStop = 0x14;
            public const byte readPLCModelName = 0x15;
            public PLCCommand() { }
        }

        private class RespondCode
        {
            public const byte Read_BitUnits = 0x80;
            public const byte Read_WordUnits = 0x81;

            // Batch Write
            public const byte Written_BitUnits = 0x82;
            public const byte Written_WordUnits = 0x83;

            //public RespondCode() { }
        }

        private class ErrorCode
        {
            public const byte Completion = 0x00;
            public const byte SubheaderCommand_NotInRange = 0x50;
            public const byte ASCIIDataToBinary_Error = 0x54;
            public const byte DeviceDesignation_Error = 0x56;
            public const byte DeviceNumber_Or_DevicePointError = 0x57;
            public const byte HeadDeviceNumber_OutRange_Or_WrongSubCommand_Error = 0x58;
            public const byte Ethernet_Communication_Error = 0x5B;
            public const byte OutOfMonitoringTime_Error = 0x60;
        }
        public bool IsConnected => _client != null && _client.Connected;

        public MCProtocol(string ip, int port)
        {
            Ip = ip;
            Port = port;
        }

        // Direct connect (no try/catch)
        public void Connect()
        {


            //_client = new TcpClient();
            //_client.Connect(Ip, Port);
            //_stream = _client.GetStream();
            //_stream.ReadTimeout = 3000;              
            //_stream.WriteTimeout = 3000;
            //Console.WriteLine($"[SIMULATION] Connected to {Ip}:{Port}");

            try
            {
                _client = new TcpClient();
                _client.Connect(Ip, Port); // may throw SocketException
                _stream = _client.GetStream();

                MessageBox.Show("Connection established successfully!", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SocketException ex)
            {
                MessageBox.Show($"Could not connect: {ex.Message}", "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _client = null;
                _stream = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _client = null;
                _stream = null;
            }
        }

        // Direct disconnect (no try/catch)
        public void Disconnect()
        {

            _stream?.Close();
            _stream?.Dispose();
            _client?.Close();
            _client?.Dispose();

            _stream = null;
            _client = null;
        }

        public byte[] frameForReading(string deviceCode, int deviceNumber, ushort point, byte pcNo = 0xFF,
            int monitoringTime = 2500)
        {
            ushort _deviceCode;
            ushort commandCode;
            byte[] frame;
            switch (deviceCode)
            {
                case "D": _deviceCode = DeviceCode.D;
                    commandCode = PLCCommand.BatchRead_WordUnits;
                    break;
                case "M":
                    _deviceCode = DeviceCode.M;
                    commandCode = PLCCommand.BatchRead_BitUnits;
                    break;
                case "R":
                    _deviceCode = DeviceCode.R;
                    commandCode = PLCCommand.BatchRead_WordUnits;
                    break;
                case "Y":
                    _deviceCode = DeviceCode.Y;
                    commandCode = PLCCommand.BatchRead_BitUnits;
                    break;
                default:
                    throw new ArgumentException("Unknown device type: " + deviceCode);
            };

            int units = (monitoringTime + 249) / 250;
            if (units < 1) units = 1;
            if (units > 0xFFFF) units = 0xFFFF;
            ushort monitoringTimer = (ushort)units;


            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.Write((byte)commandCode);       // Subheader (1E)
                writer.Write(pcNo);                    // PC No.
                writer.Write(monitoringTimer);         // Monitoring timer (LE)
                writer.Write((uint)deviceNumber);
                writer.Write(_deviceCode);
                writer.Write((ushort)point);          // Number of points (LE)

                //return ms.ToArray();
                frame = ms.ToArray();

                // SIMULATION: print hex string to verify frame
                Console.WriteLine("Frame to send:");
                Console.WriteLine(BitConverter.ToString(frame).Replace("-", " "));

                return frame;
            }
        }

        ////example if the big endian in need
        //ushort value = 0x4420;

        //// little endian (default)
        //writer.Write(value); // 20 44

        //// big endian (manual)
        //writer.Write((byte)((value >> 8) & 0xFF)); // write high byte first
        //writer.Write((byte)(value & 0xFF));        // write low byte second

        public byte[] frameForWriting(string deviceCode, int deviceNumber, ushort point, string[] dataString, byte pcNo = 0xFF,
            int monitoringTime = 2500, bool hexMode = false)
        {
            ushort _deviceCode;
            ushort commandCode;
            byte[] frame;

            switch (deviceCode)
            {
                case "D":
                    _deviceCode = DeviceCode.D;
                    commandCode = PLCCommand.BatchWrite_WordUnits;
                    break;
                case "M":
                    _deviceCode = DeviceCode.M;
                    commandCode = PLCCommand.BatchWrite_BitUnits;
                    break;
                case "R":
                    _deviceCode = DeviceCode.R;
                    commandCode = PLCCommand.BatchWrite_WordUnits;
                    break;
                case "X":
                    _deviceCode = DeviceCode.X;
                    commandCode = PLCCommand.BatchWrite_BitUnits;
                    break;
                case "Y":
                    _deviceCode = DeviceCode.Y;
                    commandCode = PLCCommand.BatchWrite_BitUnits;
                    break;
                case "TN":
                    _deviceCode = DeviceCode.TN;
                    commandCode = PLCCommand.BatchWrite_WordUnits;
                    break;
                case "TS":
                    _deviceCode = DeviceCode.TS;
                    commandCode = PLCCommand.BatchWrite_BitUnits;
                    break;
                case "C":
                    _deviceCode = DeviceCode.C;
                    commandCode = PLCCommand.BatchWrite_WordUnits;
                    break;
                case "S":
                    _deviceCode = DeviceCode.S;
                    commandCode = PLCCommand.BatchWrite_BitUnits;
                    break;
                default:
                    //throw new ArgumentException("Unknown device type: " + deviceCode);
                    MessageBox.Show("Value is null. Please fill it in.","Missing Data",MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                    commandCode = ErrorCode.DeviceDesignation_Error;
                    _deviceCode = DeviceCode.T;
                    break;
                    //return null;

            };
            ushort monitoringTimer = MCUtility.monitoringTimeConvert(monitoringTime);

            if (commandCode == ErrorCode.DeviceDesignation_Error)
            {
                
                byte[] testCase = new byte[] { };
                return testCase;
            }
                


            //convert list of string to byte/bit
            bool isBit = (commandCode == PLCCommand.BatchWrite_BitUnits);

            //byte[] dataByte = isBit ? MCUtility.StringToBit(dataString) : MCUtility.StringToByte(dataString);
            byte[] dataByte;
            //if (isBit)
            //{
            //    dataByte = MCUtility.StringToBit(dataString);
            //}
            //else
            //{
            //    dataByte = MCUtility.StringToByte(dataString);
            //}

            if (isBit)
                dataByte = MCUtility.StringToBit(dataString);
            else if (hexMode)
                dataByte = MCUtility.StringToByte_Hex(dataString);
            else
                dataByte = MCUtility.StringToByte(dataString);


            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.Write((byte)commandCode);       // Subheader 
                writer.Write(pcNo);                    // PC No.
                writer.Write(monitoringTimer);         // Monitoring timer
                writer.Write((uint)deviceNumber);
                writer.Write(_deviceCode);
                writer.Write((ushort)point);          // Number of points (in word case, 1 point is 1 word, start from D100 then 1 point is D100)

                //add data of each points
                writer.Write(dataByte);

                frame = ms.ToArray();

                Console.WriteLine("Frame to send:");
                Console.WriteLine(BitConverter.ToString(frame).Replace("-", " "));

                return frame;
            }
        }

        public void SendFrame(byte[] frame)
        {
            if (_stream == null)
            {
                MessageBox.Show("Connection not created. Please connect",
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
            }
                

            // Send the request
            _stream.Write(frame, 0, frame.Length);
            _stream.Flush();
        }

        public byte[] getReturnFrame()
        {
            byte[] buffer = new byte[30];// after reading response, if the response frame is too long and appear case like 00-00-8x-00
                                         // increase  this buffer construction to more than 30
            int bytesRead = _stream.Read(buffer, 0, buffer.Length);

            byte[] result = new byte[bytesRead];
            Array.Copy(buffer, result, bytesRead);

            Console.WriteLine("Response (" + bytesRead + " bytes): " +
                              BitConverter.ToString(result, 0, result.Length));
            var res = BitConverter.ToString(result, 0, result.Length).Split('-');

            ////var a = res[res.Count() - 1];
            ////var b = res[res.Count() - 2];

            ////List<char> newRes = new List<char>();
            ////foreach(char d in b)
            ////{
            ////    newRes.Add(d);
            ////}
            ////foreach (char e in a)
            ////{
            ////    newRes.Add(e);
            ////}
            ////foreach (char f in newRes) 
            ////    Console.WriteLine(f);
            return result;

        }

        // state = 1 - remote run, state = 0 - remote stop
        public void setStatePLC(bool state, byte pcNo = 0xFF, int monitoringTime = 2500)
        {
            ushort commandCode = state ? PLCCommand.remoteRun: PLCCommand.remoteStop;
            ushort monitoringTimer = MCUtility.monitoringTimeConvert(monitoringTime);
            byte[] frame;

            
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.Write((byte)commandCode);       // Subheader
                writer.Write(pcNo);                    // PC No.
                writer.Write(monitoringTimer);         // Monitoring timer (LE)
                //return ms.ToArray();
                frame = ms.ToArray();

                // SIMULATION: print hex string to verify frame
                Console.WriteLine("[SIMULATION] Frame to send:");
                Console.WriteLine(BitConverter.ToString(frame).Replace("-", " "));

                SendFrame(frame);
                getReturnFrame();
            }
        }


        public string getNamePLC(byte pcNo = 0xFF, int monitoringTime = 2500)
        {
            string name;
            ushort monitoringTimer = MCUtility.monitoringTimeConvert(monitoringTime);
            byte[] frame;
            byte[] buffer;

            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.Write((byte)PLCCommand.readPLCModelName);       // Subheader
                writer.Write(pcNo);                    // PC No.
                writer.Write(monitoringTimer);         // Monitoring timer (LE)
                //return ms.ToArray();
                frame = ms.ToArray();

                // SIMULATION: print hex string to verify frame
                Console.WriteLine("Frame to send:");
                Console.WriteLine(BitConverter.ToString(frame).Replace("-", " "));

                SendFrame(frame);
                buffer = getReturnFrame() ;
            }

            if (buffer == null || buffer.Length < 3)
                return "Invalid response";

            // The model code is the 3rd byte in your example (index 2)
            byte modelCode = buffer[2];

            switch (modelCode)
            {
                case 0xF5: name = "FX3S"; break;
                case 0xF4: name= "FX3G/FX3GC"; break;
                case 0xF3: name= "FX3U/FX3UC"; break;
                default: return $"Unknown Model (Code: 0x{modelCode:X2})";
            }
            return name;
        }


        public byte[] WriteRealData(string deviceCode, int deviceNumber, float value, byte pcNo = 0xFF, int monitoringTime = 2500)
        {
            byte[] frame;
            // Convert float to 2 words
            ushort[] words = MCUtility.FloatToWords(value);

            // Convert words into string[] (for your existing frameForWriting)
            string[] dataStr = words.Select(w => $"0x{w:X4}").ToArray();

            // Call existing frameForWriting (2 words = 1 REAL)
            frame =frameForWriting(deviceCode, deviceNumber, 2, dataStr, pcNo, monitoringTime);
            SendFrame(frame);
            return getReturnFrame();
            
        }

        // READ real data only return the frame from plc, it must be use together with ParseRealFromResponse in MCUltility to express
        // the real number
        public byte[] ReadRealData(string deviceCode, int deviceNumber, byte pcNo = 0xFF, int monitoringTime = 2500)
        {
            byte[] frame;
            // 1 REAL = 2 words
            frame= frameForReading(deviceCode, deviceNumber, 2, pcNo, monitoringTime);
            SendFrame(frame);
            return getReturnFrame() ;
        }

        // use this respondDecode for reading  bit and integer, could be upgrade with the way used to read real number by adding case
        public List<string> RespondDecode(byte[] respond) 
        {
            
            byte respondType = respond[0];
            byte state = respond[1];
            
            List<string> data = new List<string>();

            Console.WriteLine($"Type response: 0x{respondType:X2}  State: 0x{state:X2}");

            if (state != ErrorCode.Completion)
            {
                data.Add(state.ToString());
                data.Add(GetErrorDescription(state));

                Console.WriteLine($"Error code: 0x{state:X2} - {GetErrorDescription(state)}");

                return data ;
            }
            switch (respondType)
            {
                case RespondCode.Read_BitUnits:
                    data = MCUtility.ReadBitUnits(respond) ;
                    break;

                case RespondCode.Read_WordUnits:
                    data=MCUtility.ReadWordUnits(respond);
                    break;

                // (Write cases can be added later)
                default:
                    Console.WriteLine($"Unknown RespondType: 0x{respondType:X2}");
                    break;
            }

            return data;

        }
        private string GetErrorDescription(byte code)
        {
            switch (code)
            {
                case ErrorCode.SubheaderCommand_NotInRange:
                    return "Subheader command not in range (00–05H, 13–16H).";

                case ErrorCode.ASCIIDataToBinary_Error:
                    return "ASCII data cannot be converted to binary.";

                case ErrorCode.DeviceDesignation_Error:
                    return "Device designation error.";

                case ErrorCode.DeviceNumber_Or_DevicePointError:
                    return "Device number/points designation error.";

                case ErrorCode.HeadDeviceNumber_OutRange_Or_WrongSubCommand_Error:
                    return "Head device number out of range or wrong subcommand.";

                case ErrorCode.Ethernet_Communication_Error:
                    return "PLC and Ethernet adapter communication error.";

                case ErrorCode.OutOfMonitoringTime_Error:
                    return "Communication timeout (monitoring timer exceeded).";

                default:
                    return "Unknown error code.";
            }
        }

        public byte[] WriteStringData(string deviceCode, int deviceNumber, string value, byte pcNo = 0xFF, int monitoringTime = 2500, bool hexMode = true)
        {
            //byte[] convertedToAscii = Encoding.ASCII.GetBytes(value);
            ushort[] words = MCUtility.StringToWords(value);
            string[] dataString = words.Select(w => w.ToString("X4")).ToArray();
            ushort point = (ushort)words.Length;
            byte[] frame = frameForWriting(deviceCode, deviceNumber, point, dataString, hexMode:hexMode);
            SendFrame(frame);
            return getReturnFrame();

            //// 1) build words and log
            //ushort[] words = MCUtility.StringToWords(value);
            //string[] dataString = words.Select(w => w.ToString("X4")).ToArray();
            //ushort point = (ushort)words.Length;

            //Debug.WriteLine($"[WriteStringData_Debug] deviceCode={deviceCode}, deviceNumber={deviceNumber}, points={point}");
            //Debug.WriteLine("[WriteStringData_Debug] dataString (for frameForWriting): " + string.Join(" ", dataString));

            //// 2) build the frame (your existing method)
            //byte[] frame = frameForWriting(deviceCode, deviceNumber, point, dataString, pcNo, monitoringTime, hexMode:hexMode);
            //Debug.WriteLine("[WriteStringData_Debug] Frame to send (hex): " + BitConverter.ToString(frame));

            //// 3) send and log raw response
            //SendFrame(frame);
            //byte[] response = getReturnFrame() ?? Array.Empty<byte>();
            //Debug.WriteLine("[WriteStringData_Debug] Response (hex): " + BitConverter.ToString(response));

            //return response;

        }

        public string ReadStringData(string deviceCode, int deviceNumber, int point, byte pcNo = 0xFF, int monitoringTime = 10000)
        {
            // 2 word = 1 data register, for example the string MORNING starting from D20 is stored as MO in D20, RN in D21,
            // IN in D22 and G with a padding in D23. so the point for this string read is 4. The "point" is the limit for
            // how many register the plc will send back so it need to be determined from the calling of method
            byte[] frame;
            frame = frameForReading(deviceCode, deviceNumber, (ushort)point, pcNo, monitoringTime);
            SendFrame(frame);
            frame = getReturnFrame();

            byte[] data = frame.Skip(2).ToArray();
            //int length = data.Length;
            //while (length > 0 && data[length - 1] == 0x00)
            //    length--;

            //return Encoding.ASCII.GetString(data, 0, length);

            return MCUtility.BytesToString(data);
        }

    }
}

