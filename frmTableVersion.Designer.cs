namespace MCProtocol_Connection
{
    partial class frmTableVersion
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTableVersion));
            this.dgvTable = new System.Windows.Forms.DataGridView();
            this.dgvDeviceCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDeviceNumberCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTypeCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAccessTypeCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvValueCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnTableRead = new System.Windows.Forms.Button();
            this.btnAddAddress = new System.Windows.Forms.Button();
            this.cmsTableMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsTableMenuDeleteRow = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsTableMenuBitON = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsTableMenuBitOFF = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsTableMenuChangeData = new System.Windows.Forms.ToolStripMenuItem();
            this.tsMainMenu = new System.Windows.Forms.ToolStrip();
            this.tsDDSetup1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.setConnectionToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.connectDisconnectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsMIConnect = new System.Windows.Forms.ToolStripMenuItem();
            this.tsMIDisconnect = new System.Windows.Forms.ToolStripMenuItem();
            this.oNOFFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.TsMIRun = new System.Windows.Forms.ToolStripMenuItem();
            this.TsMIStop = new System.Windows.Forms.ToolStripMenuItem();
            this.TsMIForceOutput = new System.Windows.Forms.ToolStripMenuItem();
            this.TsMIShowtable = new System.Windows.Forms.ToolStripMenuItem();
            this.TsMIHideTable = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvForceOutput = new System.Windows.Forms.DataGridView();
            this.dgvY0Output = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvY01Output = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvY2Output = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvY3Output = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvY4Output = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvY5Output = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvY6Output = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvY7Output = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvY10Output = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvY1Output = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.pnForceOutput = new System.Windows.Forms.Panel();
            this.btnUpdateBatchOutput = new System.Windows.Forms.Button();
            this.chkUpdateModeSelection = new System.Windows.Forms.CheckBox();
            this.chkY4 = new System.Windows.Forms.CheckBox();
            this.chkY3 = new System.Windows.Forms.CheckBox();
            this.chkY11 = new System.Windows.Forms.CheckBox();
            this.chkY10 = new System.Windows.Forms.CheckBox();
            this.chkY2 = new System.Windows.Forms.CheckBox();
            this.chkY1 = new System.Windows.Forms.CheckBox();
            this.chkY0 = new System.Windows.Forms.CheckBox();
            this.chkY7 = new System.Windows.Forms.CheckBox();
            this.chkY5 = new System.Windows.Forms.CheckBox();
            this.chkY6 = new System.Windows.Forms.CheckBox();
            this.lblPLCName = new System.Windows.Forms.Label();
            this.btnWriteTable = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTable)).BeginInit();
            this.cmsTableMenu.SuspendLayout();
            this.tsMainMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvForceOutput)).BeginInit();
            this.pnForceOutput.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTable
            // 
            this.dgvTable.AllowUserToAddRows = false;
            this.dgvTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvDeviceCol,
            this.dgvDeviceNumberCol,
            this.dgvTypeCol,
            this.dgvAccessTypeCol,
            this.dgvValueCol});
            this.dgvTable.Location = new System.Drawing.Point(248, 30);
            this.dgvTable.Name = "dgvTable";
            this.dgvTable.RowHeadersWidth = 51;
            this.dgvTable.RowTemplate.Height = 24;
            this.dgvTable.Size = new System.Drawing.Size(731, 357);
            this.dgvTable.TabIndex = 0;
            // 
            // dgvDeviceCol
            // 
            this.dgvDeviceCol.HeaderText = "Device";
            this.dgvDeviceCol.MinimumWidth = 6;
            this.dgvDeviceCol.Name = "dgvDeviceCol";
            this.dgvDeviceCol.Width = 125;
            // 
            // dgvDeviceNumberCol
            // 
            this.dgvDeviceNumberCol.HeaderText = "DeviceNumber";
            this.dgvDeviceNumberCol.MinimumWidth = 6;
            this.dgvDeviceNumberCol.Name = "dgvDeviceNumberCol";
            this.dgvDeviceNumberCol.Width = 124;
            // 
            // dgvTypeCol
            // 
            this.dgvTypeCol.HeaderText = "Type";
            this.dgvTypeCol.MinimumWidth = 6;
            this.dgvTypeCol.Name = "dgvTypeCol";
            this.dgvTypeCol.Width = 125;
            // 
            // dgvAccessTypeCol
            // 
            this.dgvAccessTypeCol.HeaderText = "Access Type";
            this.dgvAccessTypeCol.MinimumWidth = 6;
            this.dgvAccessTypeCol.Name = "dgvAccessTypeCol";
            this.dgvAccessTypeCol.Width = 125;
            // 
            // dgvValueCol
            // 
            this.dgvValueCol.HeaderText = "Value";
            this.dgvValueCol.MinimumWidth = 6;
            this.dgvValueCol.Name = "dgvValueCol";
            this.dgvValueCol.Width = 124;
            // 
            // btnTableRead
            // 
            this.btnTableRead.AutoSize = true;
            this.btnTableRead.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTableRead.Location = new System.Drawing.Point(21, 81);
            this.btnTableRead.Name = "btnTableRead";
            this.btnTableRead.Size = new System.Drawing.Size(75, 32);
            this.btnTableRead.TabIndex = 1;
            this.btnTableRead.Text = "Read";
            this.btnTableRead.UseVisualStyleBackColor = true;
            this.btnTableRead.Click += new System.EventHandler(this.btnTableRead_Click);
            // 
            // btnAddAddress
            // 
            this.btnAddAddress.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddAddress.Location = new System.Drawing.Point(21, 43);
            this.btnAddAddress.Name = "btnAddAddress";
            this.btnAddAddress.Size = new System.Drawing.Size(75, 32);
            this.btnAddAddress.TabIndex = 2;
            this.btnAddAddress.Text = "Add";
            this.btnAddAddress.UseVisualStyleBackColor = true;
            this.btnAddAddress.Click += new System.EventHandler(this.btnAddAddress_Click);
            // 
            // cmsTableMenu
            // 
            this.cmsTableMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsTableMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsTableMenuDeleteRow,
            this.cmsTableMenuBitON,
            this.cmsTableMenuBitOFF,
            this.cmsTableMenuChangeData});
            this.cmsTableMenu.Name = "cmsTableMenu";
            this.cmsTableMenu.Size = new System.Drawing.Size(156, 100);
            this.cmsTableMenu.Opening += new System.ComponentModel.CancelEventHandler(this.cmsTableMenu_Opening);
            // 
            // cmsTableMenuDeleteRow
            // 
            this.cmsTableMenuDeleteRow.Name = "cmsTableMenuDeleteRow";
            this.cmsTableMenuDeleteRow.Size = new System.Drawing.Size(155, 24);
            this.cmsTableMenuDeleteRow.Text = "Delete Row";
            this.cmsTableMenuDeleteRow.Click += new System.EventHandler(this.cmsTableMenuDeleteRow_Click);
            // 
            // cmsTableMenuBitON
            // 
            this.cmsTableMenuBitON.Name = "cmsTableMenuBitON";
            this.cmsTableMenuBitON.Size = new System.Drawing.Size(155, 24);
            this.cmsTableMenuBitON.Text = "ON";
            this.cmsTableMenuBitON.Click += new System.EventHandler(this.cmsTableMenuBitON_Click);
            // 
            // cmsTableMenuBitOFF
            // 
            this.cmsTableMenuBitOFF.Name = "cmsTableMenuBitOFF";
            this.cmsTableMenuBitOFF.Size = new System.Drawing.Size(155, 24);
            this.cmsTableMenuBitOFF.Text = "OFF";
            this.cmsTableMenuBitOFF.Click += new System.EventHandler(this.cmsTableMenuBitOFF_Click);
            // 
            // cmsTableMenuChangeData
            // 
            this.cmsTableMenuChangeData.Name = "cmsTableMenuChangeData";
            this.cmsTableMenuChangeData.Size = new System.Drawing.Size(155, 24);
            this.cmsTableMenuChangeData.Text = "Write Data";
            this.cmsTableMenuChangeData.Click += new System.EventHandler(this.cmsTableMenuChangeData_Click);
            // 
            // tsMainMenu
            // 
            this.tsMainMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.tsMainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsDDSetup1});
            this.tsMainMenu.Location = new System.Drawing.Point(0, 0);
            this.tsMainMenu.Name = "tsMainMenu";
            this.tsMainMenu.Size = new System.Drawing.Size(1004, 31);
            this.tsMainMenu.TabIndex = 3;
            this.tsMainMenu.Text = "toolStrip1";
            // 
            // tsDDSetup1
            // 
            this.tsDDSetup1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsDDSetup1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setConnectionToolStripMenuItem1,
            this.connectDisconnectToolStripMenuItem,
            this.oNOFFToolStripMenuItem,
            this.TsMIForceOutput});
            this.tsDDSetup1.Image = ((System.Drawing.Image)(resources.GetObject("tsDDSetup1.Image")));
            this.tsDDSetup1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsDDSetup1.Name = "tsDDSetup1";
            this.tsDDSetup1.Size = new System.Drawing.Size(149, 28);
            this.tsDDSetup1.Text = "Connection Setting";
            // 
            // setConnectionToolStripMenuItem1
            // 
            this.setConnectionToolStripMenuItem1.Name = "setConnectionToolStripMenuItem1";
            this.setConnectionToolStripMenuItem1.Size = new System.Drawing.Size(225, 26);
            this.setConnectionToolStripMenuItem1.Text = "Set Connection";
            this.setConnectionToolStripMenuItem1.Click += new System.EventHandler(this.setConnectionToolStripMenuItem1_Click);
            // 
            // connectDisconnectToolStripMenuItem
            // 
            this.connectDisconnectToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsMIConnect,
            this.tsMIDisconnect});
            this.connectDisconnectToolStripMenuItem.Name = "connectDisconnectToolStripMenuItem";
            this.connectDisconnectToolStripMenuItem.Size = new System.Drawing.Size(225, 26);
            this.connectDisconnectToolStripMenuItem.Text = "Connect/Disconnect";
            // 
            // tsMIConnect
            // 
            this.tsMIConnect.Name = "tsMIConnect";
            this.tsMIConnect.Size = new System.Drawing.Size(165, 26);
            this.tsMIConnect.Text = "Connect";
            this.tsMIConnect.Click += new System.EventHandler(this.tsMIConnect_Click);
            // 
            // tsMIDisconnect
            // 
            this.tsMIDisconnect.Name = "tsMIDisconnect";
            this.tsMIDisconnect.Size = new System.Drawing.Size(165, 26);
            this.tsMIDisconnect.Text = "Disconnect";
            this.tsMIDisconnect.Click += new System.EventHandler(this.tsMIDisconnect_Click);
            // 
            // oNOFFToolStripMenuItem
            // 
            this.oNOFFToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TsMIRun,
            this.TsMIStop});
            this.oNOFFToolStripMenuItem.Name = "oNOFFToolStripMenuItem";
            this.oNOFFToolStripMenuItem.Size = new System.Drawing.Size(225, 26);
            this.oNOFFToolStripMenuItem.Text = "Run/Stop";
            // 
            // TsMIRun
            // 
            this.TsMIRun.Name = "TsMIRun";
            this.TsMIRun.Size = new System.Drawing.Size(123, 26);
            this.TsMIRun.Text = "Run";
            this.TsMIRun.Click += new System.EventHandler(this.TsMIRun_Click);
            // 
            // TsMIStop
            // 
            this.TsMIStop.Name = "TsMIStop";
            this.TsMIStop.Size = new System.Drawing.Size(123, 26);
            this.TsMIStop.Text = "Stop";
            this.TsMIStop.Click += new System.EventHandler(this.TsMIStop_Click);
            // 
            // TsMIForceOutput
            // 
            this.TsMIForceOutput.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TsMIShowtable,
            this.TsMIHideTable});
            this.TsMIForceOutput.Name = "TsMIForceOutput";
            this.TsMIForceOutput.Size = new System.Drawing.Size(225, 26);
            this.TsMIForceOutput.Text = "Force output";
            // 
            // TsMIShowtable
            // 
            this.TsMIShowtable.Name = "TsMIShowtable";
            this.TsMIShowtable.Size = new System.Drawing.Size(167, 26);
            this.TsMIShowtable.Text = "Show Table";
            this.TsMIShowtable.Click += new System.EventHandler(this.TsMIShowtable_Click);
            // 
            // TsMIHideTable
            // 
            this.TsMIHideTable.Name = "TsMIHideTable";
            this.TsMIHideTable.Size = new System.Drawing.Size(167, 26);
            this.TsMIHideTable.Text = "Hide Table";
            this.TsMIHideTable.Click += new System.EventHandler(this.TsMIHideTable_Click);
            // 
            // dgvForceOutput
            // 
            this.dgvForceOutput.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvForceOutput.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvForceOutput.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvForceOutput.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvY0Output,
            this.dgvY01Output,
            this.dgvY2Output,
            this.dgvY3Output,
            this.dgvY4Output,
            this.dgvY5Output,
            this.dgvY6Output,
            this.dgvY7Output,
            this.dgvY10Output,
            this.dgvY1Output});
            this.dgvForceOutput.Location = new System.Drawing.Point(248, 416);
            this.dgvForceOutput.Name = "dgvForceOutput";
            this.dgvForceOutput.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgvForceOutput.RowTemplate.Height = 24;
            this.dgvForceOutput.Size = new System.Drawing.Size(716, 94);
            this.dgvForceOutput.TabIndex = 5;
            this.dgvForceOutput.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvForceOutput_CellValueChanged);
            this.dgvForceOutput.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvForceOutput_CurrentCellDirtyStateChanged);
            // 
            // dgvY0Output
            // 
            this.dgvY0Output.HeaderText = "Y0";
            this.dgvY0Output.MinimumWidth = 6;
            this.dgvY0Output.Name = "dgvY0Output";
            this.dgvY0Output.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvY0Output.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvY0Output.Width = 52;
            // 
            // dgvY01Output
            // 
            this.dgvY01Output.HeaderText = "Y1";
            this.dgvY01Output.MinimumWidth = 6;
            this.dgvY01Output.Name = "dgvY01Output";
            this.dgvY01Output.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvY01Output.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvY01Output.Width = 52;
            // 
            // dgvY2Output
            // 
            this.dgvY2Output.HeaderText = "Y2";
            this.dgvY2Output.MinimumWidth = 6;
            this.dgvY2Output.Name = "dgvY2Output";
            this.dgvY2Output.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvY2Output.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvY2Output.Width = 52;
            // 
            // dgvY3Output
            // 
            this.dgvY3Output.HeaderText = "y3";
            this.dgvY3Output.MinimumWidth = 6;
            this.dgvY3Output.Name = "dgvY3Output";
            this.dgvY3Output.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvY3Output.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvY3Output.Width = 50;
            // 
            // dgvY4Output
            // 
            this.dgvY4Output.HeaderText = "Y4";
            this.dgvY4Output.MinimumWidth = 6;
            this.dgvY4Output.Name = "dgvY4Output";
            this.dgvY4Output.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvY4Output.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvY4Output.Width = 52;
            // 
            // dgvY5Output
            // 
            this.dgvY5Output.HeaderText = "Y5";
            this.dgvY5Output.MinimumWidth = 6;
            this.dgvY5Output.Name = "dgvY5Output";
            this.dgvY5Output.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvY5Output.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvY5Output.Width = 52;
            // 
            // dgvY6Output
            // 
            this.dgvY6Output.HeaderText = "Y6";
            this.dgvY6Output.MinimumWidth = 6;
            this.dgvY6Output.Name = "dgvY6Output";
            this.dgvY6Output.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvY6Output.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvY6Output.Width = 52;
            // 
            // dgvY7Output
            // 
            this.dgvY7Output.HeaderText = "Y7";
            this.dgvY7Output.MinimumWidth = 6;
            this.dgvY7Output.Name = "dgvY7Output";
            this.dgvY7Output.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvY7Output.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvY7Output.Width = 52;
            // 
            // dgvY10Output
            // 
            this.dgvY10Output.HeaderText = "Y10";
            this.dgvY10Output.MinimumWidth = 6;
            this.dgvY10Output.Name = "dgvY10Output";
            this.dgvY10Output.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvY10Output.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvY10Output.Width = 59;
            // 
            // dgvY1Output
            // 
            this.dgvY1Output.HeaderText = "Y11";
            this.dgvY1Output.MinimumWidth = 6;
            this.dgvY1Output.Name = "dgvY1Output";
            this.dgvY1Output.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvY1Output.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvY1Output.Width = 59;
            // 
            // pnForceOutput
            // 
            this.pnForceOutput.Controls.Add(this.btnUpdateBatchOutput);
            this.pnForceOutput.Controls.Add(this.chkUpdateModeSelection);
            this.pnForceOutput.Controls.Add(this.chkY4);
            this.pnForceOutput.Controls.Add(this.chkY3);
            this.pnForceOutput.Controls.Add(this.chkY11);
            this.pnForceOutput.Controls.Add(this.chkY10);
            this.pnForceOutput.Controls.Add(this.chkY2);
            this.pnForceOutput.Controls.Add(this.chkY1);
            this.pnForceOutput.Controls.Add(this.chkY0);
            this.pnForceOutput.Controls.Add(this.chkY7);
            this.pnForceOutput.Controls.Add(this.chkY5);
            this.pnForceOutput.Controls.Add(this.chkY6);
            this.pnForceOutput.Location = new System.Drawing.Point(12, 169);
            this.pnForceOutput.Name = "pnForceOutput";
            this.pnForceOutput.Size = new System.Drawing.Size(212, 272);
            this.pnForceOutput.TabIndex = 18;
            // 
            // btnUpdateBatchOutput
            // 
            this.btnUpdateBatchOutput.AutoSize = true;
            this.btnUpdateBatchOutput.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateBatchOutput.Location = new System.Drawing.Point(9, 212);
            this.btnUpdateBatchOutput.Name = "btnUpdateBatchOutput";
            this.btnUpdateBatchOutput.Size = new System.Drawing.Size(134, 32);
            this.btnUpdateBatchOutput.TabIndex = 68;
            this.btnUpdateBatchOutput.Text = "Update Output";
            this.btnUpdateBatchOutput.UseVisualStyleBackColor = true;
            this.btnUpdateBatchOutput.Click += new System.EventHandler(this.btnUpdateBatchOutput_Click);
            // 
            // chkUpdateModeSelection
            // 
            this.chkUpdateModeSelection.AutoSize = true;
            this.chkUpdateModeSelection.Location = new System.Drawing.Point(9, 15);
            this.chkUpdateModeSelection.Name = "chkUpdateModeSelection";
            this.chkUpdateModeSelection.Size = new System.Drawing.Size(184, 20);
            this.chkUpdateModeSelection.TabIndex = 67;
            this.chkUpdateModeSelection.Text = "Update after each change";
            this.chkUpdateModeSelection.UseVisualStyleBackColor = true;
            this.chkUpdateModeSelection.CheckedChanged += new System.EventHandler(this.chkUpdateModeSelection_CheckedChanged);
            // 
            // chkY4
            // 
            this.chkY4.AutoSize = true;
            this.chkY4.Location = new System.Drawing.Point(9, 181);
            this.chkY4.Name = "chkY4";
            this.chkY4.Size = new System.Drawing.Size(45, 20);
            this.chkY4.TabIndex = 66;
            this.chkY4.Text = "Y4";
            this.chkY4.UseVisualStyleBackColor = true;
            this.chkY4.CheckedChanged += new System.EventHandler(this.chkY4_CheckedChanged);
            // 
            // chkY3
            // 
            this.chkY3.AutoSize = true;
            this.chkY3.Location = new System.Drawing.Point(9, 146);
            this.chkY3.Name = "chkY3";
            this.chkY3.Size = new System.Drawing.Size(45, 20);
            this.chkY3.TabIndex = 65;
            this.chkY3.Text = "Y3";
            this.chkY3.UseVisualStyleBackColor = true;
            this.chkY3.CheckedChanged += new System.EventHandler(this.chkY3_CheckedChanged);
            // 
            // chkY11
            // 
            this.chkY11.AutoSize = true;
            this.chkY11.Location = new System.Drawing.Point(79, 181);
            this.chkY11.Name = "chkY11";
            this.chkY11.Size = new System.Drawing.Size(52, 20);
            this.chkY11.TabIndex = 64;
            this.chkY11.Text = "Y11";
            this.chkY11.UseVisualStyleBackColor = true;
            this.chkY11.CheckedChanged += new System.EventHandler(this.chkY11_CheckedChanged);
            // 
            // chkY10
            // 
            this.chkY10.AutoSize = true;
            this.chkY10.Location = new System.Drawing.Point(79, 146);
            this.chkY10.Name = "chkY10";
            this.chkY10.Size = new System.Drawing.Size(52, 20);
            this.chkY10.TabIndex = 63;
            this.chkY10.Text = "Y10";
            this.chkY10.UseVisualStyleBackColor = true;
            this.chkY10.CheckedChanged += new System.EventHandler(this.chkY10_CheckedChanged);
            // 
            // chkY2
            // 
            this.chkY2.AutoSize = true;
            this.chkY2.Location = new System.Drawing.Point(9, 111);
            this.chkY2.Name = "chkY2";
            this.chkY2.Size = new System.Drawing.Size(45, 20);
            this.chkY2.TabIndex = 62;
            this.chkY2.Text = "Y2";
            this.chkY2.UseVisualStyleBackColor = true;
            this.chkY2.CheckedChanged += new System.EventHandler(this.chkY2_CheckedChanged);
            // 
            // chkY1
            // 
            this.chkY1.AutoSize = true;
            this.chkY1.Location = new System.Drawing.Point(9, 76);
            this.chkY1.Name = "chkY1";
            this.chkY1.Size = new System.Drawing.Size(45, 20);
            this.chkY1.TabIndex = 61;
            this.chkY1.Text = "Y1";
            this.chkY1.UseVisualStyleBackColor = true;
            this.chkY1.CheckedChanged += new System.EventHandler(this.chkY1_CheckedChanged);
            // 
            // chkY0
            // 
            this.chkY0.AutoSize = true;
            this.chkY0.Location = new System.Drawing.Point(9, 41);
            this.chkY0.Name = "chkY0";
            this.chkY0.Size = new System.Drawing.Size(45, 20);
            this.chkY0.TabIndex = 60;
            this.chkY0.Text = "Y0";
            this.chkY0.UseVisualStyleBackColor = true;
            this.chkY0.CheckedChanged += new System.EventHandler(this.chkY0_CheckedChanged);
            // 
            // chkY7
            // 
            this.chkY7.AutoSize = true;
            this.chkY7.Location = new System.Drawing.Point(79, 111);
            this.chkY7.Name = "chkY7";
            this.chkY7.Size = new System.Drawing.Size(45, 20);
            this.chkY7.TabIndex = 59;
            this.chkY7.Text = "Y7";
            this.chkY7.UseVisualStyleBackColor = true;
            this.chkY7.CheckedChanged += new System.EventHandler(this.chkY7_CheckedChanged);
            // 
            // chkY5
            // 
            this.chkY5.AutoSize = true;
            this.chkY5.Location = new System.Drawing.Point(79, 41);
            this.chkY5.Name = "chkY5";
            this.chkY5.Size = new System.Drawing.Size(45, 20);
            this.chkY5.TabIndex = 57;
            this.chkY5.Text = "Y5";
            this.chkY5.UseVisualStyleBackColor = true;
            this.chkY5.CheckedChanged += new System.EventHandler(this.chkY5_CheckedChanged);
            // 
            // chkY6
            // 
            this.chkY6.AutoSize = true;
            this.chkY6.Location = new System.Drawing.Point(79, 76);
            this.chkY6.Name = "chkY6";
            this.chkY6.Size = new System.Drawing.Size(45, 20);
            this.chkY6.TabIndex = 58;
            this.chkY6.Text = "Y6";
            this.chkY6.UseVisualStyleBackColor = true;
            this.chkY6.CheckedChanged += new System.EventHandler(this.chkY6_CheckedChanged);
            // 
            // lblPLCName
            // 
            this.lblPLCName.AutoSize = true;
            this.lblPLCName.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPLCName.Location = new System.Drawing.Point(17, 517);
            this.lblPLCName.Name = "lblPLCName";
            this.lblPLCName.Size = new System.Drawing.Size(119, 19);
            this.lblPLCName.TabIndex = 56;
            this.lblPLCName.Text = "No Connection";
            // 
            // btnWriteTable
            // 
            this.btnWriteTable.AutoSize = true;
            this.btnWriteTable.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWriteTable.Location = new System.Drawing.Point(21, 119);
            this.btnWriteTable.Name = "btnWriteTable";
            this.btnWriteTable.Size = new System.Drawing.Size(75, 32);
            this.btnWriteTable.TabIndex = 57;
            this.btnWriteTable.Text = "Write";
            this.btnWriteTable.UseVisualStyleBackColor = true;
            this.btnWriteTable.Click += new System.EventHandler(this.btnWriteTable_Click);
            // 
            // frmTableVersion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1004, 545);
            this.Controls.Add(this.btnWriteTable);
            this.Controls.Add(this.dgvForceOutput);
            this.Controls.Add(this.tsMainMenu);
            this.Controls.Add(this.btnAddAddress);
            this.Controls.Add(this.btnTableRead);
            this.Controls.Add(this.lblPLCName);
            this.Controls.Add(this.dgvTable);
            this.Controls.Add(this.pnForceOutput);
            this.Name = "frmTableVersion";
            this.Text = "Table Form";
            this.Load += new System.EventHandler(this.frmTableVersion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTable)).EndInit();
            this.cmsTableMenu.ResumeLayout(false);
            this.tsMainMenu.ResumeLayout(false);
            this.tsMainMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvForceOutput)).EndInit();
            this.pnForceOutput.ResumeLayout(false);
            this.pnForceOutput.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTable;
        private System.Windows.Forms.Button btnTableRead;
        private System.Windows.Forms.Button btnAddAddress;
        private System.Windows.Forms.ContextMenuStrip cmsTableMenu;
        private System.Windows.Forms.ToolStripMenuItem cmsTableMenuDeleteRow;
        private System.Windows.Forms.ToolStripMenuItem cmsTableMenuBitON;
        private System.Windows.Forms.ToolStripMenuItem cmsTableMenuBitOFF;
        private System.Windows.Forms.ToolStripMenuItem cmsTableMenuChangeData;
        private System.Windows.Forms.ToolStrip tsMainMenu;
        private System.Windows.Forms.ToolStripDropDownButton tsDDSetup1;
        private System.Windows.Forms.ToolStripMenuItem setConnectionToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem connectDisconnectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsMIConnect;
        private System.Windows.Forms.ToolStripMenuItem tsMIDisconnect;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDeviceCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDeviceNumberCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTypeCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAccessTypeCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvValueCol;
        private System.Windows.Forms.ToolStripMenuItem oNOFFToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem TsMIRun;
        private System.Windows.Forms.ToolStripMenuItem TsMIStop;
        private System.Windows.Forms.ToolStripMenuItem TsMIForceOutput;
        private System.Windows.Forms.DataGridView dgvForceOutput;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvY0Output;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvY01Output;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvY2Output;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvY3Output;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvY4Output;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvY5Output;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvY6Output;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvY7Output;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvY10Output;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvY1Output;
        private System.Windows.Forms.ToolStripMenuItem TsMIShowtable;
        private System.Windows.Forms.ToolStripMenuItem TsMIHideTable;
        private System.Windows.Forms.Panel pnForceOutput;
        private System.Windows.Forms.Button btnUpdateBatchOutput;
        private System.Windows.Forms.CheckBox chkUpdateModeSelection;
        private System.Windows.Forms.CheckBox chkY4;
        private System.Windows.Forms.CheckBox chkY3;
        private System.Windows.Forms.CheckBox chkY11;
        private System.Windows.Forms.Label lblPLCName;
        private System.Windows.Forms.CheckBox chkY10;
        private System.Windows.Forms.CheckBox chkY2;
        private System.Windows.Forms.CheckBox chkY1;
        private System.Windows.Forms.CheckBox chkY0;
        private System.Windows.Forms.CheckBox chkY7;
        private System.Windows.Forms.CheckBox chkY5;
        private System.Windows.Forms.CheckBox chkY6;
        private System.Windows.Forms.Button btnWriteTable;
    }
}