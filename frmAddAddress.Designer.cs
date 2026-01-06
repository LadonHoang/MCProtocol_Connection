namespace MCProtocol_Connection
{
    partial class frmAddAddress
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtDeviceNumber = new System.Windows.Forms.TextBox();
            this.cbbRegister = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbDataType = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.cbbAccess = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblValue = new System.Windows.Forms.Label();
            this.txtValue = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtDeviceNumber
            // 
            this.txtDeviceNumber.Location = new System.Drawing.Point(129, 53);
            this.txtDeviceNumber.Name = "txtDeviceNumber";
            this.txtDeviceNumber.Size = new System.Drawing.Size(75, 22);
            this.txtDeviceNumber.TabIndex = 23;
            this.txtDeviceNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDeviceNumber_KeyPress);
            // 
            // cbbRegister
            // 
            this.cbbRegister.FormattingEnabled = true;
            this.cbbRegister.Items.AddRange(new object[] {
            "M",
            "D",
            "Y"});
            this.cbbRegister.Location = new System.Drawing.Point(129, 23);
            this.cbbRegister.Name = "cbbRegister";
            this.cbbRegister.Size = new System.Drawing.Size(59, 24);
            this.cbbRegister.TabIndex = 22;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(64, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 16);
            this.label3.TabIndex = 21;
            this.label3.Text = "Device:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 16);
            this.label1.TabIndex = 25;
            this.label1.Text = "Device number:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(75, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 16);
            this.label2.TabIndex = 26;
            this.label2.Text = "Type:";
            // 
            // cbbDataType
            // 
            this.cbbDataType.FormattingEnabled = true;
            this.cbbDataType.Items.AddRange(new object[] {
            "Bool",
            "Real",
            "Int",
            "String"});
            this.cbbDataType.Location = new System.Drawing.Point(129, 81);
            this.cbbDataType.Name = "cbbDataType";
            this.cbbDataType.Size = new System.Drawing.Size(59, 24);
            this.cbbDataType.TabIndex = 27;
            this.cbbDataType.SelectedIndexChanged += new System.EventHandler(this.cbbDataType_SelectedIndexChanged);
            // 
            // btnSave
            // 
            this.btnSave.AutoSize = true;
            this.btnSave.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(221, 23);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(116, 30);
            this.btnSave.TabIndex = 28;
            this.btnSave.Text = "Save To Table";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cbbAccess
            // 
            this.cbbAccess.FormattingEnabled = true;
            this.cbbAccess.Items.AddRange(new object[] {
            "Read",
            "Write",
            "Read/Write"});
            this.cbbAccess.Location = new System.Drawing.Point(129, 111);
            this.cbbAccess.Name = "cbbAccess";
            this.cbbAccess.Size = new System.Drawing.Size(59, 24);
            this.cbbAccess.TabIndex = 30;
            this.cbbAccess.SelectedIndexChanged += new System.EventHandler(this.cbbAccess_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(64, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 16);
            this.label4.TabIndex = 29;
            this.label4.Text = "Access: ";
            // 
            // lblValue
            // 
            this.lblValue.AutoSize = true;
            this.lblValue.Enabled = false;
            this.lblValue.Location = new System.Drawing.Point(72, 146);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(45, 16);
            this.lblValue.TabIndex = 31;
            this.lblValue.Text = "Value:";
            // 
            // txtValue
            // 
            this.txtValue.Enabled = false;
            this.txtValue.Location = new System.Drawing.Point(129, 143);
            this.txtValue.Name = "txtValue";
            this.txtValue.Size = new System.Drawing.Size(75, 22);
            this.txtValue.TabIndex = 50;
            this.txtValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // frmAddAddress
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(368, 194);
            this.Controls.Add(this.txtValue);
            this.Controls.Add(this.lblValue);
            this.Controls.Add(this.cbbAccess);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cbbDataType);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDeviceNumber);
            this.Controls.Add(this.cbbRegister);
            this.Controls.Add(this.label3);
            this.Name = "frmAddAddress";
            this.Text = "Add New Address";
            this.Load += new System.EventHandler(this.frmAddAddress_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtDeviceNumber;
        private System.Windows.Forms.ComboBox cbbRegister;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbDataType;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cbbAccess;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.TextBox txtValue;
    }
}