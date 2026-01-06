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
    public partial class frmConnectionInfo : Form
    {

        public frmConnectionInfo()
        {
            InitializeComponent();
        }

        private void ConnectionInfo_Load(object sender, EventArgs e)
        {
            txtIP.Text = Properties.Settings.Default.IP;
            txtPort.Text=Properties.Settings.Default.Port.ToString();
        }

        private void btnSetConnectionInfo_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.IP = txtIP.Text;
            Properties.Settings.Default.Port = int.Parse(txtPort.Text);

            Properties.Settings.Default.Save(); // <-- persist values

            MessageBox.Show(
            $"Settings updated:\nIP = {Properties.Settings.Default.IP}\nPort = {Properties.Settings.Default.Port}",
            "Information",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
            // Close the form after confirmation
            this.Close();

        }
    }
}
