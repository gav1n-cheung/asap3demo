namespace asap3demo
{
    partial class FrmASAP3
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.grpPUMA = new System.Windows.Forms.GroupBox();
            this.btnSwitchOnline = new System.Windows.Forms.Button();
            this.btnSELECTTABLE = new System.Windows.Forms.Button();
            this.btnSELECT = new System.Windows.Forms.Button();
            this.btnGETONLINEVALUE = new System.Windows.Forms.Button();
            this.btnACQUISITION = new System.Windows.Forms.Button();
            this.btnIDENTIFY = new System.Windows.Forms.Button();
            this.btnINIT = new System.Windows.Forms.Button();
            this.btnEXIT = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnSetPara = new System.Windows.Forms.Button();
            this.tbParaSet = new System.Windows.Forms.TextBox();
            this.btnGetPara = new System.Windows.Forms.Button();
            this.lvCalibrationValue = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cbCalibrationName = new System.Windows.Forms.ComboBox();
            this.lvOnlineValue = new System.Windows.Forms.ListView();
            this.name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.value = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.groupBox1.SuspendLayout();
            this.grpPUMA.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(17, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "IP";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(151, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Port";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtPort);
            this.groupBox1.Controls.Add(this.txtIP);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(301, 169);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "INCA";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 142);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 13);
            this.label5.TabIndex = 15;
            this.label5.Text = "Channel";
            // 
            // textBox3
            // 
            this.textBox3.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.textBox3.Location = new System.Drawing.Point(59, 138);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(145, 20);
            this.textBox3.TabIndex = 8;
            this.textBox3.Text = "Click to select path of channel";
            this.textBox3.Click += new System.EventHandler(this.textBox3_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(210, 135);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(80, 25);
            this.button1.TabIndex = 14;
            this.button1.Text = "read csv";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(45, 102);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(238, 20);
            this.textBox2.TabIndex = 7;
            this.textBox2.Text = ".\\.";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(45, 66);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(238, 20);
            this.textBox1.TabIndex = 6;
            this.textBox1.Text = ".\\.";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 105);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "HEX";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "A2L";
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(183, 24);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(100, 20);
            this.txtPort.TabIndex = 3;
            this.txtPort.Text = "22222";
            // 
            // txtIP
            // 
            this.txtIP.Location = new System.Drawing.Point(45, 24);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(100, 20);
            this.txtIP.TabIndex = 2;
            this.txtIP.Text = "192.168.10.11";
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(8, 22);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(282, 25);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // grpPUMA
            // 
            this.grpPUMA.Controls.Add(this.btnSwitchOnline);
            this.grpPUMA.Controls.Add(this.btnSELECTTABLE);
            this.grpPUMA.Controls.Add(this.btnSELECT);
            this.grpPUMA.Controls.Add(this.btnGETONLINEVALUE);
            this.grpPUMA.Controls.Add(this.btnACQUISITION);
            this.grpPUMA.Controls.Add(this.btnIDENTIFY);
            this.grpPUMA.Controls.Add(this.btnINIT);
            this.grpPUMA.Controls.Add(this.btnEXIT);
            this.grpPUMA.Controls.Add(this.btnConnect);
            this.grpPUMA.Location = new System.Drawing.Point(12, 188);
            this.grpPUMA.Name = "grpPUMA";
            this.grpPUMA.Size = new System.Drawing.Size(301, 306);
            this.grpPUMA.TabIndex = 5;
            this.grpPUMA.TabStop = false;
            this.grpPUMA.Text = "PUMA";
            // 
            // btnSwitchOnline
            // 
            this.btnSwitchOnline.Location = new System.Drawing.Point(9, 178);
            this.btnSwitchOnline.Name = "btnSwitchOnline";
            this.btnSwitchOnline.Size = new System.Drawing.Size(282, 25);
            this.btnSwitchOnline.TabIndex = 14;
            this.btnSwitchOnline.Text = "SWITCH ONLINE/OFFLINE";
            this.btnSwitchOnline.UseVisualStyleBackColor = true;
            this.btnSwitchOnline.Click += new System.EventHandler(this.btnSwitchOnline_Click);
            // 
            // btnSELECTTABLE
            // 
            this.btnSELECTTABLE.Location = new System.Drawing.Point(6, 238);
            this.btnSELECTTABLE.Name = "btnSELECTTABLE";
            this.btnSELECTTABLE.Size = new System.Drawing.Size(282, 25);
            this.btnSELECTTABLE.TabIndex = 13;
            this.btnSELECTTABLE.Text = "SELECT LOOKUP TABLE ";
            this.btnSELECTTABLE.UseVisualStyleBackColor = true;
            this.btnSELECTTABLE.Click += new System.EventHandler(this.btnSELECTTABLE_Click);
            // 
            // btnSELECT
            // 
            this.btnSELECT.Location = new System.Drawing.Point(8, 116);
            this.btnSELECT.Name = "btnSELECT";
            this.btnSELECT.Size = new System.Drawing.Size(282, 25);
            this.btnSELECT.TabIndex = 12;
            this.btnSELECT.Text = "SELECT DESCRIPTION-FILE AND BINARY FILE";
            this.btnSELECT.UseVisualStyleBackColor = true;
            this.btnSELECT.Click += new System.EventHandler(this.btnSELECT_Click);
            // 
            // btnGETONLINEVALUE
            // 
            this.btnGETONLINEVALUE.Location = new System.Drawing.Point(9, 207);
            this.btnGETONLINEVALUE.Name = "btnGETONLINEVALUE";
            this.btnGETONLINEVALUE.Size = new System.Drawing.Size(282, 25);
            this.btnGETONLINEVALUE.TabIndex = 8;
            this.btnGETONLINEVALUE.Text = "GET ONLINE VALUE";
            this.btnGETONLINEVALUE.UseVisualStyleBackColor = true;
            this.btnGETONLINEVALUE.Click += new System.EventHandler(this.btnGETONLINEVALUE_Click);
            // 
            // btnACQUISITION
            // 
            this.btnACQUISITION.Location = new System.Drawing.Point(8, 147);
            this.btnACQUISITION.Name = "btnACQUISITION";
            this.btnACQUISITION.Size = new System.Drawing.Size(282, 25);
            this.btnACQUISITION.TabIndex = 7;
            this.btnACQUISITION.Text = "PARAMETER FOR VALUE ACQUISITION  ";
            this.btnACQUISITION.UseVisualStyleBackColor = true;
            this.btnACQUISITION.Click += new System.EventHandler(this.btnACQUISITION_Click);
            // 
            // btnIDENTIFY
            // 
            this.btnIDENTIFY.Location = new System.Drawing.Point(8, 84);
            this.btnIDENTIFY.Name = "btnIDENTIFY";
            this.btnIDENTIFY.Size = new System.Drawing.Size(282, 25);
            this.btnIDENTIFY.TabIndex = 6;
            this.btnIDENTIFY.Text = "IDENTIFY";
            this.btnIDENTIFY.UseVisualStyleBackColor = true;
            this.btnIDENTIFY.Click += new System.EventHandler(this.btnIDENTIFY_Click);
            // 
            // btnINIT
            // 
            this.btnINIT.Location = new System.Drawing.Point(8, 53);
            this.btnINIT.Name = "btnINIT";
            this.btnINIT.Size = new System.Drawing.Size(282, 25);
            this.btnINIT.TabIndex = 5;
            this.btnINIT.Text = "INIT";
            this.btnINIT.UseVisualStyleBackColor = true;
            this.btnINIT.Click += new System.EventHandler(this.btnINIT_Click);
            // 
            // btnEXIT
            // 
            this.btnEXIT.Location = new System.Drawing.Point(6, 269);
            this.btnEXIT.Name = "btnEXIT";
            this.btnEXIT.Size = new System.Drawing.Size(282, 25);
            this.btnEXIT.TabIndex = 4;
            this.btnEXIT.Text = "EXIT";
            this.btnEXIT.UseVisualStyleBackColor = true;
            this.btnEXIT.Click += new System.EventHandler(this.btnEXIT_Click);
            // 
            // txtLog
            // 
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtLog.Location = new System.Drawing.Point(3, 16);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(920, 194);
            this.txtLog.TabIndex = 6;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.btnSetPara);
            this.groupBox3.Controls.Add(this.tbParaSet);
            this.groupBox3.Controls.Add(this.btnGetPara);
            this.groupBox3.Controls.Add(this.lvCalibrationValue);
            this.groupBox3.Controls.Add(this.cbCalibrationName);
            this.groupBox3.Controls.Add(this.lvOnlineValue);
            this.groupBox3.Controls.Add(this.txtLog);
            this.groupBox3.Location = new System.Drawing.Point(319, 13);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(926, 481);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Log";
            // 
            // btnSetPara
            // 
            this.btnSetPara.Location = new System.Drawing.Point(815, 218);
            this.btnSetPara.Name = "btnSetPara";
            this.btnSetPara.Size = new System.Drawing.Size(105, 23);
            this.btnSetPara.TabIndex = 12;
            this.btnSetPara.Text = "Get Parameter";
            this.btnSetPara.UseVisualStyleBackColor = true;
            // 
            // tbParaSet
            // 
            this.tbParaSet.Location = new System.Drawing.Point(713, 218);
            this.tbParaSet.Name = "tbParaSet";
            this.tbParaSet.Size = new System.Drawing.Size(85, 20);
            this.tbParaSet.TabIndex = 11;
            // 
            // btnGetPara
            // 
            this.btnGetPara.Location = new System.Drawing.Point(601, 216);
            this.btnGetPara.Name = "btnGetPara";
            this.btnGetPara.Size = new System.Drawing.Size(105, 23);
            this.btnGetPara.TabIndex = 10;
            this.btnGetPara.Text = "Get Parameter";
            this.btnGetPara.UseVisualStyleBackColor = true;
            // 
            // lvCalibrationValue
            // 
            this.lvCalibrationValue.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.lvCalibrationValue.HideSelection = false;
            this.lvCalibrationValue.Location = new System.Drawing.Point(427, 246);
            this.lvCalibrationValue.Name = "lvCalibrationValue";
            this.lvCalibrationValue.Size = new System.Drawing.Size(496, 84);
            this.lvCalibrationValue.TabIndex = 9;
            this.lvCalibrationValue.UseCompatibleStateImageBehavior = false;
            this.lvCalibrationValue.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Name";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Value";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Min Value";
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Max Value";
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Max increment";
            // 
            // cbCalibrationName
            // 
            this.cbCalibrationName.FormattingEnabled = true;
            this.cbCalibrationName.Location = new System.Drawing.Point(426, 218);
            this.cbCalibrationName.Name = "cbCalibrationName";
            this.cbCalibrationName.Size = new System.Drawing.Size(169, 21);
            this.cbCalibrationName.TabIndex = 8;
            // 
            // lvOnlineValue
            // 
            this.lvOnlineValue.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.name,
            this.value});
            this.lvOnlineValue.HideSelection = false;
            this.lvOnlineValue.Location = new System.Drawing.Point(1, 216);
            this.lvOnlineValue.Name = "lvOnlineValue";
            this.lvOnlineValue.Size = new System.Drawing.Size(423, 253);
            this.lvOnlineValue.TabIndex = 7;
            this.lvOnlineValue.UseCompatibleStateImageBehavior = false;
            this.lvOnlineValue.View = System.Windows.Forms.View.Details;
            // 
            // name
            // 
            this.name.Text = "name";
            this.name.Width = 192;
            // 
            // value
            // 
            this.value.Text = "currentValue";
            this.value.Width = 160;
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // FrmASAP3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1257, 505);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.grpPUMA);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmASAP3";
            this.Text = "ASAP3 DEMO";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpPUMA.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.GroupBox grpPUMA;
        private System.Windows.Forms.Button btnINIT;
        private System.Windows.Forms.Button btnIDENTIFY;
        private System.Windows.Forms.Button btnACQUISITION;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnGETONLINEVALUE;
        private System.Windows.Forms.Button btnEXIT;
        private System.Windows.Forms.Button btnSELECT;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnSELECTTABLE;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSwitchOnline;
        private System.Windows.Forms.ListView lvOnlineValue;
        private System.Windows.Forms.ColumnHeader name;
        private System.Windows.Forms.ColumnHeader value;
        private System.Windows.Forms.ComboBox cbCalibrationName;
        private System.Windows.Forms.ListView lvCalibrationValue;
        private System.Windows.Forms.Button btnGetPara;
        private System.Windows.Forms.Button btnSetPara;
        private System.Windows.Forms.TextBox tbParaSet;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
    }
}

