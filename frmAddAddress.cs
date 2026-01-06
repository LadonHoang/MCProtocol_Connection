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
    public partial class frmAddAddress : Form
    {
        private frmTableVersion _tableForm;
        public frmAddAddress(frmTableVersion tableForm)
        {
            InitializeComponent();
            _tableForm = tableForm;
            cbbRegister.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbDataType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbAccess.DropDownStyle = ComboBoxStyle.DropDownList;
            switch (_tableForm.getActionType())
            {
                case 0:
                    this.Text = "Add New Address";
                    break;
                case 1:
                    this.Text = "Change Data";
                    List<object> _receivedRowData = _tableForm.getSelectedRowData();
                    cbbRegister.Text = _receivedRowData[0].ToString();
                    txtDeviceNumber.Text = _receivedRowData[1].ToString();
                    cbbDataType.Text = _receivedRowData[2].ToString();
                    cbbAccess.Text = _receivedRowData[3].ToString();    
                    txtValue.Text = _receivedRowData[4].ToString();
                    break;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtValue.Text != "")
            {
                switch (_tableForm.getActionType())
                {
                    case 0:
                        switch (cbbAccess.Text.ToLower())
                        {
                            case "read":
                                _tableForm.AddRow(cbbRegister.Text, txtDeviceNumber.Text, cbbDataType.Text, cbbAccess.Text);
                                break;
                            case "write":
                                _tableForm.AddRow(cbbRegister.Text, txtDeviceNumber.Text, cbbDataType.Text, cbbAccess.Text, txtValue.Text);
                                break;
                            case "read/write":
                                _tableForm.AddRow(cbbRegister.Text, txtDeviceNumber.Text, cbbDataType.Text, cbbAccess.Text, txtValue.Text);
                                break;
                        }
                        break;
                    case 1:
                        _tableForm.changeAndUpdateValue(cbbRegister.Text, txtDeviceNumber.Text, txtValue.Text);
                        break;
                }
            }
            else
            {
                if (txtValue.Visible == true)
                {
                    MessageBox.Show("Check the value",
                                "Missing Value",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                    return;
                }
                _tableForm.AddRow(cbbRegister.Text, txtDeviceNumber.Text, cbbDataType.Text, cbbAccess.Text, txtValue.Text);

            }
        }

        private void txtDeviceNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cbbAccess_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbbAccess.Text)
            {
                case "Read":
                    txtValue.Enabled = false;
                    lblValue.Enabled = false;
                    txtValue.Visible = false;
                    lblValue.Visible = false;
                    break;
                case "Write":
                    txtValue.Enabled = true;
                    lblValue.Enabled = true;
                    txtValue.Visible = true;
                    lblValue.Visible = true;
                    break;
                case "Read/Write":
                    txtValue.Enabled = true;
                    lblValue.Enabled = true;
                    txtValue.Visible = true;
                    lblValue.Visible = true;
                    break;
            }
        }

        private void frmAddAddress_Load(object sender, EventArgs e)
        {

        }

        private void cbbDataType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbDataType.Text.ToLower() == "bool")
            {
                txtValue.Text = "0"; // default
                txtValue.MaxLength = 1;
            }
            else
            {
                txtValue.MaxLength = 100; // or whatever you need for numbers/strings
            }
        }

        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbbDataType.Text.ToLower() == "bool")
            {
                // Only allow digits
                if (!char.IsControl(e.KeyChar) && e.KeyChar != '0' && e.KeyChar != '1')
                {
                    e.Handled = true; // block other input
                }
            }   
        }
    }
}
