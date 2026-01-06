using MCProtocol_Connection.Connection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Sockets;
using MCProtocol_Connection.MCUltility;
using System.Drawing.Drawing2D;

namespace MCProtocol_Connection
{
    public partial class frmMain : Form
    {
        MCProtocol _mcCommunication;
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            _mcCommunication = new MCProtocol("192.168.1.200", 5001);
            _mcCommunication.Connect();
            lblPLCName.Text = _mcCommunication.getNamePLC();
            //string plcIp = "192.168.1.200"; 
            //int plcPort = 5001;           

            //client = new TcpClient(plcIp, plcPort);

            //NetworkStream stream = client.GetStream();

            //Example: MC Protocol ASCII frame to read D100 (1 word)
            // Receive
            //byte[] buffer = new byte[256];
            //int bytesRead = stream.Read(buffer, 0, buffer.Length);

            //string response = Encoding.ASCII.GetString(buffer, 0, bytesRead);
            //Console.WriteLine("PLC Response: " + response);

            //stream.Close();
            //client.Close();
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            _mcCommunication.Disconnect();
            if (!_mcCommunication.IsConnected)
            {
                lblPLCName.Text = "Unknown PLC";
            }
        }

        private void btnReadData_Click(object sender, EventArgs e)
        {
            //byte[] unprocessedData;
            byte[] frame;
            byte[] respond;

            byte[] frame1;
            byte[] respond1;

            byte[] frame2;
            byte[] respond2;
            byte[] respond3;

            frame = _mcCommunication.frameForReading("D",100,2);
            //lblWordData.Text = unprocessedData;
            _mcCommunication.SendFrame(frame);
            respond = _mcCommunication.getReturnFrame();



            frame1 = _mcCommunication.frameForReading("M", 50, 3);
            _mcCommunication.SendFrame(frame1);
            respond1 = _mcCommunication.getReturnFrame();
            frame2 = _mcCommunication.frameForReading("D", 5, 1);
            _mcCommunication.SendFrame(frame2);
            respond2 = _mcCommunication.getReturnFrame();


            respond3 = _mcCommunication.ReadRealData("D", 20);
            lblRealNumber.Text = MCUtility.ParseRealFromResponse(respond3).ToString();
        }

        private void btnWriteData_Click(object sender, EventArgs e)
        {
            byte[] frame;
            string[] data  = new string[] { "0", "1", "1" };
            string[] dataWord = new string[] { "78", "9E", "33300" };
            string[] dataY = new string[] { "0", "1", "1","1","0" };
            string[] dataWordT = new string[] { "78","120","60" };
            string[] dataBitT = new string[] { "1", "1", "1" };



            frame = _mcCommunication.frameForWriting("M", 50, 3, data);
            _mcCommunication.SendFrame(frame);
            _mcCommunication.getReturnFrame();
            frame = _mcCommunication.frameForWriting("Y", 0, 5, dataY);
            _mcCommunication.SendFrame(frame);
            _mcCommunication.getReturnFrame();
            frame = _mcCommunication.frameForWriting("D", 50, 3, dataWord);
            _mcCommunication.SendFrame(frame);
            _mcCommunication.getReturnFrame();

            frame = _mcCommunication.frameForWriting("TN", 50, 3, dataWordT);
            _mcCommunication.SendFrame(frame);
            _mcCommunication.getReturnFrame();
            frame = _mcCommunication.frameForWriting("TS", 50, 3, dataWordT);

            _mcCommunication.WriteRealData("D", 20, 12.57f);
        }
        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            _mcCommunication.setStatePLC(true);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _mcCommunication.setStatePLC(false);
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            float realNumber = 12.57f;

            // Get the bytes representing the float
            byte[] bytes = BitConverter.GetBytes(realNumber);

            int intRepresentation = BitConverter.ToInt32(bytes, 0);

            Console.WriteLine($"Original float: {realNumber}");
            Console.WriteLine($"32-bit integer representation (decimal): {intRepresentation}");
            Console.WriteLine($"32-bit integer representation (hex): 0x{intRepresentation:X8}");



