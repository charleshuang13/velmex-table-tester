namespace VelmexTableTester
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblVer = new System.Windows.Forms.Label();
            tabMain = new System.Windows.Forms.TabControl();
            tabConn = new System.Windows.Forms.TabPage();
            gbConn = new System.Windows.Forms.GroupBox();
            lblPort = new System.Windows.Forms.Label();
            cmbPort = new System.Windows.Forms.ComboBox();
            btnRefreshPort = new System.Windows.Forms.Button();
            lblBaud = new System.Windows.Forms.Label();
            cmbBaud = new System.Windows.Forms.ComboBox();
            btnOpen = new System.Windows.Forms.Button();
            lblConnState = new System.Windows.Forms.Label();
            lblCtrlStatus = new System.Windows.Forms.Label();
            lblRespTime = new System.Windows.Forms.Label();
            lblConnNote = new System.Windows.Forms.Label();
            gbParams = new System.Windows.Forms.GroupBox();
            lblStepsPerDeg = new System.Windows.Forms.Label();
            nudStepsPerDeg = new System.Windows.Forms.NumericUpDown();
            lblStepsPerDegHint = new System.Windows.Forms.Label();
            lblDir = new System.Windows.Forms.Label();
            cmbDir = new System.Windows.Forms.ComboBox();
            lblMotorType = new System.Windows.Forms.Label();
            nudMotorType = new System.Windows.Forms.NumericUpDown();
            lblMotorTypeHint = new System.Windows.Forms.Label();
            lblAccel = new System.Windows.Forms.Label();
            nudAccel = new System.Windows.Forms.NumericUpDown();
            lblSpeed = new System.Windows.Forms.Label();
            nudSpeed = new System.Windows.Forms.NumericUpDown();
            lblHomeSpeed = new System.Windows.Forms.Label();
            nudHomeSpeed = new System.Windows.Forms.NumericUpDown();
            lblHomeSteps = new System.Windows.Forms.Label();
            nudHomeSteps = new System.Windows.Forms.NumericUpDown();
            lblHomeHint = new System.Windows.Forms.Label();
            lblIncr = new System.Windows.Forms.Label();
            nudIncr = new System.Windows.Forms.NumericUpDown();
            lblIncrHint = new System.Windows.Forms.Label();
            lblMoveTO = new System.Windows.Forms.Label();
            nudMoveTimeout = new System.Windows.Forms.NumericUpDown();
            lblHomeTO = new System.Windows.Forms.Label();
            nudHomeTimeout = new System.Windows.Forms.NumericUpDown();
            lblLimit = new System.Windows.Forms.Label();
            cmbLimit = new System.Windows.Forms.ComboBox();
            btnSaveParams = new System.Windows.Forms.Button();
            btnRestoreDefaults = new System.Windows.Forms.Button();
            btnStation = new System.Windows.Forms.Button();
            lblCfgNote = new System.Windows.Forms.Label();
            gbState = new System.Windows.Forms.GroupBox();
            lblAngleBig = new System.Windows.Forms.Label();
            lblStepsBig = new System.Windows.Forms.Label();
            lblStateInfo = new System.Windows.Forms.Label();
            gbLog = new System.Windows.Forms.GroupBox();
            rtbLog = new System.Windows.Forms.RichTextBox();
            tabDebug = new System.Windows.Forms.TabPage();
            gbDbgPos = new System.Windows.Forms.GroupBox();
            lblDbgAngle = new System.Windows.Forms.Label();
            lblDbgSteps = new System.Windows.Forms.Label();
            btnReadPos = new System.Windows.Forms.Button();
            lblDbgHint = new System.Windows.Forms.Label();
            gbMove = new System.Windows.Forms.GroupBox();
            lblAbs = new System.Windows.Forms.Label();
            nudAbs = new System.Windows.Forms.NumericUpDown();
            btnMoveAbs = new System.Windows.Forms.Button();
            lblRel = new System.Windows.Forms.Label();
            nudRel = new System.Windows.Forms.NumericUpDown();
            btnRelPlus = new System.Windows.Forms.Button();
            btnRelMinus = new System.Windows.Forms.Button();
            btnHome = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            btnDecel = new System.Windows.Forms.Button();
            lblMoveNote = new System.Windows.Forms.Label();
            gbDyn = new System.Windows.Forms.GroupBox();
            lblDynSpeed = new System.Windows.Forms.Label();
            nudDynSpeed = new System.Windows.Forms.NumericUpDown();
            btnSetSpeed = new System.Windows.Forms.Button();
            lblDynAccel = new System.Windows.Forms.Label();
            nudDynAccel = new System.Windows.Forms.NumericUpDown();
            btnSetAccel = new System.Windows.Forms.Button();
            chkRestoreAfterHome = new System.Windows.Forms.CheckBox();
            lblDynNote = new System.Windows.Forms.Label();
            gbRaw = new System.Windows.Forms.GroupBox();
            txtRaw = new System.Windows.Forms.TextBox();
            btnSendRaw = new System.Windows.Forms.Button();
            lblRawNote = new System.Windows.Forms.Label();
            rtbResp = new System.Windows.Forms.RichTextBox();
            tabStab = new System.Windows.Forms.TabPage();
            gbPlan = new System.Windows.Forms.GroupBox();
            lblAngles = new System.Windows.Forms.Label();
            txtAngles = new System.Windows.Forms.TextBox();
            lblRounds = new System.Windows.Forms.Label();
            nudRounds = new System.Windows.Forms.NumericUpDown();
            lblDwell = new System.Windows.Forms.Label();
            nudDwell = new System.Windows.Forms.NumericUpDown();
            lblStabTO = new System.Windows.Forms.Label();
            nudStabTimeout = new System.Windows.Forms.NumericUpDown();
            chkVro = new System.Windows.Forms.CheckBox();
            lblVroPort = new System.Windows.Forms.Label();
            cmbVroPort = new System.Windows.Forms.ComboBox();
            lblVroBaud = new System.Windows.Forms.Label();
            cmbVroBaud = new System.Windows.Forms.ComboBox();
            lblVroCpd = new System.Windows.Forms.Label();
            nudVroCpd = new System.Windows.Forms.NumericUpDown();
            lblVroTol = new System.Windows.Forms.Label();
            nudVroTol = new System.Windows.Forms.NumericUpDown();
            btnVroZero = new System.Windows.Forms.Button();
            btnStartTest = new System.Windows.Forms.Button();
            btnStopTest = new System.Windows.Forms.Button();
            lblStabNote = new System.Windows.Forms.Label();
            gbProg = new System.Windows.Forms.GroupBox();
            lblProgress = new System.Windows.Forms.Label();
            progressBar1 = new System.Windows.Forms.ProgressBar();
            lblStats = new System.Windows.Forms.Label();
            lblVerdict = new System.Windows.Forms.Label();
            gbChart = new System.Windows.Forms.GroupBox();
            pnlChart = new System.Windows.Forms.Panel();
            tabReport = new System.Windows.Forms.TabPage();
            gbRuns = new System.Windows.Forms.GroupBox();
            lstRuns = new System.Windows.Forms.ListBox();
            btnRefreshRuns = new System.Windows.Forms.Button();
            btnOpenReport = new System.Windows.Forms.Button();
            btnOpenCsv = new System.Windows.Forms.Button();
            btnOpenRunsFolder = new System.Windows.Forms.Button();
            txtRunInfo = new System.Windows.Forms.TextBox();
            lblRunsNote = new System.Windows.Forms.Label();
            tabImport = new System.Windows.Forms.TabPage();
            tabLog = new System.Windows.Forms.TabPage();
            gbLogFiles = new System.Windows.Forms.GroupBox();
            lstLogFiles = new System.Windows.Forms.ListBox();
            btnLogRefresh = new System.Windows.Forms.Button();
            btnOpenLogFolder = new System.Windows.Forms.Button();
            lblLogNote = new System.Windows.Forms.Label();
            gbLogView = new System.Windows.Forms.GroupBox();
            rtbLogView = new System.Windows.Forms.RichTextBox();
            timerLog = new System.Windows.Forms.Timer(components);
            gbImport = new System.Windows.Forms.GroupBox();
            lblImportIntro = new System.Windows.Forms.Label();
            lblSgPath = new System.Windows.Forms.Label();
            txtSgPath = new System.Windows.Forms.TextBox();
            btnSgBrowse = new System.Windows.Forms.Button();
            lblXmlPath = new System.Windows.Forms.Label();
            txtXmlPath = new System.Windows.Forms.TextBox();
            btnXmlBrowse = new System.Windows.Forms.Button();
            btnAutoFind = new System.Windows.Forms.Button();
            btnImportRead = new System.Windows.Forms.Button();
            lblImportState = new System.Windows.Forms.Label();
            txtImportResult = new System.Windows.Forms.TextBox();
            pnlHeader.SuspendLayout();
            tabMain.SuspendLayout();
            tabConn.SuspendLayout();
            gbConn.SuspendLayout();
            gbParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStepsPerDeg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMotorType).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAccel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSpeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHomeSpeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHomeSteps).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudIncr).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMoveTimeout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHomeTimeout).BeginInit();
            gbState.SuspendLayout();
            gbLog.SuspendLayout();
            tabDebug.SuspendLayout();
            gbDbgPos.SuspendLayout();
            gbMove.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAbs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRel).BeginInit();
            gbDyn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDynSpeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDynAccel).BeginInit();
            gbRaw.SuspendLayout();
            tabStab.SuspendLayout();
            gbPlan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRounds).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDwell).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStabTimeout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVroCpd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVroTol).BeginInit();
            gbProg.SuspendLayout();
            gbChart.SuspendLayout();
            tabReport.SuspendLayout();
            gbRuns.SuspendLayout();
            tabImport.SuspendLayout();
            gbImport.SuspendLayout();
            tabLog.SuspendLayout();
            gbLogFiles.SuspendLayout();
            gbLogView.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 51, 102);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblVer);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(1104, 56);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("微软雅黑", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(16, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(236, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Velmex 转台测试工具";
            // 
            // lblVer
            // 
            lblVer.AutoSize = true;
            lblVer.ForeColor = System.Drawing.Color.FromArgb(190, 210, 235);
            lblVer.Location = new System.Drawing.Point(1018, 22);
            lblVer.Name = "lblVer";
            lblVer.Size = new System.Drawing.Size(41, 17);
            lblVer.TabIndex = 2;
            lblVer.Text = "v1.1.0";
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabConn);
            tabMain.Controls.Add(tabDebug);
            tabMain.Controls.Add(tabStab);
            tabMain.Controls.Add(tabReport);
            tabMain.Controls.Add(tabImport);
            tabMain.Controls.Add(tabLog);
            tabMain.Font = new System.Drawing.Font("微软雅黑", 9F);
            tabMain.Location = new System.Drawing.Point(8, 62);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new System.Drawing.Size(1088, 694);
            tabMain.TabIndex = 3;
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            // 
            // tabConn
            // 
            tabConn.BackColor = System.Drawing.Color.White;
            tabConn.Controls.Add(gbConn);
            tabConn.Controls.Add(gbParams);
            tabConn.Controls.Add(gbState);
            tabConn.Controls.Add(gbLog);
            tabConn.Location = new System.Drawing.Point(4, 26);
            tabConn.Name = "tabConn";
            tabConn.Padding = new System.Windows.Forms.Padding(3);
            tabConn.Size = new System.Drawing.Size(1080, 664);
            tabConn.TabIndex = 0;
            tabConn.Text = "连接与参数";
            // 
            // gbConn
            // 
            gbConn.Controls.Add(lblPort);
            gbConn.Controls.Add(cmbPort);
            gbConn.Controls.Add(btnRefreshPort);
            gbConn.Controls.Add(lblBaud);
            gbConn.Controls.Add(cmbBaud);
            gbConn.Controls.Add(btnOpen);
            gbConn.Controls.Add(lblConnState);
            gbConn.Controls.Add(lblCtrlStatus);
            gbConn.Controls.Add(lblRespTime);
            gbConn.Controls.Add(lblConnNote);
            gbConn.Location = new System.Drawing.Point(12, 12);
            gbConn.Name = "gbConn";
            gbConn.Size = new System.Drawing.Size(520, 180);
            gbConn.TabIndex = 0;
            gbConn.TabStop = false;
            gbConn.Text = "串口连接（VXM 控制器）";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new System.Drawing.Point(16, 40);
            lblPort.Name = "lblPort";
            lblPort.Size = new System.Drawing.Size(32, 17);
            lblPort.TabIndex = 0;
            lblPort.Text = "串口";
            // 
            // cmbPort
            // 
            cmbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbPort.Location = new System.Drawing.Point(70, 34);
            cmbPort.Name = "cmbPort";
            cmbPort.Size = new System.Drawing.Size(110, 25);
            cmbPort.TabIndex = 1;
            // 
            // btnRefreshPort
            // 
            btnRefreshPort.Location = new System.Drawing.Point(188, 32);
            btnRefreshPort.Name = "btnRefreshPort";
            btnRefreshPort.Size = new System.Drawing.Size(56, 30);
            btnRefreshPort.TabIndex = 2;
            btnRefreshPort.Text = "刷新";
            btnRefreshPort.UseVisualStyleBackColor = true;
            btnRefreshPort.Click += btnRefreshPort_Click;
            // 
            // lblBaud
            // 
            lblBaud.AutoSize = true;
            lblBaud.Location = new System.Drawing.Point(258, 40);
            lblBaud.Name = "lblBaud";
            lblBaud.Size = new System.Drawing.Size(44, 17);
            lblBaud.TabIndex = 3;
            lblBaud.Text = "波特率";
            // 
            // cmbBaud
            // 
            cmbBaud.Items.AddRange(new object[] { "9600", "19200", "38400" });
            cmbBaud.Location = new System.Drawing.Point(320, 34);
            cmbBaud.Name = "cmbBaud";
            cmbBaud.Size = new System.Drawing.Size(84, 25);
            cmbBaud.TabIndex = 4;
            // 
            // btnOpen
            // 
            btnOpen.Location = new System.Drawing.Point(416, 32);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new System.Drawing.Size(92, 30);
            btnOpen.TabIndex = 5;
            btnOpen.Text = "打开串口";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // lblConnState
            // 
            lblConnState.AutoSize = true;
            lblConnState.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            lblConnState.Location = new System.Drawing.Point(16, 82);
            lblConnState.Name = "lblConnState";
            lblConnState.Size = new System.Drawing.Size(80, 17);
            lblConnState.TabIndex = 6;
            lblConnState.Text = "状态：未连接";
            // 
            // lblCtrlStatus
            // 
            lblCtrlStatus.AutoSize = true;
            lblCtrlStatus.Location = new System.Drawing.Point(16, 108);
            lblCtrlStatus.Name = "lblCtrlStatus";
            lblCtrlStatus.Size = new System.Drawing.Size(69, 17);
            lblCtrlStatus.TabIndex = 7;
            lblCtrlStatus.Text = "控制器：—";
            // 
            // lblRespTime
            // 
            lblRespTime.AutoSize = true;
            lblRespTime.Location = new System.Drawing.Point(16, 132);
            lblRespTime.Name = "lblRespTime";
            lblRespTime.Size = new System.Drawing.Size(105, 17);
            lblRespTime.TabIndex = 8;
            lblRespTime.Text = "最近命令响应：—";
            // 
            // lblConnNote
            // 
            lblConnNote.AutoSize = true;
            lblConnNote.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblConnNote.ForeColor = System.Drawing.Color.DimGray;
            lblConnNote.Location = new System.Drawing.Point(16, 154);
            lblConnNote.Name = "lblConnNote";
            lblConnNote.Size = new System.Drawing.Size(417, 16);
            lblConnNote.TabIndex = 9;
            lblConnNote.Text = "9600 8N1；打开只握手不动电机；串口可从「配置读取」页读站上 ini/xml 自动填。";
            // 
            // gbParams
            // 
            gbParams.Controls.Add(lblStepsPerDeg);
            gbParams.Controls.Add(nudStepsPerDeg);
            gbParams.Controls.Add(lblStepsPerDegHint);
            gbParams.Controls.Add(lblDir);
            gbParams.Controls.Add(cmbDir);
            gbParams.Controls.Add(lblMotorType);
            gbParams.Controls.Add(nudMotorType);
            gbParams.Controls.Add(lblMotorTypeHint);
            gbParams.Controls.Add(lblAccel);
            gbParams.Controls.Add(nudAccel);
            gbParams.Controls.Add(lblSpeed);
            gbParams.Controls.Add(nudSpeed);
            gbParams.Controls.Add(lblHomeSpeed);
            gbParams.Controls.Add(nudHomeSpeed);
            gbParams.Controls.Add(lblHomeSteps);
            gbParams.Controls.Add(nudHomeSteps);
            gbParams.Controls.Add(lblHomeHint);
            gbParams.Controls.Add(lblIncr);
            gbParams.Controls.Add(nudIncr);
            gbParams.Controls.Add(lblIncrHint);
            gbParams.Controls.Add(lblMoveTO);
            gbParams.Controls.Add(nudMoveTimeout);
            gbParams.Controls.Add(lblHomeTO);
            gbParams.Controls.Add(nudHomeTimeout);
            gbParams.Controls.Add(lblLimit);
            gbParams.Controls.Add(cmbLimit);
            gbParams.Controls.Add(btnSaveParams);
            gbParams.Controls.Add(btnRestoreDefaults);
            gbParams.Controls.Add(btnStation);
            gbParams.Controls.Add(lblCfgNote);
            gbParams.Location = new System.Drawing.Point(12, 200);
            gbParams.Name = "gbParams";
            gbParams.Size = new System.Drawing.Size(520, 420);
            gbParams.TabIndex = 1;
            gbParams.TabStop = false;
            gbParams.Text = "转台参数（保存到 config.json）";
            // 
            // lblStepsPerDeg
            // 
            lblStepsPerDeg.AutoSize = true;
            lblStepsPerDeg.Location = new System.Drawing.Point(16, 36);
            lblStepsPerDeg.Name = "lblStepsPerDeg";
            lblStepsPerDeg.Size = new System.Drawing.Size(37, 17);
            lblStepsPerDeg.TabIndex = 0;
            lblStepsPerDeg.Text = "步/度";
            // 
            // nudStepsPerDeg
            // 
            nudStepsPerDeg.DecimalPlaces = 2;
            nudStepsPerDeg.Location = new System.Drawing.Point(144, 30);
            nudStepsPerDeg.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudStepsPerDeg.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudStepsPerDeg.Name = "nudStepsPerDeg";
            nudStepsPerDeg.Size = new System.Drawing.Size(90, 23);
            nudStepsPerDeg.TabIndex = 1;
            nudStepsPerDeg.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // lblStepsPerDegHint
            // 
            lblStepsPerDegHint.AutoSize = true;
            lblStepsPerDegHint.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblStepsPerDegHint.ForeColor = System.Drawing.Color.DimGray;
            lblStepsPerDegHint.Location = new System.Drawing.Point(240, 36);
            lblStepsPerDegHint.Name = "lblStepsPerDegHint";
            lblStepsPerDegHint.Size = new System.Drawing.Size(113, 16);
            lblStepsPerDegHint.TabIndex = 2;
            lblStepsPerDegHint.Text = "默认 40（0.025°/步）";
            // 
            // lblDir
            // 
            lblDir.AutoSize = true;
            lblDir.Location = new System.Drawing.Point(16, 68);
            lblDir.Name = "lblDir";
            lblDir.Size = new System.Drawing.Size(32, 17);
            lblDir.TabIndex = 3;
            lblDir.Text = "方向";
            // 
            // cmbDir
            // 
            cmbDir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbDir.Items.AddRange(new object[] { "负（-1，默认：-步/度 × 角度）", "正（+1：+步/度 × 角度）" });
            cmbDir.Location = new System.Drawing.Point(144, 62);
            cmbDir.Name = "cmbDir";
            cmbDir.Size = new System.Drawing.Size(250, 25);
            cmbDir.TabIndex = 4;
            // 
            // lblMotorType
            // 
            lblMotorType.AutoSize = true;
            lblMotorType.Location = new System.Drawing.Point(16, 100);
            lblMotorType.Name = "lblMotorType";
            lblMotorType.Size = new System.Drawing.Size(125, 17);
            lblMotorType.TabIndex = 5;
            lblMotorType.Text = "电机型号 MotorType";
            // 
            // nudMotorType
            // 
            nudMotorType.Location = new System.Drawing.Point(144, 94);
            nudMotorType.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            nudMotorType.Name = "nudMotorType";
            nudMotorType.Size = new System.Drawing.Size(90, 23);
            nudMotorType.TabIndex = 6;
            nudMotorType.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // lblMotorTypeHint
            // 
            lblMotorTypeHint.AutoSize = true;
            lblMotorTypeHint.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblMotorTypeHint.ForeColor = System.Drawing.Color.DimGray;
            lblMotorTypeHint.Location = new System.Drawing.Point(240, 100);
            lblMotorTypeHint.Name = "lblMotorTypeHint";
            lblMotorTypeHint.Size = new System.Drawing.Size(150, 16);
            lblMotorTypeHint.TabIndex = 7;
            lblMotorTypeHint.Text = "原站 4（B4836TS 转台电机）";
            // 
            // lblAccel
            // 
            lblAccel.AutoSize = true;
            lblAccel.Location = new System.Drawing.Point(16, 132);
            lblAccel.Name = "lblAccel";
            lblAccel.Size = new System.Drawing.Size(93, 17);
            lblAccel.TabIndex = 8;
            lblAccel.Text = "加速度 (1~127)";
            // 
            // nudAccel
            // 
            nudAccel.Location = new System.Drawing.Point(144, 126);
            nudAccel.Maximum = new decimal(new int[] { 127, 0, 0, 0 });
            nudAccel.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAccel.Name = "nudAccel";
            nudAccel.Size = new System.Drawing.Size(90, 23);
            nudAccel.TabIndex = 9;
            nudAccel.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new System.Drawing.Point(16, 164);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new System.Drawing.Size(109, 17);
            lblSpeed.TabIndex = 10;
            lblSpeed.Text = "运行速度（步/秒）";
            // 
            // nudSpeed
            // 
            nudSpeed.Location = new System.Drawing.Point(144, 158);
            nudSpeed.Maximum = new decimal(new int[] { 6000, 0, 0, 0 });
            nudSpeed.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSpeed.Name = "nudSpeed";
            nudSpeed.Size = new System.Drawing.Size(90, 23);
            nudSpeed.TabIndex = 11;
            nudSpeed.Value = new decimal(new int[] { 6000, 0, 0, 0 });
            // 
            // lblHomeSpeed
            // 
            lblHomeSpeed.AutoSize = true;
            lblHomeSpeed.Location = new System.Drawing.Point(16, 196);
            lblHomeSpeed.Name = "lblHomeSpeed";
            lblHomeSpeed.Size = new System.Drawing.Size(109, 17);
            lblHomeSpeed.TabIndex = 12;
            lblHomeSpeed.Text = "回零速度（步/秒）";
            // 
            // nudHomeSpeed
            // 
            nudHomeSpeed.Location = new System.Drawing.Point(144, 190);
            nudHomeSpeed.Maximum = new decimal(new int[] { 6000, 0, 0, 0 });
            nudHomeSpeed.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudHomeSpeed.Name = "nudHomeSpeed";
            nudHomeSpeed.Size = new System.Drawing.Size(90, 23);
            nudHomeSpeed.TabIndex = 13;
            nudHomeSpeed.Value = new decimal(new int[] { 800, 0, 0, 0 });
            // 
            // lblHomeSteps
            // 
            lblHomeSteps.AutoSize = true;
            lblHomeSteps.Location = new System.Drawing.Point(16, 228);
            lblHomeSteps.Name = "lblHomeSteps";
            lblHomeSteps.Size = new System.Drawing.Size(71, 17);
            lblHomeSteps.TabIndex = 14;
            lblHomeSteps.Text = "Home 步数";
            // 
            // nudHomeSteps
            // 
            nudHomeSteps.Location = new System.Drawing.Point(144, 222);
            nudHomeSteps.Maximum = new decimal(new int[] { 8388607, 0, 0, 0 });
            nudHomeSteps.Minimum = new decimal(new int[] { 8388607, 0, 0, int.MinValue });
            nudHomeSteps.Name = "nudHomeSteps";
            nudHomeSteps.Size = new System.Drawing.Size(104, 23);
            nudHomeSteps.TabIndex = 15;
            nudHomeSteps.Value = new decimal(new int[] { 3309, 0, 0, 0 });
            // 
            // lblHomeHint
            // 
            lblHomeHint.AutoSize = true;
            lblHomeHint.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblHomeHint.ForeColor = System.Drawing.Color.DimGray;
            lblHomeHint.Location = new System.Drawing.Point(252, 228);
            lblHomeHint.Name = "lblHomeHint";
            lblHomeHint.Size = new System.Drawing.Size(201, 16);
            lblHomeHint.TabIndex = 16;
            lblHomeHint.Text = "原站两份配置 3309 / 3350，以现场为准";
            // 
            // lblIncr
            // 
            lblIncr.AutoSize = true;
            lblIncr.Location = new System.Drawing.Point(16, 260);
            lblIncr.Name = "lblIncr";
            lblIncr.Size = new System.Drawing.Size(80, 17);
            lblIncr.TabIndex = 17;
            lblIncr.Text = "回零中间步数";
            // 
            // nudIncr
            // 
            nudIncr.Location = new System.Drawing.Point(144, 254);
            nudIncr.Maximum = new decimal(new int[] { 8388607, 0, 0, 0 });
            nudIncr.Name = "nudIncr";
            nudIncr.Size = new System.Drawing.Size(104, 23);
            nudIncr.TabIndex = 18;
            nudIncr.Value = new decimal(new int[] { 1200, 0, 0, 0 });
            // 
            // lblIncrHint
            // 
            lblIncrHint.AutoSize = true;
            lblIncrHint.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblIncrHint.ForeColor = System.Drawing.Color.DimGray;
            lblIncrHint.Location = new System.Drawing.Point(252, 260);
            lblIncrHint.Name = "lblIncrHint";
            lblIncrHint.Size = new System.Drawing.Size(178, 16);
            lblIncrHint.TabIndex = 19;
            lblIncrHint.Text = "IncrementalForHome，原站 1200";
            // 
            // lblMoveTO
            // 
            lblMoveTO.AutoSize = true;
            lblMoveTO.Location = new System.Drawing.Point(16, 292);
            lblMoveTO.Name = "lblMoveTO";
            lblMoveTO.Size = new System.Drawing.Size(92, 17);
            lblMoveTO.TabIndex = 20;
            lblMoveTO.Text = "定位超时（秒）";
            // 
            // nudMoveTimeout
            // 
            nudMoveTimeout.Location = new System.Drawing.Point(144, 286);
            nudMoveTimeout.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            nudMoveTimeout.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMoveTimeout.Name = "nudMoveTimeout";
            nudMoveTimeout.Size = new System.Drawing.Size(90, 23);
            nudMoveTimeout.TabIndex = 21;
            nudMoveTimeout.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // lblHomeTO
            // 
            lblHomeTO.AutoSize = true;
            lblHomeTO.Location = new System.Drawing.Point(16, 324);
            lblHomeTO.Name = "lblHomeTO";
            lblHomeTO.Size = new System.Drawing.Size(92, 17);
            lblHomeTO.TabIndex = 22;
            lblHomeTO.Text = "回零超时（秒）";
            // 
            // nudHomeTimeout
            // 
            nudHomeTimeout.Location = new System.Drawing.Point(144, 318);
            nudHomeTimeout.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            nudHomeTimeout.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudHomeTimeout.Name = "nudHomeTimeout";
            nudHomeTimeout.Size = new System.Drawing.Size(90, 23);
            nudHomeTimeout.TabIndex = 23;
            nudHomeTimeout.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // lblLimit
            // 
            lblLimit.AutoSize = true;
            lblLimit.Location = new System.Drawing.Point(16, 356);
            lblLimit.Name = "lblLimit";
            lblLimit.Size = new System.Drawing.Size(56, 17);
            lblLimit.TabIndex = 24;
            lblLimit.Text = "限位模式";
            // 
            // cmbLimit
            // 
            cmbLimit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbLimit.Items.AddRange(new object[] { "禁用 NO（-2）默认", "禁用 NC（2）", "启用 NO（-1）", "启用 NC（1）", "自动检测 NC（0）" });
            cmbLimit.Location = new System.Drawing.Point(144, 350);
            cmbLimit.Name = "cmbLimit";
            cmbLimit.Size = new System.Drawing.Size(180, 25);
            cmbLimit.TabIndex = 25;
            // 
            // btnSaveParams
            // 
            btnSaveParams.Location = new System.Drawing.Point(140, 382);
            btnSaveParams.Name = "btnSaveParams";
            btnSaveParams.Size = new System.Drawing.Size(100, 30);
            btnSaveParams.TabIndex = 26;
            btnSaveParams.Text = "保存参数";
            btnSaveParams.UseVisualStyleBackColor = true;
            btnSaveParams.Click += btnSaveParams_Click;
            // 
            // btnRestoreDefaults
            // 
            btnRestoreDefaults.Location = new System.Drawing.Point(250, 382);
            btnRestoreDefaults.Name = "btnRestoreDefaults";
            btnRestoreDefaults.Size = new System.Drawing.Size(100, 30);
            btnRestoreDefaults.TabIndex = 27;
            btnRestoreDefaults.Text = "恢复默认";
            btnRestoreDefaults.UseVisualStyleBackColor = true;
            btnRestoreDefaults.Click += btnRestoreDefaults_Click;
            // 
            // btnStation
            // 
            btnStation.BackColor = System.Drawing.Color.FromArgb(224, 236, 248);
            btnStation.Location = new System.Drawing.Point(360, 382);
            btnStation.Name = "btnStation";
            btnStation.Size = new System.Drawing.Size(136, 30);
            btnStation.TabIndex = 29;
            btnStation.Text = "原站设置";
            btnStation.UseVisualStyleBackColor = false;
            btnStation.Click += btnStation_Click;
            // 
            // lblCfgNote
            // 
            lblCfgNote.AutoSize = true;
            lblCfgNote.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblCfgNote.ForeColor = System.Drawing.Color.DimGray;
            lblCfgNote.Location = new System.Drawing.Point(16, 388);
            lblCfgNote.Name = "lblCfgNote";
            lblCfgNote.Size = new System.Drawing.Size(132, 16);
            lblCfgNote.TabIndex = 28;
            lblCfgNote.Text = "config.json（程序目录）";
            // 
            // gbState
            // 
            gbState.Controls.Add(lblAngleBig);
            gbState.Controls.Add(lblStepsBig);
            gbState.Controls.Add(lblStateInfo);
            gbState.Location = new System.Drawing.Point(544, 12);
            gbState.Name = "gbState";
            gbState.Size = new System.Drawing.Size(528, 330);
            gbState.TabIndex = 2;
            gbState.TabStop = false;
            gbState.Text = "当前位置（角度由 X 位置换算）";
            // 
            // lblAngleBig
            // 
            lblAngleBig.Font = new System.Drawing.Font("微软雅黑", 32F, System.Drawing.FontStyle.Bold);
            lblAngleBig.ForeColor = System.Drawing.Color.FromArgb(0, 80, 150);
            lblAngleBig.Location = new System.Drawing.Point(0, 60);
            lblAngleBig.Name = "lblAngleBig";
            lblAngleBig.Size = new System.Drawing.Size(528, 70);
            lblAngleBig.TabIndex = 0;
            lblAngleBig.Text = "0.000 °";
            lblAngleBig.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStepsBig
            // 
            lblStepsBig.Font = new System.Drawing.Font("微软雅黑", 11F);
            lblStepsBig.Location = new System.Drawing.Point(0, 140);
            lblStepsBig.Name = "lblStepsBig";
            lblStepsBig.Size = new System.Drawing.Size(528, 30);
            lblStepsBig.TabIndex = 1;
            lblStepsBig.Text = "位置步数：0";
            lblStepsBig.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStateInfo
            // 
            lblStateInfo.ForeColor = System.Drawing.Color.DimGray;
            lblStateInfo.Location = new System.Drawing.Point(24, 190);
            lblStateInfo.Name = "lblStateInfo";
            lblStateInfo.Size = new System.Drawing.Size(480, 110);
            lblStateInfo.TabIndex = 2;
            lblStateInfo.Text = "连接后点「调试 → 读位置」或转到角度后自动刷新。\r\n换算：角度 = 步数 ÷（方向 × 步/度）。\r\n原站口径：步/度 40、方向负 → -40 步/度，0.025°/步。";
            // 
            // gbLog
            // 
            gbLog.Controls.Add(rtbLog);
            gbLog.Location = new System.Drawing.Point(544, 350);
            gbLog.Name = "gbLog";
            gbLog.Size = new System.Drawing.Size(528, 270);
            gbLog.TabIndex = 3;
            gbLog.TabStop = false;
            gbLog.Text = "通信日志";
            // 
            // rtbLog
            // 
            rtbLog.BackColor = System.Drawing.Color.White;
            rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtbLog.Font = new System.Drawing.Font("Consolas", 9F);
            rtbLog.Location = new System.Drawing.Point(12, 26);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new System.Drawing.Size(504, 232);
            rtbLog.TabIndex = 0;
            rtbLog.Text = "";
            // 
            // tabDebug
            // 
            tabDebug.BackColor = System.Drawing.Color.White;
            tabDebug.Controls.Add(gbDbgPos);
            tabDebug.Controls.Add(gbMove);
            tabDebug.Controls.Add(gbDyn);
            tabDebug.Controls.Add(gbRaw);
            tabDebug.Location = new System.Drawing.Point(4, 26);
            tabDebug.Name = "tabDebug";
            tabDebug.Padding = new System.Windows.Forms.Padding(3);
            tabDebug.Size = new System.Drawing.Size(1080, 664);
            tabDebug.TabIndex = 1;
            tabDebug.Text = "调试";
            // 
            // gbDbgPos
            // 
            gbDbgPos.Controls.Add(lblDbgAngle);
            gbDbgPos.Controls.Add(lblDbgSteps);
            gbDbgPos.Controls.Add(btnReadPos);
            gbDbgPos.Controls.Add(lblDbgHint);
            gbDbgPos.Location = new System.Drawing.Point(12, 12);
            gbDbgPos.Name = "gbDbgPos";
            gbDbgPos.Size = new System.Drawing.Size(400, 200);
            gbDbgPos.TabIndex = 0;
            gbDbgPos.TabStop = false;
            gbDbgPos.Text = "位置";
            // 
            // lblDbgAngle
            // 
            lblDbgAngle.Font = new System.Drawing.Font("微软雅黑", 26F, System.Drawing.FontStyle.Bold);
            lblDbgAngle.ForeColor = System.Drawing.Color.FromArgb(0, 80, 150);
            lblDbgAngle.Location = new System.Drawing.Point(16, 34);
            lblDbgAngle.Name = "lblDbgAngle";
            lblDbgAngle.Size = new System.Drawing.Size(368, 60);
            lblDbgAngle.TabIndex = 0;
            lblDbgAngle.Text = "0.000 °";
            lblDbgAngle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDbgSteps
            // 
            lblDbgSteps.AutoSize = true;
            lblDbgSteps.Location = new System.Drawing.Point(16, 102);
            lblDbgSteps.Name = "lblDbgSteps";
            lblDbgSteps.Size = new System.Drawing.Size(51, 17);
            lblDbgSteps.TabIndex = 1;
            lblDbgSteps.Text = "步数：0";
            // 
            // btnReadPos
            // 
            btnReadPos.Location = new System.Drawing.Point(16, 140);
            btnReadPos.Name = "btnReadPos";
            btnReadPos.Size = new System.Drawing.Size(120, 34);
            btnReadPos.TabIndex = 2;
            btnReadPos.Text = "读位置 (X)";
            btnReadPos.UseVisualStyleBackColor = true;
            btnReadPos.Click += btnReadPos_Click;
            // 
            // lblDbgHint
            // 
            lblDbgHint.AutoSize = true;
            lblDbgHint.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblDbgHint.ForeColor = System.Drawing.Color.DimGray;
            lblDbgHint.Location = new System.Drawing.Point(150, 150);
            lblDbgHint.Name = "lblDbgHint";
            lblDbgHint.Size = new System.Drawing.Size(210, 16);
            lblDbgHint.TabIndex = 3;
            lblDbgHint.Text = "发 X，读 8 个字符（滤 ^），按步/度换算";
            // 
            // gbMove
            // 
            gbMove.Controls.Add(lblAbs);
            gbMove.Controls.Add(nudAbs);
            gbMove.Controls.Add(btnMoveAbs);
            gbMove.Controls.Add(lblRel);
            gbMove.Controls.Add(nudRel);
            gbMove.Controls.Add(btnRelPlus);
            gbMove.Controls.Add(btnRelMinus);
            gbMove.Controls.Add(btnHome);
            gbMove.Controls.Add(btnStop);
            gbMove.Controls.Add(btnDecel);
            gbMove.Controls.Add(lblMoveNote);
            gbMove.Location = new System.Drawing.Point(424, 12);
            gbMove.Name = "gbMove";
            gbMove.Size = new System.Drawing.Size(644, 200);
            gbMove.TabIndex = 1;
            gbMove.TabStop = false;
            gbMove.Text = "手动动作";
            // 
            // lblAbs
            // 
            lblAbs.AutoSize = true;
            lblAbs.Location = new System.Drawing.Point(16, 40);
            lblAbs.Name = "lblAbs";
            lblAbs.Size = new System.Drawing.Size(73, 17);
            lblAbs.TabIndex = 0;
            lblAbs.Text = "目标角度 (°)";
            // 
            // nudAbs
            // 
            nudAbs.DecimalPlaces = 2;
            nudAbs.Location = new System.Drawing.Point(108, 34);
            nudAbs.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            nudAbs.Minimum = new decimal(new int[] { 360, 0, 0, int.MinValue });
            nudAbs.Name = "nudAbs";
            nudAbs.Size = new System.Drawing.Size(90, 23);
            nudAbs.TabIndex = 1;
            // 
            // btnMoveAbs
            // 
            btnMoveAbs.Location = new System.Drawing.Point(212, 32);
            btnMoveAbs.Name = "btnMoveAbs";
            btnMoveAbs.Size = new System.Drawing.Size(100, 32);
            btnMoveAbs.TabIndex = 2;
            btnMoveAbs.Text = "转到角度";
            btnMoveAbs.UseVisualStyleBackColor = true;
            btnMoveAbs.Click += btnMoveAbs_Click;
            // 
            // lblRel
            // 
            lblRel.AutoSize = true;
            lblRel.Location = new System.Drawing.Point(16, 84);
            lblRel.Name = "lblRel";
            lblRel.Size = new System.Drawing.Size(49, 17);
            lblRel.TabIndex = 3;
            lblRel.Text = "相对 (°)";
            // 
            // nudRel
            // 
            nudRel.DecimalPlaces = 2;
            nudRel.Location = new System.Drawing.Point(108, 78);
            nudRel.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            nudRel.Minimum = new decimal(new int[] { 360, 0, 0, int.MinValue });
            nudRel.Name = "nudRel";
            nudRel.Size = new System.Drawing.Size(90, 23);
            nudRel.TabIndex = 4;
            nudRel.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // btnRelPlus
            // 
            btnRelPlus.Location = new System.Drawing.Point(212, 78);
            btnRelPlus.Name = "btnRelPlus";
            btnRelPlus.Size = new System.Drawing.Size(86, 32);
            btnRelPlus.TabIndex = 5;
            btnRelPlus.Text = "正转 (+)";
            btnRelPlus.UseVisualStyleBackColor = true;
            btnRelPlus.Click += btnRelPlus_Click;
            // 
            // btnRelMinus
            // 
            btnRelMinus.Location = new System.Drawing.Point(304, 78);
            btnRelMinus.Name = "btnRelMinus";
            btnRelMinus.Size = new System.Drawing.Size(86, 32);
            btnRelMinus.TabIndex = 6;
            btnRelMinus.Text = "反转 (-)";
            btnRelMinus.UseVisualStyleBackColor = true;
            btnRelMinus.Click += btnRelMinus_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = System.Drawing.Color.FromArgb(224, 236, 248);
            btnHome.Location = new System.Drawing.Point(420, 32);
            btnHome.Name = "btnHome";
            btnHome.Size = new System.Drawing.Size(150, 32);
            btnHome.TabIndex = 7;
            btnHome.Text = "回零（完整序列）";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = System.Drawing.Color.Firebrick;
            btnStop.ForeColor = System.Drawing.Color.White;
            btnStop.Location = new System.Drawing.Point(420, 76);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(150, 32);
            btnStop.TabIndex = 8;
            btnStop.Text = "立即停止 K";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // btnDecel
            // 
            btnDecel.Location = new System.Drawing.Point(578, 76);
            btnDecel.Name = "btnDecel";
            btnDecel.Size = new System.Drawing.Size(56, 32);
            btnDecel.TabIndex = 9;
            btnDecel.Text = "减速 D";
            btnDecel.UseVisualStyleBackColor = true;
            btnDecel.Click += btnDecel_Click;
            // 
            // lblMoveNote
            // 
            lblMoveNote.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblMoveNote.ForeColor = System.Drawing.Color.DimGray;
            lblMoveNote.Location = new System.Drawing.Point(16, 130);
            lblMoveNote.Name = "lblMoveNote";
            lblMoveNote.Size = new System.Drawing.Size(610, 56);
            lblMoveNote.TabIndex = 10;
            lblMoveNote.Text = "回零序列：C → setM → setL → A → S(回零速度) → I1M-0 → I1M中间步数 → I1M-0 → I1MHome步数 → IA1M-0 → IA1M0 → R\r\n转角度：C → IA1M{步数}, → R（等 ^）；停止：K 立即停 / D 减速停";
            // 
            // gbDyn
            // 
            gbDyn.Controls.Add(lblDynSpeed);
            gbDyn.Controls.Add(nudDynSpeed);
            gbDyn.Controls.Add(btnSetSpeed);
            gbDyn.Controls.Add(lblDynAccel);
            gbDyn.Controls.Add(nudDynAccel);
            gbDyn.Controls.Add(btnSetAccel);
            gbDyn.Controls.Add(chkRestoreAfterHome);
            gbDyn.Controls.Add(lblDynNote);
            gbDyn.Location = new System.Drawing.Point(12, 222);
            gbDyn.Name = "gbDyn";
            gbDyn.Size = new System.Drawing.Size(400, 190);
            gbDyn.TabIndex = 2;
            gbDyn.TabStop = false;
            gbDyn.Text = "动态参数（连接后生效）";
            // 
            // lblDynSpeed
            // 
            lblDynSpeed.AutoSize = true;
            lblDynSpeed.Location = new System.Drawing.Point(16, 40);
            lblDynSpeed.Name = "lblDynSpeed";
            lblDynSpeed.Size = new System.Drawing.Size(85, 17);
            lblDynSpeed.TabIndex = 0;
            lblDynSpeed.Text = "速度（步/秒）";
            // 
            // nudDynSpeed
            // 
            nudDynSpeed.Location = new System.Drawing.Point(130, 34);
            nudDynSpeed.Maximum = new decimal(new int[] { 6000, 0, 0, 0 });
            nudDynSpeed.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDynSpeed.Name = "nudDynSpeed";
            nudDynSpeed.Size = new System.Drawing.Size(90, 23);
            nudDynSpeed.TabIndex = 1;
            nudDynSpeed.Value = new decimal(new int[] { 6000, 0, 0, 0 });
            // 
            // btnSetSpeed
            // 
            btnSetSpeed.Location = new System.Drawing.Point(236, 32);
            btnSetSpeed.Name = "btnSetSpeed";
            btnSetSpeed.Size = new System.Drawing.Size(110, 32);
            btnSetSpeed.TabIndex = 2;
            btnSetSpeed.Text = "设置速度";
            btnSetSpeed.UseVisualStyleBackColor = true;
            btnSetSpeed.Click += btnSetSpeed_Click;
            // 
            // lblDynAccel
            // 
            lblDynAccel.AutoSize = true;
            lblDynAccel.Location = new System.Drawing.Point(16, 86);
            lblDynAccel.Name = "lblDynAccel";
            lblDynAccel.Size = new System.Drawing.Size(93, 17);
            lblDynAccel.TabIndex = 3;
            lblDynAccel.Text = "加速度 (1~127)";
            // 
            // nudDynAccel
            // 
            nudDynAccel.Location = new System.Drawing.Point(130, 80);
            nudDynAccel.Maximum = new decimal(new int[] { 127, 0, 0, 0 });
            nudDynAccel.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDynAccel.Name = "nudDynAccel";
            nudDynAccel.Size = new System.Drawing.Size(90, 23);
            nudDynAccel.TabIndex = 4;
            nudDynAccel.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // btnSetAccel
            // 
            btnSetAccel.Location = new System.Drawing.Point(236, 78);
            btnSetAccel.Name = "btnSetAccel";
            btnSetAccel.Size = new System.Drawing.Size(110, 32);
            btnSetAccel.TabIndex = 5;
            btnSetAccel.Text = "设置加速度";
            btnSetAccel.UseVisualStyleBackColor = true;
            btnSetAccel.Click += btnSetAccel_Click;
            // 
            // chkRestoreAfterHome
            // 
            chkRestoreAfterHome.AutoSize = true;
            chkRestoreAfterHome.Checked = true;
            chkRestoreAfterHome.CheckState = System.Windows.Forms.CheckState.Checked;
            chkRestoreAfterHome.Location = new System.Drawing.Point(16, 118);
            chkRestoreAfterHome.Name = "chkRestoreAfterHome";
            chkRestoreAfterHome.Size = new System.Drawing.Size(272, 21);
            chkRestoreAfterHome.TabIndex = 7;
            chkRestoreAfterHome.Text = "回零完成后恢复运行速度/加速度（原站做法）";
            chkRestoreAfterHome.UseVisualStyleBackColor = true;
            // 
            // lblDynNote
            // 
            lblDynNote.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblDynNote.ForeColor = System.Drawing.Color.DimGray;
            lblDynNote.Location = new System.Drawing.Point(16, 146);
            lblDynNote.Name = "lblDynNote";
            lblDynNote.Size = new System.Drawing.Size(370, 36);
            lblDynNote.TabIndex = 6;
            lblDynNote.Text = "发送 C → S1M… / A1M… → R；只影响控制器当前设置，不改 config.json。";
            // 
            // gbRaw
            // 
            gbRaw.Controls.Add(txtRaw);
            gbRaw.Controls.Add(btnSendRaw);
            gbRaw.Controls.Add(lblRawNote);
            gbRaw.Controls.Add(rtbResp);
            gbRaw.Location = new System.Drawing.Point(424, 222);
            gbRaw.Name = "gbRaw";
            gbRaw.Size = new System.Drawing.Size(644, 190);
            gbRaw.TabIndex = 3;
            gbRaw.TabStop = false;
            gbRaw.Text = "原始命令（调试）";
            // 
            // txtRaw
            // 
            txtRaw.Font = new System.Drawing.Font("Consolas", 10F);
            txtRaw.Location = new System.Drawing.Point(16, 34);
            txtRaw.Name = "txtRaw";
            txtRaw.Size = new System.Drawing.Size(470, 23);
            txtRaw.TabIndex = 0;
            // 
            // btnSendRaw
            // 
            btnSendRaw.Location = new System.Drawing.Point(498, 32);
            btnSendRaw.Name = "btnSendRaw";
            btnSendRaw.Size = new System.Drawing.Size(80, 30);
            btnSendRaw.TabIndex = 1;
            btnSendRaw.Text = "发送";
            btnSendRaw.UseVisualStyleBackColor = true;
            btnSendRaw.Click += btnSendRaw_Click;
            // 
            // lblRawNote
            // 
            lblRawNote.AutoSize = true;
            lblRawNote.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblRawNote.ForeColor = System.Drawing.Color.DimGray;
            lblRawNote.Location = new System.Drawing.Point(16, 68);
            lblRawNote.Name = "lblRawNote";
            lblRawNote.Size = new System.Drawing.Size(309, 16);
            lblRawNote.TabIndex = 2;
            lblRawNote.Text = "自动补逗号（若末尾没有 ,）；例如 X、V、S1M3000、IA1M0";
            // 
            // rtbResp
            // 
            rtbResp.BackColor = System.Drawing.Color.White;
            rtbResp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtbResp.Font = new System.Drawing.Font("Consolas", 9F);
            rtbResp.Location = new System.Drawing.Point(16, 96);
            rtbResp.Name = "rtbResp";
            rtbResp.ReadOnly = true;
            rtbResp.Size = new System.Drawing.Size(612, 82);
            rtbResp.TabIndex = 3;
            rtbResp.Text = "";
            // 
            // tabStab
            // 
            tabStab.BackColor = System.Drawing.Color.White;
            tabStab.Controls.Add(gbPlan);
            tabStab.Controls.Add(gbProg);
            tabStab.Controls.Add(gbChart);
            tabStab.Location = new System.Drawing.Point(4, 26);
            tabStab.Name = "tabStab";
            tabStab.Padding = new System.Windows.Forms.Padding(3);
            tabStab.Size = new System.Drawing.Size(1080, 664);
            tabStab.TabIndex = 2;
            tabStab.Text = "稳定性测试";
            // 
            // gbPlan
            // 
            gbPlan.Controls.Add(lblAngles);
            gbPlan.Controls.Add(txtAngles);
            gbPlan.Controls.Add(lblRounds);
            gbPlan.Controls.Add(nudRounds);
            gbPlan.Controls.Add(lblDwell);
            gbPlan.Controls.Add(nudDwell);
            gbPlan.Controls.Add(lblStabTO);
            gbPlan.Controls.Add(nudStabTimeout);
            gbPlan.Controls.Add(chkVro);
            gbPlan.Controls.Add(lblVroPort);
            gbPlan.Controls.Add(cmbVroPort);
            gbPlan.Controls.Add(lblVroBaud);
            gbPlan.Controls.Add(cmbVroBaud);
            gbPlan.Controls.Add(lblVroCpd);
            gbPlan.Controls.Add(nudVroCpd);
            gbPlan.Controls.Add(lblVroTol);
            gbPlan.Controls.Add(nudVroTol);
            gbPlan.Controls.Add(btnVroZero);
            gbPlan.Controls.Add(btnStartTest);
            gbPlan.Controls.Add(btnStopTest);
            gbPlan.Controls.Add(lblStabNote);
            gbPlan.Location = new System.Drawing.Point(12, 12);
            gbPlan.Name = "gbPlan";
            gbPlan.Size = new System.Drawing.Size(1060, 190);
            gbPlan.TabIndex = 0;
            gbPlan.TabStop = false;
            gbPlan.Text = "测试方案";
            // 
            // lblAngles
            // 
            lblAngles.AutoSize = true;
            lblAngles.Location = new System.Drawing.Point(16, 40);
            lblAngles.Name = "lblAngles";
            lblAngles.Size = new System.Drawing.Size(133, 17);
            lblAngles.TabIndex = 0;
            lblAngles.Text = "角度序列 (°)，逗号分隔";
            // 
            // txtAngles
            // 
            txtAngles.Font = new System.Drawing.Font("Consolas", 10F);
            txtAngles.Location = new System.Drawing.Point(176, 34);
            txtAngles.Name = "txtAngles";
            txtAngles.Size = new System.Drawing.Size(200, 23);
            txtAngles.TabIndex = 1;
            txtAngles.Text = "0,-65,90,0";
            // 
            // lblRounds
            // 
            lblRounds.AutoSize = true;
            lblRounds.Location = new System.Drawing.Point(396, 40);
            lblRounds.Name = "lblRounds";
            lblRounds.Size = new System.Drawing.Size(56, 17);
            lblRounds.TabIndex = 2;
            lblRounds.Text = "循环轮数";
            // 
            // nudRounds
            // 
            nudRounds.Location = new System.Drawing.Point(464, 34);
            nudRounds.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudRounds.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRounds.Name = "nudRounds";
            nudRounds.Size = new System.Drawing.Size(70, 23);
            nudRounds.TabIndex = 3;
            nudRounds.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // lblDwell
            // 
            lblDwell.AutoSize = true;
            lblDwell.Location = new System.Drawing.Point(552, 40);
            lblDwell.Name = "lblDwell";
            lblDwell.Size = new System.Drawing.Size(81, 17);
            lblDwell.TabIndex = 4;
            lblDwell.Text = "每点停留(ms)";
            // 
            // nudDwell
            // 
            nudDwell.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudDwell.Location = new System.Drawing.Point(644, 34);
            nudDwell.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
            nudDwell.Name = "nudDwell";
            nudDwell.Size = new System.Drawing.Size(70, 23);
            nudDwell.TabIndex = 5;
            nudDwell.Value = new decimal(new int[] { 300, 0, 0, 0 });
            // 
            // lblStabTO
            // 
            lblStabTO.AutoSize = true;
            lblStabTO.Location = new System.Drawing.Point(730, 40);
            lblStabTO.Name = "lblStabTO";
            lblStabTO.Size = new System.Drawing.Size(52, 17);
            lblStabTO.TabIndex = 6;
            lblStabTO.Text = "超时(秒)";
            // 
            // nudStabTimeout
            // 
            nudStabTimeout.Location = new System.Drawing.Point(804, 34);
            nudStabTimeout.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            nudStabTimeout.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudStabTimeout.Name = "nudStabTimeout";
            nudStabTimeout.Size = new System.Drawing.Size(64, 23);
            nudStabTimeout.TabIndex = 7;
            nudStabTimeout.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // chkVro
            // 
            chkVro.AutoSize = true;
            chkVro.Location = new System.Drawing.Point(16, 80);
            chkVro.Name = "chkVro";
            chkVro.Size = new System.Drawing.Size(193, 21);
            chkVro.TabIndex = 8;
            chkVro.Text = "启用 VRO 角度表对照（可选）";
            chkVro.UseVisualStyleBackColor = true;
            chkVro.CheckedChanged += chkVro_CheckedChanged;
            // 
            // lblVroPort
            // 
            lblVroPort.AutoSize = true;
            lblVroPort.Location = new System.Drawing.Point(262, 84);
            lblVroPort.Name = "lblVroPort";
            lblVroPort.Size = new System.Drawing.Size(62, 17);
            lblVroPort.TabIndex = 9;
            lblVroPort.Text = "VRO 串口";
            // 
            // cmbVroPort
            // 
            cmbVroPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbVroPort.Location = new System.Drawing.Point(330, 78);
            cmbVroPort.Name = "cmbVroPort";
            cmbVroPort.Size = new System.Drawing.Size(100, 25);
            cmbVroPort.TabIndex = 10;
            // 
            // lblVroBaud
            // 
            lblVroBaud.AutoSize = true;
            lblVroBaud.Location = new System.Drawing.Point(446, 84);
            lblVroBaud.Name = "lblVroBaud";
            lblVroBaud.Size = new System.Drawing.Size(32, 17);
            lblVroBaud.TabIndex = 11;
            lblVroBaud.Text = "波特";
            // 
            // cmbVroBaud
            // 
            cmbVroBaud.Items.AddRange(new object[] { "9600", "19200", "38400" });
            cmbVroBaud.Location = new System.Drawing.Point(490, 78);
            cmbVroBaud.Name = "cmbVroBaud";
            cmbVroBaud.Size = new System.Drawing.Size(80, 25);
            cmbVroBaud.TabIndex = 12;
            // 
            // lblVroCpd
            // 
            lblVroCpd.AutoSize = true;
            lblVroCpd.Location = new System.Drawing.Point(586, 84);
            lblVroCpd.Name = "lblVroCpd";
            lblVroCpd.Size = new System.Drawing.Size(49, 17);
            lblVroCpd.TabIndex = 13;
            lblVroCpd.Text = "计数/度";
            // 
            // nudVroCpd
            // 
            nudVroCpd.DecimalPlaces = 2;
            nudVroCpd.Location = new System.Drawing.Point(650, 78);
            nudVroCpd.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudVroCpd.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            nudVroCpd.Name = "nudVroCpd";
            nudVroCpd.Size = new System.Drawing.Size(70, 23);
            nudVroCpd.TabIndex = 14;
            nudVroCpd.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // lblVroTol
            // 
            lblVroTol.AutoSize = true;
            lblVroTol.Location = new System.Drawing.Point(740, 84);
            lblVroTol.Name = "lblVroTol";
            lblVroTol.Size = new System.Drawing.Size(69, 17);
            lblVroTol.TabIndex = 15;
            lblVroTol.Text = "允许偏差(°)";
            // 
            // nudVroTol
            // 
            nudVroTol.DecimalPlaces = 2;
            nudVroTol.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudVroTol.Location = new System.Drawing.Point(840, 78);
            nudVroTol.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
            nudVroTol.Name = "nudVroTol";
            nudVroTol.Size = new System.Drawing.Size(70, 23);
            nudVroTol.TabIndex = 16;
            nudVroTol.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // btnVroZero
            // 
            btnVroZero.Location = new System.Drawing.Point(930, 76);
            btnVroZero.Name = "btnVroZero";
            btnVroZero.Size = new System.Drawing.Size(110, 30);
            btnVroZero.TabIndex = 17;
            btnVroZero.Text = "VRO 清零 (<)";
            btnVroZero.UseVisualStyleBackColor = true;
            btnVroZero.Click += btnVroZero_Click;
            // 
            // btnStartTest
            // 
            btnStartTest.BackColor = System.Drawing.Color.FromArgb(0, 110, 60);
            btnStartTest.ForeColor = System.Drawing.Color.White;
            btnStartTest.Location = new System.Drawing.Point(16, 130);
            btnStartTest.Name = "btnStartTest";
            btnStartTest.Size = new System.Drawing.Size(140, 38);
            btnStartTest.TabIndex = 18;
            btnStartTest.Text = "开始测试";
            btnStartTest.UseVisualStyleBackColor = false;
            btnStartTest.Click += btnStartTest_Click;
            // 
            // btnStopTest
            // 
            btnStopTest.Enabled = false;
            btnStopTest.Location = new System.Drawing.Point(172, 130);
            btnStopTest.Name = "btnStopTest";
            btnStopTest.Size = new System.Drawing.Size(120, 38);
            btnStopTest.TabIndex = 19;
            btnStopTest.Text = "停止测试";
            btnStopTest.UseVisualStyleBackColor = true;
            btnStopTest.Click += btnStopTest_Click;
            // 
            // lblStabNote
            // 
            lblStabNote.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblStabNote.ForeColor = System.Drawing.Color.DimGray;
            lblStabNote.Location = new System.Drawing.Point(310, 136);
            lblStabNote.Name = "lblStabNote";
            lblStabNote.Size = new System.Drawing.Size(730, 44);
            lblStabNote.TabIndex = 20;
            lblStabNote.Text = "接 VRO：判据含实际角度偏差 ≤ 允许偏差；不接 VRO：只验证指令响应、超时与回读一致，报告会注明“未验证实际位移”。\r\n循环中可随时点「停止测试」（发 K 立即停）。";
            // 
            // gbProg
            // 
            gbProg.Controls.Add(lblProgress);
            gbProg.Controls.Add(progressBar1);
            gbProg.Controls.Add(lblStats);
            gbProg.Controls.Add(lblVerdict);
            gbProg.Location = new System.Drawing.Point(12, 212);
            gbProg.Name = "gbProg";
            gbProg.Size = new System.Drawing.Size(620, 420);
            gbProg.TabIndex = 1;
            gbProg.TabStop = false;
            gbProg.Text = "进度与统计";
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Location = new System.Drawing.Point(16, 32);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new System.Drawing.Size(137, 17);
            lblProgress.TabIndex = 0;
            lblProgress.Text = "第 0 / 0 轮 · 第 0 / 0 点";
            // 
            // progressBar1
            // 
            progressBar1.Location = new System.Drawing.Point(16, 62);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new System.Drawing.Size(588, 22);
            progressBar1.TabIndex = 1;
            // 
            // lblStats
            // 
            lblStats.Font = new System.Drawing.Font("微软雅黑", 10F);
            lblStats.Location = new System.Drawing.Point(16, 98);
            lblStats.Name = "lblStats";
            lblStats.Size = new System.Drawing.Size(588, 250);
            lblStats.TabIndex = 2;
            lblStats.Text = "尚未开始测试。\r\n";
            // 
            // lblVerdict
            // 
            lblVerdict.Font = new System.Drawing.Font("微软雅黑", 18F, System.Drawing.FontStyle.Bold);
            lblVerdict.ForeColor = System.Drawing.Color.Gray;
            lblVerdict.Location = new System.Drawing.Point(16, 356);
            lblVerdict.Name = "lblVerdict";
            lblVerdict.Size = new System.Drawing.Size(588, 44);
            lblVerdict.TabIndex = 3;
            lblVerdict.Text = "未开始";
            // 
            // gbChart
            // 
            gbChart.Controls.Add(pnlChart);
            gbChart.Location = new System.Drawing.Point(644, 212);
            gbChart.Name = "gbChart";
            gbChart.Size = new System.Drawing.Size(428, 420);
            gbChart.TabIndex = 2;
            gbChart.TabStop = false;
            gbChart.Text = "偏差曲线（每点，度）";
            // 
            // pnlChart
            // 
            pnlChart.BackColor = System.Drawing.Color.White;
            pnlChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlChart.Location = new System.Drawing.Point(12, 26);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new System.Drawing.Size(404, 382);
            pnlChart.TabIndex = 0;
            pnlChart.Paint += pnlChart_Paint;
            // 
            // tabReport
            // 
            tabReport.BackColor = System.Drawing.Color.White;
            tabReport.Controls.Add(gbRuns);
            tabReport.Location = new System.Drawing.Point(4, 26);
            tabReport.Name = "tabReport";
            tabReport.Padding = new System.Windows.Forms.Padding(3);
            tabReport.Size = new System.Drawing.Size(1080, 664);
            tabReport.TabIndex = 3;
            tabReport.Text = "报告";
            // 
            // gbRuns
            // 
            gbRuns.Controls.Add(lstRuns);
            gbRuns.Controls.Add(btnRefreshRuns);
            gbRuns.Controls.Add(btnOpenReport);
            gbRuns.Controls.Add(btnOpenCsv);
            gbRuns.Controls.Add(btnOpenRunsFolder);
            gbRuns.Controls.Add(txtRunInfo);
            gbRuns.Controls.Add(lblRunsNote);
            gbRuns.Location = new System.Drawing.Point(12, 12);
            gbRuns.Name = "gbRuns";
            gbRuns.Size = new System.Drawing.Size(1060, 600);
            gbRuns.TabIndex = 0;
            gbRuns.TabStop = false;
            gbRuns.Text = "测试记录（runs 目录）";
            // 
            // lstRuns
            // 
            lstRuns.Font = new System.Drawing.Font("Consolas", 9F);
            lstRuns.FormattingEnabled = true;
            lstRuns.ItemHeight = 14;
            lstRuns.Location = new System.Drawing.Point(16, 30);
            lstRuns.Name = "lstRuns";
            lstRuns.Size = new System.Drawing.Size(660, 494);
            lstRuns.TabIndex = 0;
            lstRuns.SelectedIndexChanged += lstRuns_SelectedIndexChanged;
            // 
            // btnRefreshRuns
            // 
            btnRefreshRuns.Location = new System.Drawing.Point(692, 30);
            btnRefreshRuns.Name = "btnRefreshRuns";
            btnRefreshRuns.Size = new System.Drawing.Size(150, 34);
            btnRefreshRuns.TabIndex = 1;
            btnRefreshRuns.Text = "刷新";
            btnRefreshRuns.UseVisualStyleBackColor = true;
            btnRefreshRuns.Click += btnRefreshRuns_Click;
            // 
            // btnOpenReport
            // 
            btnOpenReport.Location = new System.Drawing.Point(692, 74);
            btnOpenReport.Name = "btnOpenReport";
            btnOpenReport.Size = new System.Drawing.Size(150, 34);
            btnOpenReport.TabIndex = 2;
            btnOpenReport.Text = "打开报告 (HTML)";
            btnOpenReport.UseVisualStyleBackColor = true;
            btnOpenReport.Click += btnOpenReport_Click;
            // 
            // btnOpenCsv
            // 
            btnOpenCsv.Location = new System.Drawing.Point(692, 118);
            btnOpenCsv.Name = "btnOpenCsv";
            btnOpenCsv.Size = new System.Drawing.Size(150, 34);
            btnOpenCsv.TabIndex = 3;
            btnOpenCsv.Text = "打开明细 (CSV)";
            btnOpenCsv.UseVisualStyleBackColor = true;
            btnOpenCsv.Click += btnOpenCsv_Click;
            // 
            // btnOpenRunsFolder
            // 
            btnOpenRunsFolder.Location = new System.Drawing.Point(692, 162);
            btnOpenRunsFolder.Name = "btnOpenRunsFolder";
            btnOpenRunsFolder.Size = new System.Drawing.Size(150, 34);
            btnOpenRunsFolder.TabIndex = 4;
            btnOpenRunsFolder.Text = "打开 runs 目录";
            btnOpenRunsFolder.UseVisualStyleBackColor = true;
            btnOpenRunsFolder.Click += btnOpenRunsFolder_Click;
            // 
            // txtRunInfo
            // 
            txtRunInfo.Font = new System.Drawing.Font("微软雅黑", 9F);
            txtRunInfo.Location = new System.Drawing.Point(692, 212);
            txtRunInfo.Multiline = true;
            txtRunInfo.Name = "txtRunInfo";
            txtRunInfo.ReadOnly = true;
            txtRunInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtRunInfo.Size = new System.Drawing.Size(352, 318);
            txtRunInfo.TabIndex = 5;
            txtRunInfo.Text = "选中左侧一条记录查看摘要。";
            // 
            // lblRunsNote
            // 
            lblRunsNote.AutoSize = true;
            lblRunsNote.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblRunsNote.ForeColor = System.Drawing.Color.DimGray;
            lblRunsNote.Location = new System.Drawing.Point(16, 556);
            lblRunsNote.Name = "lblRunsNote";
            lblRunsNote.Size = new System.Drawing.Size(378, 16);
            lblRunsNote.TabIndex = 6;
            lblRunsNote.Text = "完成稳定性测试后自动在程序目录 runs\\ 下生成 run_<时间>.csv 与 .html。";
            // 
            // tabImport
            // 
            tabImport.BackColor = System.Drawing.Color.White;
            tabImport.Controls.Add(gbImport);
            tabImport.Location = new System.Drawing.Point(4, 26);
            tabImport.Name = "tabImport";
            tabImport.Padding = new System.Windows.Forms.Padding(3);
            tabImport.Size = new System.Drawing.Size(1080, 664);
            tabImport.TabIndex = 4;
            tabImport.Text = "配置读取";
            // 
            // gbImport
            // 
            gbImport.Controls.Add(lblImportIntro);
            gbImport.Controls.Add(lblSgPath);
            gbImport.Controls.Add(txtSgPath);
            gbImport.Controls.Add(btnSgBrowse);
            gbImport.Controls.Add(lblXmlPath);
            gbImport.Controls.Add(txtXmlPath);
            gbImport.Controls.Add(btnXmlBrowse);
            gbImport.Controls.Add(btnAutoFind);
            gbImport.Controls.Add(btnImportRead);
            gbImport.Controls.Add(lblImportState);
            gbImport.Controls.Add(txtImportResult);
            gbImport.Location = new System.Drawing.Point(12, 12);
            gbImport.Name = "gbImport";
            gbImport.Size = new System.Drawing.Size(1060, 620);
            gbImport.TabIndex = 0;
            gbImport.TabStop = false;
            gbImport.Text = "从 TestStand 站配置读取串口与转台参数";
            // 
            // lblImportIntro
            // 
            lblImportIntro.Font = new System.Drawing.Font("微软雅黑", 9F);
            lblImportIntro.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            lblImportIntro.Location = new System.Drawing.Point(16, 28);
            lblImportIntro.Name = "lblImportIntro";
            lblImportIntro.Size = new System.Drawing.Size(1020, 46);
            lblImportIntro.TabIndex = 0;
            lblImportIntro.Text = "选现场站上的两个配置文件（或点「自动查找」）：StationGlobals.ini → VRO 串口号 / 波特率 / HasVelmexEncoder（原站站上为 COM13、9600）；StationSettings.xml → VXM 串口（原站 COM1）与 Motor1 参数（MotorType、加速度、速度、回零速度、Home 步数、中间步数）。";
            // 
            // lblSgPath
            // 
            lblSgPath.AutoSize = true;
            lblSgPath.Location = new System.Drawing.Point(16, 98);
            lblSgPath.Name = "lblSgPath";
            lblSgPath.Size = new System.Drawing.Size(108, 17);
            lblSgPath.TabIndex = 1;
            lblSgPath.Text = "StationGlobals.ini";
            // 
            // txtSgPath
            // 
            txtSgPath.Font = new System.Drawing.Font("Consolas", 9F);
            txtSgPath.Location = new System.Drawing.Point(150, 92);
            txtSgPath.Name = "txtSgPath";
            txtSgPath.Size = new System.Drawing.Size(620, 22);
            txtSgPath.TabIndex = 2;
            // 
            // btnSgBrowse
            // 
            btnSgBrowse.Location = new System.Drawing.Point(780, 90);
            btnSgBrowse.Name = "btnSgBrowse";
            btnSgBrowse.Size = new System.Drawing.Size(110, 30);
            btnSgBrowse.TabIndex = 3;
            btnSgBrowse.Text = "浏览...";
            btnSgBrowse.UseVisualStyleBackColor = true;
            btnSgBrowse.Click += btnSgBrowse_Click;
            // 
            // lblXmlPath
            // 
            lblXmlPath.AutoSize = true;
            lblXmlPath.Location = new System.Drawing.Point(16, 142);
            lblXmlPath.Name = "lblXmlPath";
            lblXmlPath.Size = new System.Drawing.Size(124, 17);
            lblXmlPath.TabIndex = 4;
            lblXmlPath.Text = "StationSettings.xml";
            // 
            // txtXmlPath
            // 
            txtXmlPath.Font = new System.Drawing.Font("Consolas", 9F);
            txtXmlPath.Location = new System.Drawing.Point(150, 136);
            txtXmlPath.Name = "txtXmlPath";
            txtXmlPath.Size = new System.Drawing.Size(620, 22);
            txtXmlPath.TabIndex = 5;
            // 
            // btnXmlBrowse
            // 
            btnXmlBrowse.Location = new System.Drawing.Point(780, 134);
            btnXmlBrowse.Name = "btnXmlBrowse";
            btnXmlBrowse.Size = new System.Drawing.Size(110, 30);
            btnXmlBrowse.TabIndex = 6;
            btnXmlBrowse.Text = "浏览...";
            btnXmlBrowse.UseVisualStyleBackColor = true;
            btnXmlBrowse.Click += btnXmlBrowse_Click;
            // 
            // btnAutoFind
            // 
            btnAutoFind.Location = new System.Drawing.Point(16, 184);
            btnAutoFind.Name = "btnAutoFind";
            btnAutoFind.Size = new System.Drawing.Size(140, 34);
            btnAutoFind.TabIndex = 7;
            btnAutoFind.Text = "自动查找";
            btnAutoFind.UseVisualStyleBackColor = true;
            btnAutoFind.Click += btnAutoFind_Click;
            // 
            // btnImportRead
            // 
            btnImportRead.Location = new System.Drawing.Point(166, 184);
            btnImportRead.Name = "btnImportRead";
            btnImportRead.Size = new System.Drawing.Size(140, 34);
            btnImportRead.TabIndex = 8;
            btnImportRead.Text = "读取并填入";
            btnImportRead.UseVisualStyleBackColor = true;
            btnImportRead.Click += btnImportRead_Click;
            // 
            // lblImportState
            // 
            lblImportState.AutoSize = true;
            lblImportState.Location = new System.Drawing.Point(322, 193);
            lblImportState.Name = "lblImportState";
            lblImportState.Size = new System.Drawing.Size(80, 17);
            lblImportState.TabIndex = 9;
            lblImportState.Text = "状态：未读取";
            // 
            // txtImportResult
            // 
            txtImportResult.BackColor = System.Drawing.Color.White;
            txtImportResult.Font = new System.Drawing.Font("Consolas", 9F);
            txtImportResult.Location = new System.Drawing.Point(16, 240);
            txtImportResult.Multiline = true;
            txtImportResult.Name = "txtImportResult";
            txtImportResult.ReadOnly = true;
            txtImportResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtImportResult.Size = new System.Drawing.Size(1020, 360);
            txtImportResult.TabIndex = 10;
            // 
            // tabLog
            // 
            tabLog.BackColor = System.Drawing.Color.White;
            tabLog.Controls.Add(gbLogFiles);
            tabLog.Controls.Add(gbLogView);
            tabLog.Location = new System.Drawing.Point(4, 26);
            tabLog.Name = "tabLog";
            tabLog.Padding = new System.Windows.Forms.Padding(3);
            tabLog.Size = new System.Drawing.Size(1080, 664);
            tabLog.TabIndex = 5;
            tabLog.Text = "日志";
            // 
            // gbLogFiles
            // 
            gbLogFiles.Controls.Add(lstLogFiles);
            gbLogFiles.Controls.Add(btnLogRefresh);
            gbLogFiles.Controls.Add(btnOpenLogFolder);
            gbLogFiles.Controls.Add(lblLogNote);
            gbLogFiles.Location = new System.Drawing.Point(12, 12);
            gbLogFiles.Name = "gbLogFiles";
            gbLogFiles.Size = new System.Drawing.Size(300, 640);
            gbLogFiles.TabIndex = 0;
            gbLogFiles.TabStop = false;
            gbLogFiles.Text = "日志文件（logs 目录）";
            // 
            // lstLogFiles
            // 
            lstLogFiles.Font = new System.Drawing.Font("Consolas", 9F);
            lstLogFiles.FormattingEnabled = true;
            lstLogFiles.ItemHeight = 14;
            lstLogFiles.Location = new System.Drawing.Point(12, 26);
            lstLogFiles.Name = "lstLogFiles";
            lstLogFiles.Size = new System.Drawing.Size(276, 500);
            lstLogFiles.TabIndex = 0;
            lstLogFiles.SelectedIndexChanged += lstLogFiles_SelectedIndexChanged;
            // 
            // btnLogRefresh
            // 
            btnLogRefresh.Location = new System.Drawing.Point(12, 536);
            btnLogRefresh.Name = "btnLogRefresh";
            btnLogRefresh.Size = new System.Drawing.Size(132, 34);
            btnLogRefresh.TabIndex = 1;
            btnLogRefresh.Text = "刷新";
            btnLogRefresh.UseVisualStyleBackColor = true;
            btnLogRefresh.Click += btnLogRefresh_Click;
            // 
            // btnOpenLogFolder
            // 
            btnOpenLogFolder.Location = new System.Drawing.Point(152, 536);
            btnOpenLogFolder.Name = "btnOpenLogFolder";
            btnOpenLogFolder.Size = new System.Drawing.Size(136, 34);
            btnOpenLogFolder.TabIndex = 2;
            btnOpenLogFolder.Text = "打开 logs 目录";
            btnOpenLogFolder.UseVisualStyleBackColor = true;
            btnOpenLogFolder.Click += btnOpenLogFolder_Click;
            // 
            // lblLogNote
            // 
            lblLogNote.Font = new System.Drawing.Font("微软雅黑", 8F);
            lblLogNote.ForeColor = System.Drawing.Color.DimGray;
            lblLogNote.Location = new System.Drawing.Point(12, 576);
            lblLogNote.Name = "lblLogNote";
            lblLogNote.Size = new System.Drawing.Size(276, 56);
            lblLogNote.TabIndex = 3;
            lblLogNote.Text = "按天记录（velmex_yyyyMMdd.log），保留 30 天；包含全部串口收发、调试操作、稳定性测试逐点数据、配置与报告记录。";
            // 
            // gbLogView
            // 
            gbLogView.Controls.Add(rtbLogView);
            gbLogView.Location = new System.Drawing.Point(324, 12);
            gbLogView.Name = "gbLogView";
            gbLogView.Size = new System.Drawing.Size(744, 640);
            gbLogView.TabIndex = 1;
            gbLogView.TabStop = false;
            gbLogView.Text = "日志内容（选中左侧文件查看；当前日志自动刷新）";
            // 
            // rtbLogView
            // 
            rtbLogView.BackColor = System.Drawing.Color.White;
            rtbLogView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtbLogView.Font = new System.Drawing.Font("Consolas", 9F);
            rtbLogView.Location = new System.Drawing.Point(12, 26);
            rtbLogView.Name = "rtbLogView";
            rtbLogView.ReadOnly = true;
            rtbLogView.Size = new System.Drawing.Size(720, 602);
            rtbLogView.TabIndex = 0;
            rtbLogView.Text = "";
            rtbLogView.WordWrap = false;
            // 
            // timerLog
            // 
            timerLog.Interval = 1000;
            timerLog.Tick += timerLog_Tick;
            // 
            // MainForm
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            ClientSize = new System.Drawing.Size(1104, 764);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("微软雅黑", 9F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Velmex 转台测试工具 v1.1.0";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabMain.ResumeLayout(false);
            tabConn.ResumeLayout(false);
            gbConn.ResumeLayout(false);
            gbConn.PerformLayout();
            gbParams.ResumeLayout(false);
            gbParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudStepsPerDeg).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMotorType).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAccel).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSpeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHomeSpeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHomeSteps).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudIncr).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMoveTimeout).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHomeTimeout).EndInit();
            gbState.ResumeLayout(false);
            gbLog.ResumeLayout(false);
            tabDebug.ResumeLayout(false);
            gbDbgPos.ResumeLayout(false);
            gbDbgPos.PerformLayout();
            gbMove.ResumeLayout(false);
            gbMove.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAbs).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRel).EndInit();
            gbDyn.ResumeLayout(false);
            gbDyn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDynSpeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDynAccel).EndInit();
            gbRaw.ResumeLayout(false);
            gbRaw.PerformLayout();
            tabStab.ResumeLayout(false);
            gbPlan.ResumeLayout(false);
            gbPlan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRounds).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDwell).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStabTimeout).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVroCpd).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVroTol).EndInit();
            gbProg.ResumeLayout(false);
            gbProg.PerformLayout();
            gbChart.ResumeLayout(false);
            tabReport.ResumeLayout(false);
            gbRuns.ResumeLayout(false);
            gbRuns.PerformLayout();
            tabImport.ResumeLayout(false);
            gbImport.ResumeLayout(false);
            gbImport.PerformLayout();
            tabLog.ResumeLayout(false);
            gbLogFiles.ResumeLayout(false);
            gbLogFiles.PerformLayout();
            gbLogView.ResumeLayout(false);
            gbLogView.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVer;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabConn;
        private System.Windows.Forms.TabPage tabDebug;
        private System.Windows.Forms.TabPage tabStab;
        private System.Windows.Forms.TabPage tabReport;
        private System.Windows.Forms.TabPage tabImport;
        private System.Windows.Forms.GroupBox gbImport;
        private System.Windows.Forms.Label lblImportIntro;
        private System.Windows.Forms.Label lblSgPath;
        private System.Windows.Forms.TextBox txtSgPath;
        private System.Windows.Forms.Button btnSgBrowse;
        private System.Windows.Forms.Label lblXmlPath;
        private System.Windows.Forms.TextBox txtXmlPath;
        private System.Windows.Forms.Button btnXmlBrowse;
        private System.Windows.Forms.Button btnAutoFind;
        private System.Windows.Forms.Button btnImportRead;
        private System.Windows.Forms.Label lblImportState;
        private System.Windows.Forms.TextBox txtImportResult;
        private System.Windows.Forms.GroupBox gbConn;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cmbPort;
        private System.Windows.Forms.Button btnRefreshPort;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.ComboBox cmbBaud;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Label lblConnState;
        private System.Windows.Forms.Label lblCtrlStatus;
        private System.Windows.Forms.Label lblRespTime;
        private System.Windows.Forms.Label lblConnNote;
        private System.Windows.Forms.GroupBox gbParams;
        private System.Windows.Forms.Label lblStepsPerDeg;
        private System.Windows.Forms.NumericUpDown nudStepsPerDeg;
        private System.Windows.Forms.Label lblStepsPerDegHint;
        private System.Windows.Forms.Label lblDir;
        private System.Windows.Forms.ComboBox cmbDir;
        private System.Windows.Forms.Label lblMotorType;
        private System.Windows.Forms.NumericUpDown nudMotorType;
        private System.Windows.Forms.Label lblMotorTypeHint;
        private System.Windows.Forms.Label lblAccel;
        private System.Windows.Forms.NumericUpDown nudAccel;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.NumericUpDown nudSpeed;
        private System.Windows.Forms.Label lblHomeSpeed;
        private System.Windows.Forms.NumericUpDown nudHomeSpeed;
        private System.Windows.Forms.Label lblHomeSteps;
        private System.Windows.Forms.NumericUpDown nudHomeSteps;
        private System.Windows.Forms.Label lblHomeHint;
        private System.Windows.Forms.Label lblIncr;
        private System.Windows.Forms.NumericUpDown nudIncr;
        private System.Windows.Forms.Label lblIncrHint;
        private System.Windows.Forms.Label lblMoveTO;
        private System.Windows.Forms.NumericUpDown nudMoveTimeout;
        private System.Windows.Forms.Label lblHomeTO;
        private System.Windows.Forms.NumericUpDown nudHomeTimeout;
        private System.Windows.Forms.Label lblLimit;
        private System.Windows.Forms.ComboBox cmbLimit;
        private System.Windows.Forms.Button btnSaveParams;
        private System.Windows.Forms.Button btnRestoreDefaults;
        private System.Windows.Forms.Button btnStation;
        private System.Windows.Forms.Label lblCfgNote;
        private System.Windows.Forms.GroupBox gbState;
        private System.Windows.Forms.Label lblAngleBig;
        private System.Windows.Forms.Label lblStepsBig;
        private System.Windows.Forms.Label lblStateInfo;
        private System.Windows.Forms.GroupBox gbLog;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.GroupBox gbDbgPos;
        private System.Windows.Forms.Label lblDbgAngle;
        private System.Windows.Forms.Label lblDbgSteps;
        private System.Windows.Forms.Button btnReadPos;
        private System.Windows.Forms.Label lblDbgHint;
        private System.Windows.Forms.GroupBox gbMove;
        private System.Windows.Forms.Label lblAbs;
        private System.Windows.Forms.NumericUpDown nudAbs;
        private System.Windows.Forms.Button btnMoveAbs;
        private System.Windows.Forms.Label lblRel;
        private System.Windows.Forms.NumericUpDown nudRel;
        private System.Windows.Forms.Button btnRelPlus;
        private System.Windows.Forms.Button btnRelMinus;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnDecel;
        private System.Windows.Forms.Label lblMoveNote;
        private System.Windows.Forms.GroupBox gbDyn;
        private System.Windows.Forms.Label lblDynSpeed;
        private System.Windows.Forms.NumericUpDown nudDynSpeed;
        private System.Windows.Forms.Button btnSetSpeed;
        private System.Windows.Forms.Label lblDynAccel;
        private System.Windows.Forms.NumericUpDown nudDynAccel;
        private System.Windows.Forms.Button btnSetAccel;
        private System.Windows.Forms.Label lblDynNote;
        private System.Windows.Forms.GroupBox gbRaw;
        private System.Windows.Forms.TextBox txtRaw;
        private System.Windows.Forms.Button btnSendRaw;
        private System.Windows.Forms.Label lblRawNote;
        private System.Windows.Forms.RichTextBox rtbResp;
        private System.Windows.Forms.GroupBox gbPlan;
        private System.Windows.Forms.Label lblAngles;
        private System.Windows.Forms.TextBox txtAngles;
        private System.Windows.Forms.Label lblRounds;
        private System.Windows.Forms.NumericUpDown nudRounds;
        private System.Windows.Forms.Label lblDwell;
        private System.Windows.Forms.NumericUpDown nudDwell;
        private System.Windows.Forms.Label lblStabTO;
        private System.Windows.Forms.NumericUpDown nudStabTimeout;
        private System.Windows.Forms.CheckBox chkVro;
        private System.Windows.Forms.CheckBox chkRestoreAfterHome;
        private System.Windows.Forms.Label lblVroPort;
        private System.Windows.Forms.ComboBox cmbVroPort;
        private System.Windows.Forms.Label lblVroBaud;
        private System.Windows.Forms.ComboBox cmbVroBaud;
        private System.Windows.Forms.Label lblVroCpd;
        private System.Windows.Forms.NumericUpDown nudVroCpd;
        private System.Windows.Forms.Label lblVroTol;
        private System.Windows.Forms.NumericUpDown nudVroTol;
        private System.Windows.Forms.Button btnVroZero;
        private System.Windows.Forms.Button btnStartTest;
        private System.Windows.Forms.Button btnStopTest;
        private System.Windows.Forms.Label lblStabNote;
        private System.Windows.Forms.GroupBox gbProg;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblVerdict;
        private System.Windows.Forms.GroupBox gbChart;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.GroupBox gbRuns;
        private System.Windows.Forms.ListBox lstRuns;
        private System.Windows.Forms.Button btnRefreshRuns;
        private System.Windows.Forms.Button btnOpenReport;
        private System.Windows.Forms.Button btnOpenCsv;
        private System.Windows.Forms.Button btnOpenRunsFolder;
        private System.Windows.Forms.TextBox txtRunInfo;
        private System.Windows.Forms.Label lblRunsNote;
        private System.Windows.Forms.TabPage tabLog;
        private System.Windows.Forms.GroupBox gbLogFiles;
        private System.Windows.Forms.ListBox lstLogFiles;
        private System.Windows.Forms.Button btnLogRefresh;
        private System.Windows.Forms.Button btnOpenLogFolder;
        private System.Windows.Forms.Label lblLogNote;
        private System.Windows.Forms.GroupBox gbLogView;
        private System.Windows.Forms.RichTextBox rtbLogView;
        private System.Windows.Forms.Timer timerLog;
    }
}
