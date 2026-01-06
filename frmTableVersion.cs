using MCProtocol_Connection.Connection;
using MCProtocol_Connection.FormUltility;
using MCProtocol_Connection.MCUltility;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MCProtocol_Connection
{
    public partial class frmTableVersion : Form
    {
        private dgvUlt dgv;
        private frmMain _frmMain;
        private MCProtocol _mcCommunication;
        private dgvUlt dgvForceOutputTable;
        private int actionType;
        //List<object> sendInfo;

        public frmTableVersion(frmMain frm)
        {
            InitializeComponent();
            dgv = new dgvUlt(dgvTable, cmsTableMenu);
            dgvForceOutputTable = new dgvUlt(dgvForceOutput);
            _frmMain=frm;
        }

        private void btnAddAddress_Click(object sender, EventArgs e)
        {
            actionType = 0;
            frmAddAddress frm = new frmAddAddress(this);
            frm.Show();
        }
        public void AddRow(params object[] values)
        {
            dgv.AddRow(values);
        }

        private void cmsTableMenu_Opening(object sender, CancelEventArgs e)
        {
            //if (dgvTable.SelectedRows.Count == 0)
            //{
            //    e.Cancel = true; // no row selected → cancel menu
            //    return;
            //}

            //// Get the type value from the selected row
            //string type = dgvTable.SelectedRows[0].Cells[2].Value.ToString();

            //// Show/hide menu items based on type
            //if (type == "Bool")
            //{
            //    cmsTableMenuBitOFF.Visible = true;
            //    cmsTableMenuBitON.Visible = true;
            //    cmsTableMenuDeleteRow.Visible = false;
            //    cmsTableMenuChangeData.Visible = false;
            //}
            //else if (type == "Int" || type == "Real")
            //{
            //    cmsTableMenuBitOFF.Visible = false;
            //    cmsTableMenuBitON.Visible = false;
            //    cmsTableMenuChangeData.Visible = true;
            //    cmsTableMenuDeleteRow.Visible = true;
            //}
            //else
            //{
            //    cmsTableMenuBitOFF.Visible = false;
            //    cmsTableMenuBitON.Visible = false;
            //    cmsTableMenuChangeData.Visible = true;
            //    cmsTableMenuDeleteRow.Visible = true;
            //}
            if (dgvTable.SelectedRows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            string type = dgvTable.SelectedRows[0].Cells[2].Value?.ToString();

            foreach (ToolStripItem item in cmsTableMenu.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    var allowedTypes = menuItem.Tag as string[];

                    // If tag is not set → keep it visible by default (optional)
                    if (allowedTypes == null)
                    {
                        menuItem.Visible = true;
                    }
                    else
                    {
                        menuItem.Visible = allowedTypes.Contains(type);
                    }
                }
            }
        }

        private void frmTableVersion_Load(object sender, EventArgs e)
        {
            cmsTableMenuBitON.Tag = new[] { "Bool" };
            cmsTableMenuBitOFF.Tag = new[] { "Bool" };
            cmsTableMenuChangeData.Tag = new[] { "Int", "Real","String" };
            cmsTableMenuDeleteRow.Tag = new[] { "Bool", "Int", "Real", "String" };
            dgv.DisableEditting(0);
            dgv.DisableEditting(1);
            dgv.DisableEditting(2);
            dgv.DisableEditting(3);
            dgvForceOutputTable.AddRowHeader("ON", "OFF");
            dgvForceOutput.Visible = false;


        }

        private void cmsTableMenuDeleteRow_Click(object sender, EventArgs e)
        {
            dgv.DeleteSelectedRows();
        }

        private void cmsTableMenuBitON_Click(object sender, EventArgs e)
        {
            if (_mcCommunication == null||!_mcCommunication.IsConnected)
            {
                MessageBox.Show("Check the Connection",
                                    "Not Connected",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                
            }
            else
            {

                byte[] frame;
                string[] data = new string[] { "1" };
                List<object> sendInfo;
                sendInfo = dgv.readRowData();
                ushort point = 1;
                switch (sendInfo[3].ToString().ToLower())
                {
                    case "write":
                        int convertedDeviceNumber = convertDeviceNumberFromOctToDecimal(sendInfo[0].ToString(), sendInfo[1].ToString());
                        frame = _mcCommunication.frameForWriting(sendInfo[0].ToString(), convertedDeviceNumber, 1, data);
                        _mcCommunication.SendFrame(frame);
                        _mcCommunication.getReturnFrame();
                        break;
                    case "read/write":
                        convertedDeviceNumber = convertDeviceNumberFromOctToDecimal(sendInfo[0].ToString(), sendInfo[1].ToString());
                        frame = _mcCommunication.frameForWriting(sendInfo[0].ToString(), convertedDeviceNumber, 1, data);
                        _mcCommunication.SendFrame(frame);
                        _mcCommunication.getReturnFrame();

                        byte[] respond;
                        List<string> dataL = new List<string>();

                        frame = _mcCommunication.frameForReading(sendInfo[0].ToString(), int.Parse(sendInfo[1].ToString()), (ushort)point);
                        _mcCommunication.SendFrame(frame);
                        respond = _mcCommunication.getReturnFrame();
                        dataL = _mcCommunication.RespondDecode(respond);
                        switch (dataL[0])
                        {
                            case "1":
                                dgv.UpdateRowValue(sendInfo[0].ToString(), sendInfo[1].ToString(), "dgvValueCol", "True");
                                break;
                            case "0":
                                dgv.UpdateRowValue(sendInfo[0].ToString(), sendInfo[1].ToString(), "dgvValueCol", "False");

                                break;
                        }
                        break;
                }

            }
        }
        private void setConnectionToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmConnectionInfo _frmConnectionInfo = new frmConnectionInfo();
            _frmConnectionInfo.Show();
        }

        private void tsMIConnect_Click(object sender, EventArgs e)
        {
            List<string> bitData = new List<string>();

            List<CheckBox> checkBoxes = new List<CheckBox>()
            { 
                chkY0,chkY1,chkY2,chkY3,chkY4,chkY5,chkY6,chkY7,chkY10,chkY11
            };

            int point = Properties.Settings.Default.Point;

            if (_mcCommunication == null)
            {
                _mcCommunication = new MCProtocol(Properties.Settings.Default.IP, Properties.Settings.Default.Port);
                _mcCommunication.Connect();
            }

            if (_mcCommunication.IsConnected) 
            {
                lblPLCName.Text = _mcCommunication.getNamePLC();
                bitData = readOutputFromPLC("Y", "0", point);

                for (int i = 0; i < point; i++)
                {
                    checkBoxes[i].Checked = (bitData[i] == "1");
                }
            }

            
        }

        private void tsMIDisconnect_Click(object sender, EventArgs e)
        {
            if (_mcCommunication != null)
            {
                _mcCommunication.Disconnect();
                _mcCommunication=null;
            }

            else
            {
                MessageBox.Show("Connection not created. Please connect",
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                return;
            }
            if (_mcCommunication==null)
            {
                lblPLCName.Text = "No PLC";
            }
        }

        private void cmsTableMenuBitOFF_Click(object sender, EventArgs e)
        {
            byte[] frame;
            string[] data = new string[] { "0" };
            List<object> sendInfo;
            sendInfo = dgv.readRowData();
            ushort point = 1;
            switch (sendInfo[3].ToString())
            {
                case "Write":
                    int convertedDeviceNumber = convertDeviceNumberFromOctToDecimal(sendInfo[0].ToString(), sendInfo[1].ToString());
                    frame = _mcCommunication.frameForWriting(sendInfo[0].ToString(), convertedDeviceNumber, 1, data);
                    _mcCommunication.SendFrame(frame);
                    _mcCommunication.getReturnFrame();
                    break;
                case "Read/Write":
                    convertedDeviceNumber = convertDeviceNumberFromOctToDecimal(sendInfo[0].ToString(), sendInfo[1].ToString());
                    frame = _mcCommunication.frameForWriting(sendInfo[0].ToString(), convertedDeviceNumber, 1, data);
                    _mcCommunication.SendFrame(frame);
                    _mcCommunication.getReturnFrame();

                    byte[] respond;
                    List<string> dataL = new List<string>();

                    frame = _mcCommunication.frameForReading(sendInfo[0].ToString(), int.Parse(sendInfo[1].ToString()), (ushort)point);
                    _mcCommunication.SendFrame(frame);
                    respond = _mcCommunication.getReturnFrame();
                    dataL = _mcCommunication.RespondDecode(respond);
                    switch (dataL[0])
                    {
                        case "1":
                            dgv.UpdateRowValue(sendInfo[0].ToString(), sendInfo[1].ToString(), "dgvValueCol","True");
                            break;
                        case "0":
                            dgv.UpdateRowValue(sendInfo[0].ToString(), sendInfo[1].ToString(), "dgvValueCol", "False");

                            break;
                    }
                    break;
            }
           
        }

        private void cmsTableMenuChangeData_Click(object sender, EventArgs e)
        {
            actionType = 1;
            frmAddAddress frm = new frmAddAddress(this);
            frm.Show();
            

        }

        private void btnTableRead_Click(object sender, EventArgs e)
        {
            byte[] frame;
            byte[] respond;
            List<string> data = new List<string>();
            //List<object> sendInfo;
            //sendInfo = dgv.readRowData();
            ushort point = 1;

            if(_mcCommunication == null || !_mcCommunication.IsConnected)
            {
                MessageBox.Show("Connection not created. Please connect",
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                return;
            }
            foreach (DataGridViewRow row in dgvTable.Rows)
            {

                var accessTypeCell = row.Cells["dgvAccessTypeCol"];
                var typeCell = row.Cells["dgvTypeCol"];
                var DeviceCell = row.Cells["dgvDeviceCol"];
                var DeviceNumberCell = row.Cells["dgvDeviceNumberCol"];
                var ValueCell = row.Cells["dgvValueCol"];



                if (accessTypeCell.Value == null || typeCell.Value == null)
                {
                    MessageBox.Show("Check the Access Type / Type value of each row",
                                    "Missing Value",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }
            
                switch (accessTypeCell.Value.ToString())
                {
                    case "Read":
                        switch (typeCell.Value.ToString().ToLower())
                        {
                            case "real":
                                byte[] respond3;
                                respond3 = _mcCommunication.ReadRealData(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()));
                                ValueCell.Value = MCUtility.ParseRealFromResponse(respond3).ToString();

                                break;

                            case "int":
                                frame = _mcCommunication.frameForReading(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), (ushort)point);
                                _mcCommunication.SendFrame(frame);
                                respond = _mcCommunication.getReturnFrame();
                                data = _mcCommunication.RespondDecode(respond);
                                if (data[0].StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                                    data[0] = data[0].Substring(2);
                                if (ushort.TryParse(data[0], System.Globalization.NumberStyles.HexNumber, null, out ushort number))
                                {
                                    ValueCell.Value = number.ToString();
                                }
                                //ValueCell.Value = data[0];
                                break;

                            case "bool":
                                frame = _mcCommunication.frameForReading(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), (ushort)point);
                                _mcCommunication.SendFrame(frame);
                                respond = _mcCommunication.getReturnFrame();
                                data = _mcCommunication.RespondDecode(respond);
                                switch (data[0])
                                {
                                    case "1":
                                        ValueCell.Value = "True";
                                        break;
                                    case "0":
                                        ValueCell.Value = "False";
                                        break;
                                }
                                break;
                            case "string":
                                ValueCell.Value = _mcCommunication.ReadStringData(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), 10);
                                break;
                            default:
                                MessageBox.Show($"Unsupported Type: {typeCell.Value}",
                                                "Error",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Error);
                                break;
                        }
                        break;

                    case "Write":
                        //switch (typeCell.Value.ToString().ToLower())
                        //{
                        //    case "real":
                        //        if (float.TryParse(ValueCell.Value.ToString(), out float floatVal))
                        //        {
                        //            _mcCommunication.WriteRealData(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), floatVal);
                        //        }
                        //        break;

                        //    case "int":
                        //        string[] dataS = new string[] { ValueCell.Value.ToString() };

                        //        if (int.TryParse(ValueCell.Value.ToString(), out int intVal))
                        //        {
                        //            frame = _mcCommunication.frameForWriting(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), 1, dataS);
                        //            _mcCommunication.SendFrame(frame);
                        //            _mcCommunication.getReturnFrame();
                        //        }
                        //        break;

                        //    case "bool":
                        //        if (ValueCell.Value ==null)
                        //        {
                        //            MessageBox.Show("Check the value of each row",
                        //            "Missing Value",
                        //            MessageBoxButtons.OK,
                        //            MessageBoxIcon.Warning);
                        //            return;

                        //        }
                        //        else
                        //        {
                        //            string[] dt = { ValueCell.Value.ToString() };
                        //            int convertedDeviceNumber = convertDeviceNumberFromOctToDecimal(DeviceCell.Value.ToString(), DeviceNumberCell.Value.ToString());
                        //            frame = _mcCommunication.frameForWriting(DeviceCell.Value.ToString(), convertedDeviceNumber, 1, dt);
                        //            _mcCommunication.SendFrame(frame);
                        //            _mcCommunication.getReturnFrame();
                        //            break;
                        //        }

                        //    default:
                        //        MessageBox.Show($"Unsupported Type: {typeCell.Value}",
                        //                        "Error",
                        //                        MessageBoxButtons.OK,
                        //                        MessageBoxIcon.Error);
                        //        break;
                        //}
                        //break;
                        break;
                    case "Read/Write":
                        //switch (typeCell.Value.ToString().ToLower())
                        //{
                        //    case "real":

                        //        if (float.TryParse(ValueCell.Value?.ToString(), out float writeRealVal))
                        //        {
                        //            _mcCommunication.WriteRealData(DeviceCell.Value.ToString(),
                        //                                           int.Parse(DeviceNumberCell.Value.ToString()),
                        //                                           writeRealVal);
                        //        }

                        //        // --- Then read back ---
                        //        byte[] respReal = _mcCommunication.ReadRealData(DeviceCell.Value.ToString(),
                        //                                                        int.Parse(DeviceNumberCell.Value.ToString()));
                        //        float realVal = MCUtility.ParseRealFromResponse(respReal);
                        //        ValueCell.Value = realVal.ToString();
                        //        break;

                        //    case "int":
                        //        // --- Write first ---
                        //        if (int.TryParse(ValueCell.Value?.ToString(), out int writeIntVal))
                        //        {
                        //            string[] dataS = { writeIntVal.ToString() };
                        //            frame = _mcCommunication.frameForWriting(DeviceCell.Value.ToString(),
                        //                                                     int.Parse(DeviceNumberCell.Value.ToString()),
                        //                                                     1,
                        //                                                     dataS);
                        //            _mcCommunication.SendFrame(frame);
                        //            _mcCommunication.getReturnFrame();
                        //        }

                        //        // --- Then read back ---
                        //        frame = _mcCommunication.frameForReading(DeviceCell.Value.ToString(),
                        //                                                 int.Parse(DeviceNumberCell.Value.ToString()),
                        //                                                 (ushort)point);
                        //        _mcCommunication.SendFrame(frame);
                        //        respond = _mcCommunication.getReturnFrame();
                        //        data = _mcCommunication.RespondDecode(respond);
                        //        if (data[0].StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                        //            data[0] = data[0].Substring(2);
                        //        if (ushort.TryParse(data[0],
                        //                            System.Globalization.NumberStyles.HexNumber,
                        //                            null,
                        //                            out ushort num))
                        //        {
                        //            ValueCell.Value = num.ToString();
                        //        }
                        //        break;

                        //    case "bool":
                        //        // --- Write first ---
                        //        if (ValueCell.Value != null)
                        //        {
                        //            string boolVal = (ValueCell.Value.ToString().ToLower() == "true" || ValueCell.Value.ToString() == "1") ? "1" : "0";
                        //            string[] dt = { boolVal };
                        //            int convertedDeviceNumber = convertDeviceNumberFromOctToDecimal(DeviceCell.Value.ToString(),
                        //                                                                            DeviceNumberCell.Value.ToString());
                        //            frame = _mcCommunication.frameForWriting(DeviceCell.Value.ToString(),
                        //                                                     convertedDeviceNumber,
                        //                                                     1,
                        //                                                     dt);
                        //            _mcCommunication.SendFrame(frame);
                        //            _mcCommunication.getReturnFrame();
                        //        }

                        //        // --- Then read back ---
                        //        frame = _mcCommunication.frameForReading(DeviceCell.Value.ToString(),
                        //                                                 int.Parse(DeviceNumberCell.Value.ToString()),
                        //                                                 (ushort)point);
                        //        _mcCommunication.SendFrame(frame);
                        //        respond = _mcCommunication.getReturnFrame();
                        //        data = _mcCommunication.RespondDecode(respond);

                        //        ValueCell.Value = (data[0] == "1") ? "True" : "False";
                        //        break;

                        //    default:
                        //        MessageBox.Show($"Unsupported Type: {typeCell.Value}",
                        //                        "Error",
                        //                        MessageBoxButtons.OK,
                        //                        MessageBoxIcon.Error);
                        //        break;
                        //}
                        //break;
                        switch (typeCell.Value.ToString().ToLower())
                        {
                            case "real":
                                byte[] respond4;
                                respond4 = _mcCommunication.ReadRealData(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()));
                                ValueCell.Value = MCUtility.ParseRealFromResponse(respond4).ToString();

                                break;

                            case "int":
                                frame = _mcCommunication.frameForReading(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), (ushort)point);
                                _mcCommunication.SendFrame(frame);
                                respond = _mcCommunication.getReturnFrame();
                                data = _mcCommunication.RespondDecode(respond);
                                if (data[0].StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                                    data[0] = data[0].Substring(2);
                                if (ushort.TryParse(data[0], System.Globalization.NumberStyles.HexNumber, null, out ushort number))
                                {
                                    ValueCell.Value = number.ToString();
                                }
                                //ValueCell.Value = data[0];
                                break;

                            case "bool":
                                frame = _mcCommunication.frameForReading(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), (ushort)point);
                                _mcCommunication.SendFrame(frame);
                                respond = _mcCommunication.getReturnFrame();
                                data = _mcCommunication.RespondDecode(respond);
                                switch (data[0])
                                {
                                    case "1":
                                        ValueCell.Value = "True";
                                        break;
                                    case "0":
                                        ValueCell.Value = "False";
                                        break;
                                }
                                break;
                            case "string":
                                ValueCell.Value = _mcCommunication.ReadStringData(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), 10);
                                break;
                            default:
                                MessageBox.Show($"Unsupported Type: {typeCell.Value}",
                                                "Error",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Error);
                                break;
                        }
                        break;

                    default:
                        MessageBox.Show("Invalid Access Type in row",
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                        return;
                }
            }
        }

        private void btnWriteTable_Click(object sender, EventArgs e)
        {
            byte[] frame;
            byte[] respond;
            List<string> data = new List<string>();
            //List<object> sendInfo;
            //sendInfo = dgv.readRowData();
            ushort point = 1;

            foreach (DataGridViewRow row in dgvTable.Rows)
            {

                var accessTypeCell = row.Cells["dgvAccessTypeCol"];
                var typeCell = row.Cells["dgvTypeCol"];
                var DeviceCell = row.Cells["dgvDeviceCol"];
                var DeviceNumberCell = row.Cells["dgvDeviceNumberCol"];
                var ValueCell = row.Cells["dgvValueCol"];



                if (accessTypeCell.Value == null || typeCell.Value == null)
                {
                    MessageBox.Show("Check the Access Type / Type value of each row",
                                    "Missing Value",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                switch (accessTypeCell.Value.ToString())
                {
                    case "Read":
                        break;

                    case "Write":
                        switch (typeCell.Value.ToString().ToLower())
                        {
                            case "real":
                                if (float.TryParse(ValueCell.Value.ToString(), out float floatVal))
                                {
                                    _mcCommunication.WriteRealData(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), floatVal);
                                }
                                break;

                            case "int":
                                string[] dataS = new string[] { ValueCell.Value.ToString() };

                                if (int.TryParse(ValueCell.Value.ToString(), out int intVal))
                                {
                                    frame = _mcCommunication.frameForWriting(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), 1, dataS);
                                    _mcCommunication.SendFrame(frame);
                                    _mcCommunication.getReturnFrame();
                                }
                                break;

                            case "bool":
                                if (ValueCell.Value == null)
                                {
                                    MessageBox.Show("Check the value of each row",
                                    "Missing Value",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                                    return;

                                }
                                else
                                {
                                    string[] dt = { ValueCell.Value.ToString() };
                                    switch (dt[0])
                                    {
                                        case "True":
                                            ValueCell.Value = "1";
                                            dt[0] = ValueCell.Value.ToString();
                                            break;
                                        case "False":
                                            ValueCell.Value = "0";
                                            dt[0] = ValueCell.Value.ToString();
                                            break;
                                        default:
                                            break;
                                    }
                                    int convertedDeviceNumber = convertDeviceNumberFromOctToDecimal(DeviceCell.Value.ToString(), DeviceNumberCell.Value.ToString());
                                    frame = _mcCommunication.frameForWriting(DeviceCell.Value.ToString(), convertedDeviceNumber, 1, dt);
                                    _mcCommunication.SendFrame(frame);
                                    _mcCommunication.getReturnFrame();
                                    break;
                                }
                            // with string type, the limit is set to 10 point (the string read in this application is limit to 10)
                            // when read, it will read 10 byte from the starting byte, so when writing, clear that whole 10 point to 
                            //ensure the read data is exact. For example, if in D20 exists a string "MORNING", if D20 overwrite with 
                            // "MODE", then from D20-D29 the string is MODEING, which will be return when read back
                            case "string":
                                string sendingString = ValueCell.Value.ToString();
                                int limitNumberOfPointForString = Properties.Settings.Default.limitPLCStringPoint;
                                string[] str = new string[limitNumberOfPointForString];
                                for (int i = 0; i< limitNumberOfPointForString; i++)
                                {
                                    str[i] = "0";
                                }
                                frame =_mcCommunication.frameForWriting(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()),(ushort)limitNumberOfPointForString, str);
                                _mcCommunication.SendFrame(frame);
                                _mcCommunication.getReturnFrame();
                                _mcCommunication.WriteStringData(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), sendingString);
                                break;
                            default:
                                MessageBox.Show($"Unsupported Type: {typeCell.Value}",
                                                "Error",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Error);
                                break;
                        }
                        break;

                    case "Read/Write":
                        switch (typeCell.Value.ToString().ToLower())
                        {
                            case "real":
                                if (float.TryParse(ValueCell.Value.ToString(), out float floatVal))
                                {
                                    _mcCommunication.WriteRealData(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), floatVal);
                                }
                                break;

                            case "int":
                                string[] dataS = new string[] { ValueCell.Value.ToString() };

                                if (int.TryParse(ValueCell.Value.ToString(), out int intVal))
                                {
                                    frame = _mcCommunication.frameForWriting(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), 1, dataS);
                                    _mcCommunication.SendFrame(frame);
                                    _mcCommunication.getReturnFrame();
                                }
                                break;

                            case "bool":
                                if (ValueCell.Value == null)
                                {
                                    MessageBox.Show("Check the value of each row",
                                    "Missing Value",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                                    return;

                                }
                                else
                                {
                                    string[] dt = { ValueCell.Value.ToString() };
                                    switch (dt[0].ToLower())
                                    {
                                        case "true":
                                            ValueCell.Value = "1";
                                            dt[0] = ValueCell.Value.ToString();
                                            break;
                                        case "false":
                                            ValueCell.Value = "0";
                                            dt[0] = ValueCell.Value.ToString();
                                            break;
                                        default:
                                            break;
                                    }
                                    int convertedDeviceNumber = convertDeviceNumberFromOctToDecimal(DeviceCell.Value.ToString(), DeviceNumberCell.Value.ToString());
                                    frame = _mcCommunication.frameForWriting(DeviceCell.Value.ToString(), convertedDeviceNumber, 1, dt);
                                    _mcCommunication.SendFrame(frame);
                                    _mcCommunication.getReturnFrame();
                                    break;
                                }

                            case "string":
                                string sendingString = ValueCell.Value.ToString();
                                int limitNumberOfPointForString = Properties.Settings.Default.limitPLCStringPoint;
                                string[] str = new string[limitNumberOfPointForString];
                                for (int i = 0; i < limitNumberOfPointForString; i++)
                                {
                                    str[i] = "0";
                                }
                                frame = _mcCommunication.frameForWriting(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), (ushort)limitNumberOfPointForString, str);
                                _mcCommunication.SendFrame(frame);
                                _mcCommunication.getReturnFrame();
                                _mcCommunication.WriteStringData(DeviceCell.Value.ToString(), int.Parse(DeviceNumberCell.Value.ToString()), sendingString);
                                break;
                            default:
                                MessageBox.Show($"Unsupported Type: {typeCell.Value}",
                                                "Error",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Error);
                                break;
                        }
                        break;

                    default:
                        MessageBox.Show("Invalid Access Type in row",
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                        return;
                }
            }
        }
        
        private void TsMIRun_Click(object sender, EventArgs e)
        {
            if (_mcCommunication == null || _mcCommunication.IsConnected == false ) 
            {
                MessageBox.Show("Please create connection to PLC first !",
                                        "Connection Require",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
            }
            else
                _mcCommunication.setStatePLC(true);

        }

        private void TsMIStop_Click(object sender, EventArgs e)
        {
            if (_mcCommunication == null || _mcCommunication.IsConnected == false)
            {
                MessageBox.Show("Please create connection to PLC first !",
                                       "Connection Require",
                                       MessageBoxButtons.OK,
                                       MessageBoxIcon.Error);
            }
            else
                _mcCommunication.setStatePLC(false);
        }

        private void dgvForceOutput_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvForceOutput.Columns[e.ColumnIndex] is DataGridViewCheckBoxColumn)
            {
                bool isChecked = Convert.ToBoolean(dgvForceOutput.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);

                if (isChecked)
                {
                    if (e.RowIndex == 0)    
                        dgvForceOutput.Rows[1].Cells[e.ColumnIndex].Value = false;
                    else if (e.RowIndex == 1)
                        dgvForceOutput.Rows[0].Cells[e.ColumnIndex].Value = false;

                    
                    string header = dgvForceOutput.Columns[e.ColumnIndex].HeaderText;
                    string deviceCode = "Y";
                    //int deviceNumber = int.Parse(header.Substring(1));
                    string deviceNumber = header.Substring(1);
                    int convertedDeviceNumber;
                    convertedDeviceNumber = convertDeviceNumberFromOctToDecimal(deviceCode, deviceNumber);


                    //Chi rieng voi ma dia chi la X va Y, phai chuyen deviceNumber cua no tu he 8 sang he 10
                    //if (deviceCode == "Y" || deviceCode == "X")
                    //{
                    //    // Interpret as octal
                    //    deviceNumber = Convert.ToInt32(numberPart, 8);
                    //}
                    //else
                    //{
                    //    // Normal decimal
                    //    deviceNumber = int.Parse(numberPart);
                    //}
                    
                    string[] dataString;
                    if (e.RowIndex == 0) // ON row
                        dataString = new string[] { "1" };
                    else                // OFF row
                        dataString = new string[] { "0" };

                    byte[] frame;
                    frame = _mcCommunication.frameForWriting(deviceCode, convertedDeviceNumber, 1, dataString);
                    _mcCommunication.SendFrame(frame);
                    _mcCommunication.getReturnFrame();
                }
            }
        }

        private void dgvForceOutput_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {

            if (dgvForceOutput.IsCurrentCellDirty)
            {
                dgvForceOutput.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void TsMIShowtable_Click(object sender, EventArgs e)
        {
            //dgvForceOutput.Visible = true;
            pnForceOutput.Visible = true;
        }

        private void TsMIHideTable_Click(object sender, EventArgs e)
        {
            //dgvForceOutput.Visible = false;
            pnForceOutput.Visible = false;

        }
        //chi dung ham convertDeviceNumberFromOctToDecimal khi xu ly deviceNumber cho cac deviceCode X va Y
        //(PLC mitsu Fx3G hieu y08 thanh y10, y09 thanh Y11 khi gui frame 3E dang byte sang plc)
        private int convertDeviceNumberFromOctToDecimal(string deviceCode,string deviceNumber)
        {
            int convertedDeviceNumber;

            if (deviceCode.ToLower() == "y")
            {
                convertedDeviceNumber = Convert.ToInt32(deviceNumber, 8);
                return convertedDeviceNumber;
            }
            else
                return int.Parse(deviceNumber);
            
        }

        public int getActionType()
        {
            return actionType;
        }
        public void changeAndUpdateValue(string deviceCode, string deviceNumber, object value)
        {
            dgv.UpdateRowValue(deviceCode, deviceNumber, "dgvValueCol", value);
            updateDataToPLC();
        }

        public List<object> getSelectedRowData()
        {
            List<object> sendInfo;
            sendInfo = dgv.readRowData();
            return sendInfo;
        }

        private void updateDataToPLC()
        {
            byte[] frame;
            List<object> sendInfo;
            sendInfo = dgv.readRowData();
            if (sendInfo[4] == null)
            {
                MessageBox.Show("Value is null. Please fill it in.",
                    "Missing Data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            string[] data = new string[] { sendInfo[4].ToString() };

            switch (sendInfo[2].ToString().ToLower())
            {
                case "int":
                    if (int.TryParse(sendInfo[4].ToString(), out int intVal))
                    {
                        frame = _mcCommunication.frameForWriting(sendInfo[0].ToString(), int.Parse(sendInfo[1].ToString()), 1, data);
                        _mcCommunication.SendFrame(frame);
                        _mcCommunication.getReturnFrame();
                    }
                    break;
                case "real":
                    if (float.TryParse(sendInfo[4].ToString(), out float floatVal))
                    {
                        _mcCommunication.WriteRealData(sendInfo[0].ToString(), int.Parse(sendInfo[1].ToString()), floatVal);
                    }
                    break;
                case "string":
                    string sendingString = sendInfo[4].ToString();
                    _mcCommunication.WriteStringData(sendInfo[0].ToString(), int.Parse(sendInfo[1].ToString()), sendingString);
                    break;
                default:
                    MessageBox.Show("Value or type is wrong. Please check again.",
                    "Input Info Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                    return;
            }

        }
        
        private void updateForceOutput(string deviceCode, CheckBox outputYcheckbox)
        {
            int deviceNumber = int.Parse(outputYcheckbox.Text.Substring(1));
            int convertedDeviceNumber;
            convertedDeviceNumber = convertDeviceNumberFromOctToDecimal(deviceCode, deviceNumber.ToString());
            //Chi rieng voi ma dia chi la X va Y, phai chuyen deviceNumber cua no tu he 8 sang he 10
            //if (deviceCode == "Y" || deviceCode == "X")
            //{
            //    // Interpret as octal
            //    deviceNumber = Convert.ToInt32(numberPart, 8);
            //}
            //else
            //{
            //    // Normal decimal
            //    deviceNumber = int.Parse(numberPart);
            //}

            string[] dataString;
            if (outputYcheckbox.Checked) 
                dataString = new string[] { "1" };
            else               
                dataString = new string[] { "0" };

            if (_mcCommunication == null || !_mcCommunication.IsConnected)
            {
                MessageBox.Show("Please create connection to PLC first !",
                                       "Connection Require",
                                       MessageBoxButtons.OK,
                                       MessageBoxIcon.Warning);
            }
            else
            {
                byte[] frame;
                frame = _mcCommunication.frameForWriting(deviceCode, convertedDeviceNumber, 1, dataString);
                _mcCommunication.SendFrame(frame);
                _mcCommunication.getReturnFrame();
            }  
        }

        private void chkY0_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateModeSelection.Checked)
                updateForceOutput(chkY0.Text[0].ToString(), chkY0);

        }

        private void chkY1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateModeSelection.Checked)
                updateForceOutput(chkY1.Text[0].ToString(), chkY1);

        }

        private void chkY2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateModeSelection.Checked)
                updateForceOutput(chkY2.Text[0].ToString(), chkY2);
        }

        private void chkY3_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateModeSelection.Checked)
                updateForceOutput(chkY3.Text[0].ToString(), chkY3);
        }

        private void chkY4_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateModeSelection.Checked)
                updateForceOutput(chkY4.Text[0].ToString(), chkY4);
        }

        private void chkY5_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateModeSelection.Checked)
                updateForceOutput(chkY5.Text[0].ToString(), chkY5);
        }

        private void chkY6_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateModeSelection.Checked)
                updateForceOutput(chkY6.Text[0].ToString(), chkY6);
        }

        private void chkY7_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateModeSelection.Checked)
                updateForceOutput(chkY7.Text[0].ToString(), chkY7);
        }

        private void chkY10_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateModeSelection.Checked)
                updateForceOutput(chkY10.Text[0].ToString(), chkY10);
        }

        private void chkY11_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateModeSelection.Checked)
                updateForceOutput(chkY11.Text[0].ToString(), chkY11);
        }

        private void chkUpdateModeSelection_CheckedChanged(object sender, EventArgs e)
        {
            btnUpdateBatchOutput.Enabled = !chkUpdateModeSelection.Checked;
        }

        private void btnUpdateBatchOutput_Click(object sender, EventArgs e)
        {
            List<CheckBox> outputState = new List<CheckBox>()
            {
                chkY0,chkY1,chkY2,chkY3,chkY4,chkY5,chkY6,chkY7,chkY10,chkY11
            };
            int point = outputState.Count;
            string[] data = new string[point];
            byte[] frame;
            for (int i = 0; i < point; i++)
            {
                if (outputState[i].Checked)
                    data[i] = "1";
                else data[i] = "0";
            }

            if (_mcCommunication == null || !_mcCommunication.IsConnected) 
            {
                MessageBox.Show("Please create connection to PLC first !",
                                       "Connection Require",
                                       MessageBoxButtons.OK,
                                       MessageBoxIcon.Warning);
            }
            else
            {
                frame = _mcCommunication.frameForWriting("Y", 0, (ushort)point, data);
                _mcCommunication.SendFrame(frame);
                _mcCommunication.getReturnFrame();
            }
                
            
        }

        private void dgvForceOutput_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        //using this method to read data from PLC, in this case, read all Y address from y0 to y11 after pressing connect
        //dung de doc du lieu tu PLC, trong form nay, doc tat ca gia tri Y tu y0 den y11 sau khi nhan connect trong connection setting
        //->connect/disconnect->connect
        private List<string> readOutputFromPLC(string deviceCode, string deviceNumber, int point )
        {
            byte[] frame;
            byte[] respond;
            List<string> data = new List<string>();
            frame = _mcCommunication.frameForReading(deviceCode, int.Parse(deviceNumber), (ushort)point);
            _mcCommunication.SendFrame(frame);
            respond = _mcCommunication.getReturnFrame();
            data = _mcCommunication.RespondDecode(respond);

            return data;
        }
       
    }
}