            // My float→word conversion
            ushort[] words = MCUtility.FloatToWords(realNumber);
            Console.WriteLine($"PLC word mapping: Dn = 0x{words[0]:X4}, Dn+1 = 0x{words[1]:X4}");

        }

        private void btnWriteCustom_Click(object sender, EventArgs e)
        {
            if (cbbRegister.Text != null && txtDeviceNumber.Text != null && txtValue.Text != null)
            {
                byte[] frame = new byte[] { };
                byte[] error = new byte[] { };
                string[] data = new string[] { txtValue.Text };
                
                if (int.TryParse(txtValue.Text, out int intVal))
                {
                    frame = _mcCommunication.frameForWriting(cbbRegister.Text, int.Parse(txtDeviceNumber.Text), 1, data,255);

                    if (frame.Length== 0)
                    {
                        MessageBox.Show("The error in register write function is error", "Error", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                        return;
                    }

                    _mcCommunication.SendFrame(frame);
                    _mcCommunication.getReturnFrame();
                }
                else if (float.TryParse(txtValue.Text, out float floatVal))
                {
                    _mcCommunication.WriteRealData(cbbRegister.Text, int.Parse(txtDeviceNumber.Text), floatVal);
                }
                else
                {
                    frame = _mcCommunication.frameForWriting(cbbRegister.Text, int.Parse(txtDeviceNumber.Text), 1, data);
                    if (frame == error)
                    {
                        MessageBox.Show("The write function is error", "Error", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                        return;
                    }
                    
                    _mcCommunication.SendFrame(frame);
                    _mcCommunication.getReturnFrame();
                }
                //frame = _mcCommunication.frameForWriting(cbbRegister.Text, int.Parse(txtDeviceNumber.Text), 1, data);
                //_mcCommunication.SendFrame(frame);
                //_mcCommunication.getReturnFrame();

            }
        }

        private void txtDeviceNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (Backspace, Delete, etc.)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }
            // Allow digits
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }
            // Allow hex letters (A-F, a-f)
            if ((e.KeyChar >= 'A' && e.KeyChar <= 'F') ||
                (e.KeyChar >= 'a' && e.KeyChar <= 'f'))
            {
                return;
            }
            // Allow decimal point (for float input), but only one
            if (e.KeyChar == '.' && !((TextBox)sender).Text.Contains("."))
            {
                return;
            }
            // Allow minus sign, but only at the start
            if (e.KeyChar == '-' && ((TextBox)sender).SelectionStart == 0 && !((TextBox)sender).Text.Contains("-"))
            {
                return;
            }
            // Block everything else
            e.Handled = true;
        }

        private void txtUpperDeviceNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLowerDeviceNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtData1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !Uri.IsHexDigit(e.KeyChar))
            {
                e.Handled = true; // Block invalid char
            }
        }

        private void btnWriteBatch_Click(object sender, EventArgs e)
        {
            int point = int.Parse(txtLowerDeviceNumber.Text) - int.Parse(txtUpperDeviceNumber.Text)+1;
            string[] data = new string[point];
            if (cbbRegister1.Text != null && point != 0 && txtData1.Text != null)
            {
                byte[] frame;
                for (int i = 0; i <= point-1; i++)
                {
                    data[i] = txtData1.Text;
                }
                    

                frame = _mcCommunication.frameForWriting(cbbRegister1.Text, int.Parse(txtUpperDeviceNumber.Text), (ushort)point, data);
                _mcCommunication.SendFrame(frame);
                _mcCommunication.getReturnFrame();
            }
        }

        private void btnTestRespond_Click(object sender, EventArgs e)
        {
            //byte[] respond = "95-00-F4-00";
            //MCUtility.isError(respond);
        }
        List<Label> tempData = new List<Label>();
        int bitNo;
        List<string> data = new List<string>();
        private void btnReadBatch_Click(object sender, EventArgs e)
        {
            byte[] respond;
            //List<string> data = new List<string>();
            List<Label> tempAddress = new List<Label>();
            

            tempAddress.Add(lblAddress1);
            tempAddress.Add(lblAddress2);
            tempAddress.Add(lblAddress3);
            tempAddress.Add(lblAddress4);

            tempData.Add(lblValue1);
            tempData.Add(lblValue2);
            tempData.Add(lblValue3);
            tempData.Add(lblValue4);


            List<int> tempNum = new List<int>();
            
            int StartAddress = int.Parse(txtLastReadAddress.Text);
            int LastAddress = int.Parse(txtStartReadAddress.Text);
            int point = StartAddress-LastAddress + 1;
            bitNo = point;
            for (int i = 0; i < point; i++)
            {
                tempNum.Add(LastAddress+i);
            }

            if (cbbRegister2.Text != null && point != 0)
            {
                byte[] frame;
                frame = _mcCommunication.frameForReading(cbbRegister2.Text, int.Parse(txtStartReadAddress.Text), (ushort)point);
                _mcCommunication.SendFrame(frame);
                respond = _mcCommunication.getReturnFrame();
                data = _mcCommunication.RespondDecode(respond);
                for (int i =0; i<point; i++)
                {
                    tempAddress[i].Text = string.Join("",cbbRegister2.Text, tempNum[i].ToString());
                    tempData[i].Text = data[i];
                }

            }
        }

        private void btnReadReal_Click(object sender, EventArgs e)
        {
            byte[] respond3;
            respond3 = _mcCommunication.ReadRealData(cbbRegisterReal.Text, int.Parse(txtAddressReal.Text));
            lblRealNumber.Text = MCUtility.ParseRealFromResponse(respond3).ToString();
        }

        private void chkBHexToWord_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBHexToWord.Checked) 
            {
                for (int i = 0; i < bitNo; i++)
                {
                    if(tempData[i].Text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                        tempData[i].Text = tempData[i].Text.Substring(2);
                    if (ushort.TryParse(tempData[i].Text, System.Globalization.NumberStyles.HexNumber, null, out ushort number))
                        {
                            tempData[i].Text = number.ToString(); // show as decimal
                        }
                    }
            }
            else
            {
                for (int i = 0; i < bitNo; i++)
                {
                    tempData[i].Text = data[i];
                }
            }
        }
        private void btnMoveVer_Click(object sender, EventArgs e)
        {
            frmTableVersion frm = new frmTableVersion(this);
            this.Hide();          // hide the current form
            frm.ShowDialog();     // open the new one (modal)
            this.Show();          // show back the first form when the new one closes
        }
    }
}
