namespace MCProtocol_Connection
{
    partial class frmMain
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
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnReadData = new System.Windows.Forms.Button();
            this.btnWriteData = new System.Windows.Forms.Button();
            this.lblPLCName = new System.Windows.Forms.Label();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.lblRealNumber = new System.Windows.Forms.Label();
            this.btnTest = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbRegister = new System.Windows.Forms.ComboBox();
            this.btnWriteCustom = new System.Windows.Forms.Button();
            this.txtDeviceNumber = new System.Windows.Forms.TextBox();
            this.txtValue = new System.Windows.Forms.TextBox();
            this.txtData1 = new System.Windows.Forms.TextBox();
            this.txtUpperDeviceNumber = new System.Windows.Forms.TextBox();
            this.cbbRegister1 = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtLowerDeviceNumber = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btnWriteBatch = new System.Windows.Forms.Button();
            this.btnTestRespond = new System.Windows.Forms.Button();
            this.txtLastReadAddress = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtStartReadAddress = new System.Windows.Forms.TextBox();
            this.cbbRegister2 = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.lblAddress1 = new System.Windows.Forms.Label();
            this.lblAddress2 = new System.Windows.Forms.Label();
            this.lblAddress3 = new System.Windows.Forms.Label();
            this.lblAddress4 = new System.Windows.Forms.Label();
            this.lblValue4 = new System.Windows.Forms.Label();
            this.lblValue3 = new System.Windows.Forms.Label();
            this.lblValue2 = new System.Windows.Forms.Label();
            this.lblValue1 = new System.Windows.Forms.Label();
            this.btnReadBatch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnReadReal = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtAddressReal = new System.Windows.Forms.TextBox();
            this.cbbRegisterReal = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.chkBHexToWord = new System.Windows.Forms.CheckBox();
            this.btnMoveVer = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(17, 12);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(95, 35);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Location = new System.Drawing.Point(17, 69);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(95, 35);
            this.btnDisconnect.TabIndex = 1;
            this.btnDisconnect.Text = "Disconnect";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // btnReadData
            // 
            this.btnReadData.Location = new System.Drawing.Point(675, 305);
            this.btnReadData.Name = "btnReadData";
            this.btnReadData.Size = new System.Drawing.Size(113, 35);
            this.btnReadData.TabIndex = 6;
            this.btnReadData.Text = "Read Data";
            this.btnReadData.UseVisualStyleBackColor = true;
            this.btnReadData.Click += new System.EventHandler(this.btnReadData_Click);
            // 
            // btnWriteData
            // 
            this.btnWriteData.Location = new System.Drawing.Point(675, 354);
            this.btnWriteData.Name = "btnWriteData";
            this.btnWriteData.Size = new System.Drawing.Size(113, 35);
            this.btnWriteData.TabIndex = 7;
            this.btnWriteData.Text = "Write Data";
            this.btnWriteData.UseVisualStyleBackColor = true;
            this.btnWriteData.Click += new System.EventHandler(this.btnWriteData_Click);
            // 
            // lblPLCName
            // 
            this.lblPLCName.AutoSize = true;
            this.lblPLCName.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPLCName.Location = new System.Drawing.Point(12, 422);
            this.lblPLCName.Name = "lblPLCName";
            this.lblPLCName.Size = new System.Drawing.Size(121, 19);
            this.lblPLCName.TabIndex = 8;
            this.lblPLCName.Text = "Unknown PLC ";
            // 
            // btnRun
            // 
            this.btnRun.Location = new System.Drawing.Point(158, 12);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(93, 35);
            this.btnRun.TabIndex = 9;
            this.btnRun.Text = "RUN";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(158, 69);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(93, 35);
            this.btnStop.TabIndex = 10;
            this.btnStop.Text = "STOP";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(410, 336);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 16);
            this.label4.TabIndex = 12;
            this.label4.Text = "Real Number:";
            // 
            // lblRealNumber
            // 
            this.lblRealNumber.AutoSize = true;
            this.lblRealNumber.Location = new System.Drawing.Point(547, 336);
            this.lblRealNumber.Name = "lblRealNumber";
            this.lblRealNumber.Size = new System.Drawing.Size(79, 16);
            this.lblRealNumber.TabIndex = 13;
            this.lblRealNumber.Text = "Real is here";
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(605, 403);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(113, 35);
            this.btnTest.TabIndex = 14;
            this.btnTest.Text = "Test Float CVT";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(292, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 16);
            this.label3.TabIndex = 16;
            this.label3.Text = "Register:";
            // 
            // cbbRegister
            // 
            this.cbbRegister.FormattingEnabled = true;
            this.cbbRegister.Items.AddRange(new object[] {
            "M",
            "D",
            "Y"});
            this.cbbRegister.Location = new System.Drawing.Point(359, 34);
            this.cbbRegister.Name = "cbbRegister";
            this.cbbRegister.Size = new System.Drawing.Size(59, 24);
            this.cbbRegister.TabIndex = 17;
            // 
            // btnWriteCustom
            // 
            this.btnWriteCustom.Location = new System.Drawing.Point(675, 17);
            this.btnWriteCustom.Name = "btnWriteCustom";
            this.btnWriteCustom.Size = new System.Drawing.Size(113, 35);
            this.btnWriteCustom.TabIndex = 18;
            this.btnWriteCustom.Text = "Write Custom";
            this.btnWriteCustom.UseVisualStyleBackColor = true;
            this.btnWriteCustom.Click += new System.EventHandler(this.btnWriteCustom_Click);
            // 
            // txtDeviceNumber
            // 
            this.txtDeviceNumber.Location = new System.Drawing.Point(424, 35);
            this.txtDeviceNumber.Name = "txtDeviceNumber";
            this.txtDeviceNumber.Size = new System.Drawing.Size(75, 22);
            this.txtDeviceNumber.TabIndex = 19;
            this.txtDeviceNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDeviceNumber_KeyPress);
            // 
            // txtValue
            // 
            this.txtValue.Location = new System.Drawing.Point(505, 35);
            this.txtValue.Name = "txtValue";
            this.txtValue.Size = new System.Drawing.Size(62, 22);
            this.txtValue.TabIndex = 20;
            this.txtValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // txtData1
            // 
            this.txtData1.Location = new System.Drawing.Point(359, 196);
            this.txtData1.Name = "txtData1";
            this.txtData1.Size = new System.Drawing.Size(62, 22);
            this.txtData1.TabIndex = 24;
            this.txtData1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtData1_KeyPress);
            // 
            // txtUpperDeviceNumber
            // 
            this.txtUpperDeviceNumber.Location = new System.Drawing.Point(359, 130);
            this.txtUpperDeviceNumber.Name = "txtUpperDeviceNumber";
            this.txtUpperDeviceNumber.Size = new System.Drawing.Size(75, 22);
            this.txtUpperDeviceNumber.TabIndex = 23;
            this.txtUpperDeviceNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUpperDeviceNumber_KeyPress);
            // 
            // cbbRegister1
            // 
            this.cbbRegister1.FormattingEnabled = true;
            this.cbbRegister1.Items.AddRange(new object[] {
            "M",
            "D",
            "Y"});
            this.cbbRegister1.Location = new System.Drawing.Point(359, 95);
            this.cbbRegister1.Name = "cbbRegister1";
            this.cbbRegister1.Size = new System.Drawing.Size(59, 24);
            this.cbbRegister1.TabIndex = 22;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(292, 99);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 16);
            this.label5.TabIndex = 21;
            this.label5.Text = "Register:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(292, 69);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 16);
            this.label6.TabIndex = 25;
            this.label6.Text = "Write in batch:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(292, 133);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 16);
            this.label7.TabIndex = 26;
            this.label7.Text = "From:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(292, 164);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(27, 16);
            this.label8.TabIndex = 27;
            this.label8.Text = "To:";
            // 
            // txtLowerDeviceNumber
            // 
            this.txtLowerDeviceNumber.Location = new System.Drawing.Point(359, 161);
            this.txtLowerDeviceNumber.Name = "txtLowerDeviceNumber";
            this.txtLowerDeviceNumber.Size = new System.Drawing.Size(75, 22);
            this.txtLowerDeviceNumber.TabIndex = 28;
            this.txtLowerDeviceNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLowerDeviceNumber_KeyPress);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(292, 199);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(39, 16);
            this.label9.TabIndex = 29;
            this.label9.Text = "Data:";
            // 
            // btnWriteBatch
            // 
            this.btnWriteBatch.Location = new System.Drawing.Point(675, 76);
            this.btnWriteBatch.Name = "btnWriteBatch";
            this.btnWriteBatch.Size = new System.Drawing.Size(113, 35);
            this.btnWriteBatch.TabIndex = 30;
            this.btnWriteBatch.Text = "Write Batch";
            this.btnWriteBatch.UseVisualStyleBackColor = true;
            this.btnWriteBatch.Click += new System.EventHandler(this.btnWriteBatch_Click);
            // 
            // btnTestRespond
            // 
            this.btnTestRespond.Location = new System.Drawing.Point(412, 403);
            this.btnTestRespond.Name = "btnTestRespond";
            this.btnTestRespond.Size = new System.Drawing.Size(113, 35);
            this.btnTestRespond.TabIndex = 31;
            this.btnTestRespond.Text = "Test respond";
            this.btnTestRespond.UseVisualStyleBackColor = true;
            this.btnTestRespond.Click += new System.EventHandler(this.btnTestRespond_Click);
            // 
            // txtLastReadAddress
            // 
            this.txtLastReadAddress.Location = new System.Drawing.Point(86, 298);
            this.txtLastReadAddress.Name = "txtLastReadAddress";
            this.txtLastReadAddress.Size = new System.Drawing.Size(75, 22);
            this.txtLastReadAddress.TabIndex = 39;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 301);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 16);
            this.label2.TabIndex = 38;
            this.label2.Text = "To:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(19, 270);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(41, 16);
            this.label10.TabIndex = 37;
            this.label10.Text = "From:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(19, 206);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(93, 16);
            this.label11.TabIndex = 36;
            this.label11.Text = "Read in batch:";
            // 
            // txtStartReadAddress
            // 
            this.txtStartReadAddress.Location = new System.Drawing.Point(86, 267);
            this.txtStartReadAddress.Name = "txtStartReadAddress";
            this.txtStartReadAddress.Size = new System.Drawing.Size(75, 22);
            this.txtStartReadAddress.TabIndex = 34;
            // 
            // cbbRegister2
            // 
            this.cbbRegister2.FormattingEnabled = true;
            this.cbbRegister2.Items.AddRange(new object[] {
            "M",
            "D",
            "Y"});
            this.cbbRegister2.Location = new System.Drawing.Point(86, 232);
            this.cbbRegister2.Name = "cbbRegister2";
            this.cbbRegister2.Size = new System.Drawing.Size(59, 24);
            this.cbbRegister2.TabIndex = 33;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(19, 236);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(61, 16);
            this.label12.TabIndex = 32;
            this.label12.Text = "Register:";
            // 
            // lblAddress1
            // 
            this.lblAddress1.AutoSize = true;
            this.lblAddress1.Location = new System.Drawing.Point(207, 235);
            this.lblAddress1.Name = "lblAddress1";
            this.lblAddress1.Size = new System.Drawing.Size(101, 16);
            this.lblAddress1.TabIndex = 40;
            this.lblAddress1.Text = "Address is here";
            // 
            // lblAddress2
            // 
            this.lblAddress2.AutoSize = true;
            this.lblAddress2.Location = new System.Drawing.Point(207, 267);
            this.lblAddress2.Name = "lblAddress2";
            this.lblAddress2.Size = new System.Drawing.Size(101, 16);
            this.lblAddress2.TabIndex = 41;
            this.lblAddress2.Text = "Address is here";
            // 
            // lblAddress3
            // 
            this.lblAddress3.AutoSize = true;
            this.lblAddress3.Location = new System.Drawing.Point(207, 304);
            this.lblAddress3.Name = "lblAddress3";
            this.lblAddress3.Size = new System.Drawing.Size(101, 16);
            this.lblAddress3.TabIndex = 42;
            this.lblAddress3.Text = "Address is here";
            // 
            // lblAddress4
            // 
            this.lblAddress4.AutoSize = true;
            this.lblAddress4.Location = new System.Drawing.Point(207, 335);
            this.lblAddress4.Name = "lblAddress4";
            this.lblAddress4.Size = new System.Drawing.Size(101, 16);
            this.lblAddress4.TabIndex = 43;
            this.lblAddress4.Text = "Address is here";
            // 
            // lblValue4
            // 
            this.lblValue4.AutoSize = true;
            this.lblValue4.Location = new System.Drawing.Point(314, 336);
            this.lblValue4.Name = "lblValue4";
            this.lblValue4.Size = new System.Drawing.Size(79, 16);
            this.lblValue4.TabIndex = 47;
            this.lblValue4.Text = "Data is here";
            // 
            // lblValue3
            // 
            this.lblValue3.AutoSize = true;
            this.lblValue3.Location = new System.Drawing.Point(314, 305);
            this.lblValue3.Name = "lblValue3";
            this.lblValue3.Size = new System.Drawing.Size(79, 16);
            this.lblValue3.TabIndex = 46;
            this.lblValue3.Text = "Data is here";
            // 
            // lblValue2
            // 
            this.lblValue2.AutoSize = true;
            this.lblValue2.Location = new System.Drawing.Point(314, 268);
            this.lblValue2.Name = "lblValue2";
            this.lblValue2.Size = new System.Drawing.Size(79, 16);
            this.lblValue2.TabIndex = 45;
            this.lblValue2.Text = "Data is here";
            // 
            // lblValue1
            // 
            this.lblValue1.AutoSize = true;
            this.lblValue1.Location = new System.Drawing.Point(314, 236);
            this.lblValue1.Name = "lblValue1";
            this.lblValue1.Size = new System.Drawing.Size(79, 16);
            this.lblValue1.TabIndex = 44;
            this.lblValue1.Text = "Data is here";
            // 
            // btnReadBatch
            // 
            this.btnReadBatch.Location = new System.Drawing.Point(675, 142);
            this.btnReadBatch.Name = "btnReadBatch";
            this.btnReadBatch.Size = new System.Drawing.Size(113, 35);
            this.btnReadBatch.TabIndex = 48;
            this.btnReadBatch.Text = "Read Batch";
            this.btnReadBatch.UseVisualStyleBackColor = true;
            this.btnReadBatch.Click += new System.EventHandler(this.btnReadBatch_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(292, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 16);
            this.label1.TabIndex = 49;
            this.label1.Text = "Write custom:";
            // 
            // btnReadReal
            // 
            this.btnReadReal.Location = new System.Drawing.Point(675, 196);
            this.btnReadReal.Name = "btnReadReal";
            this.btnReadReal.Size = new System.Drawing.Size(113, 35);
            this.btnReadReal.TabIndex = 50;
            this.btnReadReal.Text = "Read Real";
            this.btnReadReal.UseVisualStyleBackColor = true;
            this.btnReadReal.Click += new System.EventHandler(this.btnReadReal_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(409, 304);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(61, 16);
            this.label13.TabIndex = 55;
            this.label13.Text = "Address:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(409, 240);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(70, 16);
            this.label14.TabIndex = 54;
            this.label14.Text = "Read real:";
            // 
            // txtAddressReal
            // 
            this.txtAddressReal.Location = new System.Drawing.Point(476, 301);
            this.txtAddressReal.Name = "txtAddressReal";
            this.txtAddressReal.Size = new System.Drawing.Size(75, 22);
            this.txtAddressReal.TabIndex = 53;
            // 
            // cbbRegisterReal
            // 
            this.cbbRegisterReal.FormattingEnabled = true;
            this.cbbRegisterReal.Items.AddRange(new object[] {
            "M",
            "D",
            "Y"});
            this.cbbRegisterReal.Location = new System.Drawing.Point(476, 266);
            this.cbbRegisterReal.Name = "cbbRegisterReal";
            this.cbbRegisterReal.Size = new System.Drawing.Size(59, 24);
            this.cbbRegisterReal.TabIndex = 52;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(409, 270);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(61, 16);
            this.label15.TabIndex = 51;
            this.label15.Text = "Register:";
            // 
            // chkBHexToWord
            // 
            this.chkBHexToWord.AutoSize = true;
            this.chkBHexToWord.Location = new System.Drawing.Point(22, 354);
            this.chkBHexToWord.Name = "chkBHexToWord";
            this.chkBHexToWord.Size = new System.Drawing.Size(109, 20);
            this.chkBHexToWord.TabIndex = 56;
            this.chkBHexToWord.Text = "Hex To Word";
            this.chkBHexToWord.UseVisualStyleBackColor = true;
            this.chkBHexToWord.CheckedChanged += new System.EventHandler(this.chkBHexToWord_CheckedChanged);
            // 
            // btnMoveVer
            // 
            this.btnMoveVer.AutoSize = true;
            this.btnMoveVer.Location = new System.Drawing.Point(17, 124);
            this.btnMoveVer.Name = "btnMoveVer";
            this.btnMoveVer.Size = new System.Drawing.Size(98, 35);
            this.btnMoveVer.TabIndex = 57;
            this.btnMoveVer.Text = "Move to table";
            this.btnMoveVer.UseVisualStyleBackColor = true;
            this.btnMoveVer.Click += new System.EventHandler(this.btnMoveVer_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 509);
            this.Controls.Add(this.btnMoveVer);
            this.Controls.Add(this.chkBHexToWord);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtAddressReal);
            this.Controls.Add(this.cbbRegisterReal);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.btnReadReal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnReadBatch);
            this.Controls.Add(this.lblValue4);
            this.Controls.Add(this.lblValue3);
            this.Controls.Add(this.lblValue2);
            this.Controls.Add(this.lblValue1);
            this.Controls.Add(this.lblAddress4);
            this.Controls.Add(this.lblAddress3);
            this.Controls.Add(this.lblAddress2);
            this.Controls.Add(this.lblAddress1);
            this.Controls.Add(this.txtLastReadAddress);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtStartReadAddress);
            this.Controls.Add(this.cbbRegister2);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.btnTestRespond);
            this.Controls.Add(this.btnWriteBatch);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtLowerDeviceNumber);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtData1);
            this.Controls.Add(this.txtUpperDeviceNumber);
            this.Controls.Add(this.cbbRegister1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtValue);
            this.Controls.Add(this.txtDeviceNumber);
            this.Controls.Add(this.btnWriteCustom);
            this.Controls.Add(this.cbbRegister);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.lblRealNumber);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.lblPLCName);
            this.Controls.Add(this.btnWriteData);
            this.Controls.Add(this.btnReadData);
            this.Controls.Add(this.btnDisconnect);
            this.Controls.Add(this.btnConnect);
            this.Name = "frmMain";
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnReadData;
        private System.Windows.Forms.Button btnWriteData;
        private System.Windows.Forms.Label lblPLCName;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblRealNumber;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbbRegister;
        private System.Windows.Forms.Button btnWriteCustom;
        private System.Windows.Forms.TextBox txtDeviceNumber;
        private System.Windows.Forms.TextBox txtValue;
        private System.Windows.Forms.TextBox txtData1;
        private System.Windows.Forms.TextBox txtUpperDeviceNumber;
        private System.Windows.Forms.ComboBox cbbRegister1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtLowerDeviceNumber;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnWriteBatch;
        private System.Windows.Forms.Button btnTestRespond;
        private System.Windows.Forms.TextBox txtLastReadAddress;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtStartReadAddress;
        private System.Windows.Forms.ComboBox cbbRegister2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblAddress1;
        private System.Windows.Forms.Label lblAddress2;
        private System.Windows.Forms.Label lblAddress3;
        private System.Windows.Forms.Label lblAddress4;
        private System.Windows.Forms.Label lblValue4;
        private System.Windows.Forms.Label lblValue3;
        private System.Windows.Forms.Label lblValue2;
        private System.Windows.Forms.Label lblValue1;
        private System.Windows.Forms.Button btnReadBatch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnReadReal;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtAddressReal;
        private System.Windows.Forms.ComboBox cbbRegisterReal;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.CheckBox chkBHexToWord;
        private System.Windows.Forms.Button btnMoveVer;
    }
}

