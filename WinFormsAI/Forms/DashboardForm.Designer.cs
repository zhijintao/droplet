namespace WinFormsAI.Forms;

partial class DashboardForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
        LiveChartsCore.Drawing.Padding padding1 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding2 = new LiveChartsCore.Drawing.Padding();
        panelHeader = new Panel();
        lblHeader = new Label();
        lblClock = new Label();
        btnClose = new Button();
        panelLeds = new Panel();
        ledRun = new Panel();
        ledMotor = new Panel();
        ledEstop = new Panel();
        ledPlc = new Panel();
        lblLedRun = new Label();
        lblLedMotor = new Label();
        lblLedEstop = new Label();
        lblLedPlc = new Label();
        panelGauges = new Panel();
        grpLevel = new Panel();
        lblLevelTitle = new Label();
        lblLevel = new Label();
        lblLevelUnit = new Label();
        lblLevelRateTitle = new Label();
        lblLevelRate = new Label();
        progressLevel = new ProgressBar();
        lblLevelHighTitle = new Label();
        lblLevelHighVal = new Label();
        grpTemp = new Panel();
        lblTempTitle = new Label();
        lblTemp = new Label();
        grpPress = new Panel();
        lblPressTitle = new Label();
        lblPress = new Label();
        grpFlow = new Panel();
        lblFlowTitle = new Label();
        lblFlow = new Label();
        panelControl = new Panel();
        grpHeating = new Panel();
        lblHeatingTitle = new Label();
        btnHeating = new Button();
        lblHeatingStatus = new Label();
        lblPowerTitle = new Label();
        numPowerSet = new NumericUpDown();
        lblPowerUnit = new Label();
        btnPowerApply = new Button();
        lblPowerCurrent = new Label();
        lblPowerCurrentVal = new Label();
        grpSpray = new Panel();
        lblSprayTitle = new Label();
        btnSpray = new Button();
        lblSprayStatus = new Label();
        grpFlowControl = new Panel();
        lblFlowControlTitle = new Label();
        numFlowSet = new NumericUpDown();
        lblFlowSetUnit = new Label();
        btnFlowApply = new Button();
        lblFlowCurrent = new Label();
        lblFlowCurrentVal = new Label();
        grpSync = new Panel();
        lblSyncTitle = new Label();
        btnSync = new Button();
        lblSyncStatus = new Label();
        panelRight = new Panel();
        grpAlarm = new Panel();
        panel2 = new Panel();
        dgvAlarm = new DataGridView();
        colAlarmTime = new DataGridViewTextBoxColumn();
        colAlarmDesc = new DataGridViewTextBoxColumn();
        colAlarmLevel = new DataGridViewTextBoxColumn();
        colAlarmState = new DataGridViewTextBoxColumn();
        panel1 = new Panel();
        panelChart = new Panel();
        cartesianChart = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
        tmrRefresh = new System.Windows.Forms.Timer(components);
        tmrAlarm = new System.Windows.Forms.Timer(components);
        panelHeader.SuspendLayout();
        panelLeds.SuspendLayout();
        panelGauges.SuspendLayout();
        grpLevel.SuspendLayout();
        grpTemp.SuspendLayout();
        grpPress.SuspendLayout();
        grpFlow.SuspendLayout();
        grpHeating.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPowerSet).BeginInit();
        grpSpray.SuspendLayout();
        grpFlowControl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numFlowSet).BeginInit();
        grpSync.SuspendLayout();
        panelRight.SuspendLayout();
        grpAlarm.SuspendLayout();
        panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAlarm).BeginInit();
        panel1.SuspendLayout();
        panelChart.SuspendLayout();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.BackColor = Color.FromArgb(20, 35, 60);
        panelHeader.Controls.Add(lblHeader);
        panelHeader.Controls.Add(lblClock);
        panelHeader.Controls.Add(btnClose);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(0, 0);
        panelHeader.Margin = new Padding(6, 5, 6, 5);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(2448, 99);
        panelHeader.TabIndex = 4;
        // 
        // lblHeader
        // 
        lblHeader.AutoSize = true;
        lblHeader.Font = new Font("微软雅黑", 18F, FontStyle.Bold);
        lblHeader.ForeColor = Color.White;
        lblHeader.Location = new Point(37, 25);
        lblHeader.Margin = new Padding(6, 0, 6, 0);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(528, 56);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "激光加热液滴撞击实验系统";
        // 
        // lblClock
        // 
        lblClock.AutoSize = true;
        lblClock.Font = new Font("微软雅黑", 14F);
        lblClock.ForeColor = Color.DodgerBlue;
        lblClock.Location = new Point(1671, 30);
        lblClock.Margin = new Padding(6, 0, 6, 0);
        lblClock.Name = "lblClock";
        lblClock.Size = new Size(339, 43);
        lblClock.TabIndex = 1;
        lblClock.Text = "2026-07-16 14:47:00";
        // 
        // btnClose
        // 
        btnClose.BackColor = Color.FromArgb(200, 150, 50);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("微软雅黑", 9F);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(2117, 25);
        btnClose.Margin = new Padding(6, 5, 6, 5);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(111, 49);
        btnClose.TabIndex = 2;
        btnClose.Text = "暂停";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // panelLeds
        // 
        panelLeds.BackColor = Color.FromArgb(15, 28, 48);
        panelLeds.Controls.Add(ledRun);
        panelLeds.Controls.Add(ledMotor);
        panelLeds.Controls.Add(ledEstop);
        panelLeds.Controls.Add(ledPlc);
        panelLeds.Controls.Add(lblLedRun);
        panelLeds.Controls.Add(lblLedMotor);
        panelLeds.Controls.Add(lblLedEstop);
        panelLeds.Controls.Add(lblLedPlc);
        panelLeds.Dock = DockStyle.Top;
        panelLeds.Location = new Point(0, 99);
        panelLeds.Margin = new Padding(6, 5, 6, 5);
        panelLeds.Name = "panelLeds";
        panelLeds.Size = new Size(2448, 82);
        panelLeds.TabIndex = 3;
        // 
        // ledRun
        // 
        ledRun.BackColor = Color.LimeGreen;
        ledRun.Location = new Point(37, 25);
        ledRun.Margin = new Padding(6, 5, 6, 5);
        ledRun.Name = "ledRun";
        ledRun.Size = new Size(37, 33);
        ledRun.TabIndex = 0;
        // 
        // ledMotor
        // 
        ledMotor.BackColor = Color.LimeGreen;
        ledMotor.Location = new Point(297, 25);
        ledMotor.Margin = new Padding(6, 5, 6, 5);
        ledMotor.Name = "ledMotor";
        ledMotor.Size = new Size(37, 33);
        ledMotor.TabIndex = 2;
        // 
        // ledEstop
        // 
        ledEstop.BackColor = Color.LimeGreen;
        ledEstop.Location = new Point(520, 25);
        ledEstop.Margin = new Padding(6, 5, 6, 5);
        ledEstop.Name = "ledEstop";
        ledEstop.Size = new Size(37, 33);
        ledEstop.TabIndex = 4;
        // 
        // ledPlc
        // 
        ledPlc.BackColor = Color.Red;
        ledPlc.Location = new Point(743, 25);
        ledPlc.Margin = new Padding(6, 5, 6, 5);
        ledPlc.Name = "ledPlc";
        ledPlc.Size = new Size(37, 33);
        ledPlc.TabIndex = 6;
        // 
        // lblLedRun
        // 
        lblLedRun.AutoSize = true;
        lblLedRun.Font = new Font("微软雅黑", 11F);
        lblLedRun.ForeColor = Color.White;
        lblLedRun.Location = new Point(86, 25);
        lblLedRun.Margin = new Padding(6, 0, 6, 0);
        lblLedRun.Name = "lblLedRun";
        lblLedRun.Size = new Size(119, 35);
        lblLedRun.TabIndex = 1;
        lblLedRun.Text = "运行状态";
        // 
        // lblLedMotor
        // 
        lblLedMotor.AutoSize = true;
        lblLedMotor.Font = new Font("微软雅黑", 11F);
        lblLedMotor.ForeColor = Color.White;
        lblLedMotor.Location = new Point(346, 25);
        lblLedMotor.Margin = new Padding(6, 0, 6, 0);
        lblLedMotor.Name = "lblLedMotor";
        lblLedMotor.Size = new Size(119, 35);
        lblLedMotor.TabIndex = 3;
        lblLedMotor.Text = "电机状态";
        // 
        // lblLedEstop
        // 
        lblLedEstop.AutoSize = true;
        lblLedEstop.Font = new Font("微软雅黑", 11F);
        lblLedEstop.ForeColor = Color.White;
        lblLedEstop.Location = new Point(569, 25);
        lblLedEstop.Margin = new Padding(6, 0, 6, 0);
        lblLedEstop.Name = "lblLedEstop";
        lblLedEstop.Size = new Size(119, 35);
        lblLedEstop.TabIndex = 5;
        lblLedEstop.Text = "急停状态";
        // 
        // lblLedPlc
        // 
        lblLedPlc.AutoSize = true;
        lblLedPlc.Font = new Font("微软雅黑", 11F);
        lblLedPlc.ForeColor = Color.White;
        lblLedPlc.Location = new Point(792, 25);
        lblLedPlc.Margin = new Padding(6, 0, 6, 0);
        lblLedPlc.Name = "lblLedPlc";
        lblLedPlc.Size = new Size(113, 35);
        lblLedPlc.TabIndex = 7;
        lblLedPlc.Text = "PLC连接";
        // 
        // panelGauges
        // 
        panelGauges.BackColor = Color.FromArgb(12, 22, 40);
        panelGauges.Controls.Add(grpLevel);
        panelGauges.Controls.Add(grpTemp);
        panelGauges.Controls.Add(grpPress);
        panelGauges.Controls.Add(grpFlow);
        panelGauges.Dock = DockStyle.Top;
        panelGauges.Location = new Point(0, 181);
        panelGauges.Margin = new Padding(6, 5, 6, 5);
        panelGauges.Name = "panelGauges";
        panelGauges.Size = new Size(2448, 329);
        panelGauges.TabIndex = 2;
        // 
        // grpLevel
        // 
        grpLevel.BackColor = Color.FromArgb(25, 40, 65);
        grpLevel.Controls.Add(lblLevelTitle);
        grpLevel.Controls.Add(lblLevel);
        grpLevel.Controls.Add(lblLevelUnit);
        grpLevel.Controls.Add(lblLevelRateTitle);
        grpLevel.Controls.Add(lblLevelRate);
        grpLevel.Controls.Add(progressLevel);
        grpLevel.Controls.Add(lblLevelHighTitle);
        grpLevel.Controls.Add(lblLevelHighVal);
        grpLevel.Location = new Point(1486, 25);
        grpLevel.Margin = new Padding(6, 5, 6, 5);
        grpLevel.Name = "grpLevel";
        grpLevel.Size = new Size(706, 280);
        grpLevel.TabIndex = 3;
        // 
        // lblLevelTitle
        // 
        lblLevelTitle.AutoSize = true;
        lblLevelTitle.Font = new Font("微软雅黑", 11F);
        lblLevelTitle.ForeColor = Color.White;
        lblLevelTitle.Location = new Point(28, 20);
        lblLevelTitle.Margin = new Padding(6, 0, 6, 0);
        lblLevelTitle.Name = "lblLevelTitle";
        lblLevelTitle.Size = new Size(119, 35);
        lblLevelTitle.TabIndex = 0;
        lblLevelTitle.Text = "废液液位";
        // 
        // lblLevel
        // 
        lblLevel.Font = new Font("Consolas", 48F, FontStyle.Bold);
        lblLevel.ForeColor = Color.Cyan;
        lblLevel.Location = new Point(28, 60);
        lblLevel.Margin = new Padding(6, 0, 6, 0);
        lblLevel.Name = "lblLevel";
        lblLevel.Size = new Size(400, 120);
        lblLevel.TabIndex = 1;
        lblLevel.Text = "0.0";
        // 
        // lblLevelUnit
        // 
        lblLevelUnit.AutoSize = true;
        lblLevelUnit.Font = new Font("微软雅黑", 14F);
        lblLevelUnit.ForeColor = Color.WhiteSmoke;
        lblLevelUnit.Location = new Point(274, 96);
        lblLevelUnit.Margin = new Padding(6, 0, 6, 0);
        lblLevelUnit.Name = "lblLevelUnit";
        lblLevelUnit.Size = new Size(81, 43);
        lblLevelUnit.TabIndex = 2;
        lblLevelUnit.Text = "mm";
        // 
        // lblLevelRateTitle
        // 
        lblLevelRateTitle.AutoSize = true;
        lblLevelRateTitle.Font = new Font("微软雅黑", 10F);
        lblLevelRateTitle.ForeColor = Color.WhiteSmoke;
        lblLevelRateTitle.Location = new Point(275, 170);
        lblLevelRateTitle.Margin = new Padding(6, 0, 6, 0);
        lblLevelRateTitle.Name = "lblLevelRateTitle";
        lblLevelRateTitle.Size = new Size(110, 31);
        lblLevelRateTitle.TabIndex = 3;
        lblLevelRateTitle.Text = "液位占比";
        // 
        // lblLevelRate
        // 
        lblLevelRate.AutoSize = true;
        lblLevelRate.Font = new Font("微软雅黑", 14F, FontStyle.Bold);
        lblLevelRate.ForeColor = Color.Yellow;
        lblLevelRate.Location = new Point(408, 160);
        lblLevelRate.Margin = new Padding(6, 0, 6, 0);
        lblLevelRate.Name = "lblLevelRate";
        lblLevelRate.Size = new Size(99, 44);
        lblLevelRate.TabIndex = 4;
        lblLevelRate.Text = "0.0%";
        // 
        // progressLevel
        // 
        progressLevel.Location = new Point(26, 215);
        progressLevel.Margin = new Padding(6, 5, 6, 5);
        progressLevel.Name = "progressLevel";
        progressLevel.Size = new Size(500, 41);
        progressLevel.TabIndex = 5;
        // 
        // lblLevelHighTitle
        // 
        lblLevelHighTitle.AutoSize = true;
        lblLevelHighTitle.Font = new Font("微软雅黑", 10F);
        lblLevelHighTitle.ForeColor = Color.Red;
        lblLevelHighTitle.Location = new Point(538, 170);
        lblLevelHighTitle.Margin = new Padding(6, 0, 6, 0);
        lblLevelHighTitle.Name = "lblLevelHighTitle";
        lblLevelHighTitle.Size = new Size(110, 31);
        lblLevelHighTitle.TabIndex = 6;
        lblLevelHighTitle.Text = "高位报警";
        // 
        // lblLevelHighVal
        // 
        lblLevelHighVal.AutoSize = true;
        lblLevelHighVal.Font = new Font("微软雅黑", 14F, FontStyle.Bold);
        lblLevelHighVal.ForeColor = Color.Red;
        lblLevelHighVal.Location = new Point(538, 215);
        lblLevelHighVal.Margin = new Padding(6, 0, 6, 0);
        lblLevelHighVal.Name = "lblLevelHighVal";
        lblLevelHighVal.Size = new Size(143, 44);
        lblLevelHighVal.TabIndex = 7;
        lblLevelHighVal.Text = "450mm";
        // 
        // grpTemp
        // 
        grpTemp.BackColor = Color.FromArgb(25, 40, 65);
        grpTemp.Controls.Add(lblTempTitle);
        grpTemp.Controls.Add(lblTemp);
        grpTemp.Location = new Point(37, 25);
        grpTemp.Margin = new Padding(6, 5, 6, 5);
        grpTemp.Name = "grpTemp";
        grpTemp.Size = new Size(464, 280);
        grpTemp.TabIndex = 0;
        // 
        // lblTempTitle
        // 
        lblTempTitle.AutoSize = true;
        lblTempTitle.Font = new Font("微软雅黑", 11F);
        lblTempTitle.ForeColor = Color.White;
        lblTempTitle.Location = new Point(28, 20);
        lblTempTitle.Margin = new Padding(6, 0, 6, 0);
        lblTempTitle.Name = "lblTempTitle";
        lblTempTitle.Size = new Size(111, 35);
        lblTempTitle.TabIndex = 0;
        lblTempTitle.Text = "温度(℃)";
        // 
        // lblTemp
        // 
        lblTemp.Font = new Font("Consolas", 36F, FontStyle.Bold);
        lblTemp.ForeColor = Color.Red;
        lblTemp.Location = new Point(0, 134);
        lblTemp.Margin = new Padding(6, 0, 6, 0);
        lblTemp.Name = "lblTemp";
        lblTemp.Size = new Size(400, 80);
        lblTemp.TabIndex = 1;
        lblTemp.Text = "0.0";
        // 
        // grpPress
        // 
        grpPress.BackColor = Color.FromArgb(25, 40, 65);
        grpPress.Controls.Add(lblPressTitle);
        grpPress.Controls.Add(lblPress);
        grpPress.Location = new Point(520, 25);
        grpPress.Margin = new Padding(6, 5, 6, 5);
        grpPress.Name = "grpPress";
        grpPress.Size = new Size(464, 280);
        grpPress.TabIndex = 1;
        // 
        // lblPressTitle
        // 
        lblPressTitle.AutoSize = true;
        lblPressTitle.Font = new Font("微软雅黑", 11F);
        lblPressTitle.ForeColor = Color.White;
        lblPressTitle.Location = new Point(28, 20);
        lblPressTitle.Margin = new Padding(6, 0, 6, 0);
        lblPressTitle.Name = "lblPressTitle";
        lblPressTitle.Size = new Size(140, 35);
        lblPressTitle.TabIndex = 0;
        lblPressTitle.Text = "压力(MPa)";
        // 
        // lblPress
        // 
        lblPress.Font = new Font("Consolas", 36F, FontStyle.Bold);
        lblPress.ForeColor = Color.DodgerBlue;
        lblPress.Location = new Point(19, 128);
        lblPress.Margin = new Padding(6, 0, 6, 0);
        lblPress.Name = "lblPress";
        lblPress.Size = new Size(400, 80);
        lblPress.TabIndex = 1;
        lblPress.Text = "0.00";
        // 
        // grpFlow
        // 
        grpFlow.BackColor = Color.FromArgb(25, 40, 65);
        grpFlow.Controls.Add(lblFlowTitle);
        grpFlow.Controls.Add(lblFlow);
        grpFlow.Location = new Point(1003, 25);
        grpFlow.Margin = new Padding(6, 5, 6, 5);
        grpFlow.Name = "grpFlow";
        grpFlow.Size = new Size(464, 280);
        grpFlow.TabIndex = 2;
        // 
        // lblFlowTitle
        // 
        lblFlowTitle.AutoSize = true;
        lblFlowTitle.Font = new Font("微软雅黑", 11F);
        lblFlowTitle.ForeColor = Color.White;
        lblFlowTitle.Location = new Point(28, 20);
        lblFlowTitle.Margin = new Padding(6, 0, 6, 0);
        lblFlowTitle.Name = "lblFlowTitle";
        lblFlowTitle.Size = new Size(156, 35);
        lblFlowTitle.TabIndex = 0;
        lblFlowTitle.Text = "流量(L/min)";
        // 
        // lblFlow
        // 
        lblFlow.Font = new Font("Consolas", 36F, FontStyle.Bold);
        lblFlow.ForeColor = Color.LimeGreen;
        lblFlow.Location = new Point(28, 134);
        lblFlow.Margin = new Padding(6, 0, 6, 0);
        lblFlow.Name = "lblFlow";
        lblFlow.Size = new Size(400, 80);
        lblFlow.TabIndex = 1;
        lblFlow.Text = "0.00";
        // 
        // panelControl
        // 
        panelControl.BackColor = Color.FromArgb(12, 22, 40);
        panelControl.Dock = DockStyle.Top;
        panelControl.Location = new Point(0, 510);
        panelControl.Margin = new Padding(6, 5, 6, 5);
        panelControl.Name = "panelControl";
        panelControl.Size = new Size(2448, 66);
        panelControl.TabIndex = 1;
        // 
        // grpHeating
        // 
        grpHeating.BackColor = Color.FromArgb(25, 40, 65);
        grpHeating.Controls.Add(lblHeatingTitle);
        grpHeating.Controls.Add(btnHeating);
        grpHeating.Controls.Add(lblHeatingStatus);
        grpHeating.Controls.Add(lblPowerTitle);
        grpHeating.Controls.Add(numPowerSet);
        grpHeating.Controls.Add(lblPowerUnit);
        grpHeating.Controls.Add(btnPowerApply);
        grpHeating.Controls.Add(lblPowerCurrent);
        grpHeating.Controls.Add(lblPowerCurrentVal);
        grpHeating.Location = new Point(34, 25);
        grpHeating.Margin = new Padding(6, 5, 6, 5);
        grpHeating.Name = "grpHeating";
        grpHeating.Size = new Size(670, 185);
        grpHeating.TabIndex = 0;
        // 
        // lblHeatingTitle
        // 
        lblHeatingTitle.AutoSize = true;
        lblHeatingTitle.Font = new Font("微软雅黑", 11F);
        lblHeatingTitle.ForeColor = Color.Yellow;
        lblHeatingTitle.Location = new Point(15, 10);
        lblHeatingTitle.Margin = new Padding(6, 0, 6, 0);
        lblHeatingTitle.Name = "lblHeatingTitle";
        lblHeatingTitle.Size = new Size(119, 35);
        lblHeatingTitle.TabIndex = 0;
        lblHeatingTitle.Text = "加热控制";
        // 
        // btnHeating
        // 
        btnHeating.BackColor = Color.FromArgb(200, 80, 80);
        btnHeating.FlatStyle = FlatStyle.Flat;
        btnHeating.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
        btnHeating.ForeColor = Color.White;
        btnHeating.Location = new Point(15, 117);
        btnHeating.Margin = new Padding(6, 5, 6, 5);
        btnHeating.Name = "btnHeating";
        btnHeating.Size = new Size(160, 45);
        btnHeating.TabIndex = 1;
        btnHeating.Text = "开启加热";
        btnHeating.UseVisualStyleBackColor = false;
        btnHeating.Click += btnHeating_Click;
        // 
        // lblHeatingStatus
        // 
        lblHeatingStatus.AutoSize = true;
        lblHeatingStatus.Font = new Font("微软雅黑", 11F);
        lblHeatingStatus.ForeColor = Color.Red;
        lblHeatingStatus.Location = new Point(41, 77);
        lblHeatingStatus.Margin = new Padding(6, 0, 6, 0);
        lblHeatingStatus.Name = "lblHeatingStatus";
        lblHeatingStatus.Size = new Size(93, 35);
        lblHeatingStatus.TabIndex = 2;
        lblHeatingStatus.Text = "已关闭";
        // 
        // lblPowerTitle
        // 
        lblPowerTitle.AutoSize = true;
        lblPowerTitle.Font = new Font("微软雅黑", 10F);
        lblPowerTitle.ForeColor = Color.Yellow;
        lblPowerTitle.Location = new Point(260, 10);
        lblPowerTitle.Margin = new Padding(6, 0, 6, 0);
        lblPowerTitle.Name = "lblPowerTitle";
        lblPowerTitle.Size = new Size(110, 31);
        lblPowerTitle.TabIndex = 3;
        lblPowerTitle.Text = "激光功率";
        // 
        // numPowerSet
        // 
        numPowerSet.BackColor = Color.FromArgb(45, 50, 70);
        numPowerSet.Font = new Font("Consolas", 12F);
        numPowerSet.ForeColor = Color.White;
        numPowerSet.Increment = new decimal(new int[] { 50, 0, 0, 0 });
        numPowerSet.Location = new Point(260, 122);
        numPowerSet.Margin = new Padding(6, 5, 6, 5);
        numPowerSet.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        numPowerSet.Name = "numPowerSet";
        numPowerSet.Size = new Size(120, 40);
        numPowerSet.TabIndex = 4;
        // 
        // lblPowerUnit
        // 
        lblPowerUnit.AutoSize = true;
        lblPowerUnit.Font = new Font("微软雅黑", 11F);
        lblPowerUnit.ForeColor = Color.White;
        lblPowerUnit.Location = new Point(392, 127);
        lblPowerUnit.Margin = new Padding(6, 0, 6, 0);
        lblPowerUnit.Name = "lblPowerUnit";
        lblPowerUnit.Size = new Size(41, 35);
        lblPowerUnit.TabIndex = 5;
        lblPowerUnit.Text = "W";
        // 
        // btnPowerApply
        // 
        btnPowerApply.BackColor = Color.FromArgb(60, 100, 180);
        btnPowerApply.FlatStyle = FlatStyle.Flat;
        btnPowerApply.Font = new Font("微软雅黑", 10F);
        btnPowerApply.ForeColor = Color.White;
        btnPowerApply.Location = new Point(500, 120);
        btnPowerApply.Margin = new Padding(6, 5, 6, 5);
        btnPowerApply.Name = "btnPowerApply";
        btnPowerApply.Size = new Size(80, 40);
        btnPowerApply.TabIndex = 6;
        btnPowerApply.Text = "应用";
        btnPowerApply.UseVisualStyleBackColor = false;
        btnPowerApply.Click += btnPowerApply_Click;
        // 
        // lblPowerCurrent
        // 
        lblPowerCurrent.AutoSize = true;
        lblPowerCurrent.Font = new Font("微软雅黑", 10F);
        lblPowerCurrent.ForeColor = Color.WhiteSmoke;
        lblPowerCurrent.Location = new Point(471, 34);
        lblPowerCurrent.Margin = new Padding(6, 0, 6, 0);
        lblPowerCurrent.Name = "lblPowerCurrent";
        lblPowerCurrent.Size = new Size(68, 31);
        lblPowerCurrent.TabIndex = 7;
        lblPowerCurrent.Text = "当前:";
        // 
        // lblPowerCurrentVal
        // 
        lblPowerCurrentVal.AutoSize = true;
        lblPowerCurrentVal.Font = new Font("Consolas", 12F, FontStyle.Bold);
        lblPowerCurrentVal.ForeColor = Color.LimeGreen;
        lblPowerCurrentVal.Location = new Point(589, 32);
        lblPowerCurrentVal.Margin = new Padding(6, 0, 6, 0);
        lblPowerCurrentVal.Name = "lblPowerCurrentVal";
        lblPowerCurrentVal.Size = new Size(30, 33);
        lblPowerCurrentVal.TabIndex = 8;
        lblPowerCurrentVal.Text = "0";
        // 
        // grpSpray
        // 
        grpSpray.BackColor = Color.FromArgb(25, 40, 65);
        grpSpray.Controls.Add(lblSprayTitle);
        grpSpray.Controls.Add(btnSpray);
        grpSpray.Controls.Add(lblSprayStatus);
        grpSpray.Location = new Point(807, 25);
        grpSpray.Margin = new Padding(6, 5, 6, 5);
        grpSpray.Name = "grpSpray";
        grpSpray.Size = new Size(433, 185);
        grpSpray.TabIndex = 1;
        // 
        // lblSprayTitle
        // 
        lblSprayTitle.AutoSize = true;
        lblSprayTitle.Font = new Font("微软雅黑", 11F);
        lblSprayTitle.ForeColor = Color.Cyan;
        lblSprayTitle.Location = new Point(95, 46);
        lblSprayTitle.Margin = new Padding(6, 0, 6, 0);
        lblSprayTitle.Name = "lblSprayTitle";
        lblSprayTitle.Size = new Size(119, 35);
        lblSprayTitle.TabIndex = 0;
        lblSprayTitle.Text = "喷射控制";
        // 
        // btnSpray
        // 
        btnSpray.BackColor = Color.FromArgb(200, 80, 80);
        btnSpray.FlatStyle = FlatStyle.Flat;
        btnSpray.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
        btnSpray.ForeColor = Color.White;
        btnSpray.Location = new Point(90, 118);
        btnSpray.Margin = new Padding(6, 5, 6, 5);
        btnSpray.Name = "btnSpray";
        btnSpray.Size = new Size(160, 45);
        btnSpray.TabIndex = 1;
        btnSpray.Text = "开启喷射";
        btnSpray.UseVisualStyleBackColor = false;
        btnSpray.Click += btnSpray_Click;
        // 
        // lblSprayStatus
        // 
        lblSprayStatus.AutoSize = true;
        lblSprayStatus.Font = new Font("微软雅黑", 11F);
        lblSprayStatus.ForeColor = Color.Red;
        lblSprayStatus.Location = new Point(295, 118);
        lblSprayStatus.Margin = new Padding(6, 0, 6, 0);
        lblSprayStatus.Name = "lblSprayStatus";
        lblSprayStatus.Size = new Size(93, 35);
        lblSprayStatus.TabIndex = 2;
        lblSprayStatus.Text = "已关闭";
        // 
        // grpFlowControl
        // 
        grpFlowControl.BackColor = Color.FromArgb(25, 40, 65);
        grpFlowControl.Controls.Add(lblFlowControlTitle);
        grpFlowControl.Controls.Add(numFlowSet);
        grpFlowControl.Controls.Add(lblFlowSetUnit);
        grpFlowControl.Controls.Add(btnFlowApply);
        grpFlowControl.Controls.Add(lblFlowCurrent);
        grpFlowControl.Controls.Add(lblFlowCurrentVal);
        grpFlowControl.Location = new Point(34, 272);
        grpFlowControl.Margin = new Padding(6, 5, 6, 5);
        grpFlowControl.Name = "grpFlowControl";
        grpFlowControl.Size = new Size(669, 185);
        grpFlowControl.TabIndex = 2;
        // 
        // lblFlowControlTitle
        // 
        lblFlowControlTitle.AutoSize = true;
        lblFlowControlTitle.Font = new Font("微软雅黑", 11F);
        lblFlowControlTitle.ForeColor = Color.LimeGreen;
        lblFlowControlTitle.Location = new Point(14, 31);
        lblFlowControlTitle.Margin = new Padding(6, 0, 6, 0);
        lblFlowControlTitle.Name = "lblFlowControlTitle";
        lblFlowControlTitle.Size = new Size(119, 35);
        lblFlowControlTitle.TabIndex = 0;
        lblFlowControlTitle.Text = "流量控制";
        // 
        // numFlowSet
        // 
        numFlowSet.BackColor = Color.FromArgb(45, 50, 70);
        numFlowSet.DecimalPlaces = 1;
        numFlowSet.Font = new Font("Consolas", 12F);
        numFlowSet.ForeColor = Color.White;
        numFlowSet.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numFlowSet.Location = new Point(25, 123);
        numFlowSet.Margin = new Padding(6, 5, 6, 5);
        numFlowSet.Name = "numFlowSet";
        numFlowSet.Size = new Size(120, 40);
        numFlowSet.TabIndex = 1;
        // 
        // lblFlowSetUnit
        // 
        lblFlowSetUnit.AutoSize = true;
        lblFlowSetUnit.Font = new Font("微软雅黑", 11F);
        lblFlowSetUnit.ForeColor = Color.White;
        lblFlowSetUnit.Location = new Point(178, 128);
        lblFlowSetUnit.Margin = new Padding(6, 0, 6, 0);
        lblFlowSetUnit.Name = "lblFlowSetUnit";
        lblFlowSetUnit.Size = new Size(86, 35);
        lblFlowSetUnit.TabIndex = 2;
        lblFlowSetUnit.Text = "L/min";
        // 
        // btnFlowApply
        // 
        btnFlowApply.BackColor = Color.FromArgb(60, 100, 180);
        btnFlowApply.FlatStyle = FlatStyle.Flat;
        btnFlowApply.Font = new Font("微软雅黑", 10F);
        btnFlowApply.ForeColor = Color.White;
        btnFlowApply.Location = new Point(391, 123);
        btnFlowApply.Margin = new Padding(6, 5, 6, 5);
        btnFlowApply.Name = "btnFlowApply";
        btnFlowApply.Size = new Size(80, 40);
        btnFlowApply.TabIndex = 3;
        btnFlowApply.Text = "应用";
        btnFlowApply.UseVisualStyleBackColor = false;
        btnFlowApply.Click += btnFlowApply_Click;
        // 
        // lblFlowCurrent
        // 
        lblFlowCurrent.AutoSize = true;
        lblFlowCurrent.Font = new Font("微软雅黑", 10F);
        lblFlowCurrent.ForeColor = Color.WhiteSmoke;
        lblFlowCurrent.Location = new Point(389, 35);
        lblFlowCurrent.Margin = new Padding(6, 0, 6, 0);
        lblFlowCurrent.Name = "lblFlowCurrent";
        lblFlowCurrent.Size = new Size(68, 31);
        lblFlowCurrent.TabIndex = 4;
        lblFlowCurrent.Text = "当前:";
        // 
        // lblFlowCurrentVal
        // 
        lblFlowCurrentVal.AutoSize = true;
        lblFlowCurrentVal.Font = new Font("Consolas", 12F, FontStyle.Bold);
        lblFlowCurrentVal.ForeColor = Color.LimeGreen;
        lblFlowCurrentVal.Location = new Point(523, 35);
        lblFlowCurrentVal.Margin = new Padding(6, 0, 6, 0);
        lblFlowCurrentVal.Name = "lblFlowCurrentVal";
        lblFlowCurrentVal.Size = new Size(75, 33);
        lblFlowCurrentVal.TabIndex = 5;
        lblFlowCurrentVal.Text = "0.00";
        // 
        // grpSync
        // 
        grpSync.BackColor = Color.FromArgb(25, 40, 65);
        grpSync.Controls.Add(lblSyncTitle);
        grpSync.Controls.Add(btnSync);
        grpSync.Controls.Add(lblSyncStatus);
        grpSync.Location = new Point(808, 272);
        grpSync.Margin = new Padding(6, 5, 6, 5);
        grpSync.Name = "grpSync";
        grpSync.Size = new Size(432, 185);
        grpSync.TabIndex = 3;
        // 
        // lblSyncTitle
        // 
        lblSyncTitle.AutoSize = true;
        lblSyncTitle.Font = new Font("微软雅黑", 11F);
        lblSyncTitle.ForeColor = Color.Magenta;
        lblSyncTitle.Location = new Point(26, 46);
        lblSyncTitle.Margin = new Padding(6, 0, 6, 0);
        lblSyncTitle.Name = "lblSyncTitle";
        lblSyncTitle.Size = new Size(171, 35);
        lblSyncTitle.TabIndex = 0;
        lblSyncTitle.Text = "同步触发控制";
        // 
        // btnSync
        // 
        btnSync.BackColor = Color.FromArgb(60, 100, 180);
        btnSync.FlatStyle = FlatStyle.Flat;
        btnSync.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
        btnSync.ForeColor = Color.White;
        btnSync.Location = new Point(26, 114);
        btnSync.Margin = new Padding(6, 5, 6, 5);
        btnSync.Name = "btnSync";
        btnSync.Size = new Size(160, 45);
        btnSync.TabIndex = 1;
        btnSync.Text = "触发同步";
        btnSync.UseVisualStyleBackColor = false;
        btnSync.Click += btnSync_Click;
        // 
        // lblSyncStatus
        // 
        lblSyncStatus.AutoSize = true;
        lblSyncStatus.Font = new Font("微软雅黑", 11F);
        lblSyncStatus.ForeColor = Color.WhiteSmoke;
        lblSyncStatus.Location = new Point(248, 124);
        lblSyncStatus.Margin = new Padding(6, 0, 6, 0);
        lblSyncStatus.Name = "lblSyncStatus";
        lblSyncStatus.Size = new Size(119, 35);
        lblSyncStatus.TabIndex = 2;
        lblSyncStatus.Text = "等待触发";
        // 
        // panelRight
        // 
        panelRight.BackColor = Color.FromArgb(12, 22, 40);
        panelRight.Controls.Add(grpAlarm);
        panelRight.Dock = DockStyle.Right;
        panelRight.Location = new Point(1138, 576);
        panelRight.Margin = new Padding(6, 5, 6, 5);
        panelRight.Name = "panelRight";
        panelRight.Size = new Size(1310, 892);
        panelRight.TabIndex = 1;
        // 
        // grpAlarm
        // 
        grpAlarm.BackColor = Color.FromArgb(20, 35, 60);
        grpAlarm.Controls.Add(panel2);
        grpAlarm.Controls.Add(panel1);
        grpAlarm.Dock = DockStyle.Fill;
        grpAlarm.Location = new Point(0, 0);
        grpAlarm.Margin = new Padding(6, 5, 6, 5);
        grpAlarm.Name = "grpAlarm";
        grpAlarm.Size = new Size(1310, 892);
        grpAlarm.TabIndex = 0;
        // 
        // panel2
        // 
        panel2.Controls.Add(dgvAlarm);
        panel2.Dock = DockStyle.Fill;
        panel2.Location = new Point(0, 487);
        panel2.Name = "panel2";
        panel2.Size = new Size(1310, 405);
        panel2.TabIndex = 3;
        // 
        // dgvAlarm
        // 
        dgvAlarm.AllowUserToAddRows = false;
        dgvAlarm.BackgroundColor = Color.FromArgb(20, 35, 60);
        dgvAlarm.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 50, 80);
        dataGridViewCellStyle1.Font = new Font("微软雅黑", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = Color.White;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        dgvAlarm.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvAlarm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvAlarm.Columns.AddRange(new DataGridViewColumn[] { colAlarmTime, colAlarmDesc, colAlarmLevel, colAlarmState });
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(20, 35, 60);
        dataGridViewCellStyle2.Font = new Font("Microsoft YaHei UI", 9F);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(80, 160, 255);
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        dgvAlarm.DefaultCellStyle = dataGridViewCellStyle2;
        dgvAlarm.Dock = DockStyle.Fill;
        dgvAlarm.EnableHeadersVisualStyles = false;
        dgvAlarm.GridColor = Color.FromArgb(50, 70, 100);
        dgvAlarm.Location = new Point(0, 0);
        dgvAlarm.Margin = new Padding(6, 5, 6, 5);
        dgvAlarm.Name = "dgvAlarm";
        dgvAlarm.ReadOnly = true;
        dgvAlarm.RowHeadersVisible = false;
        dgvAlarm.RowHeadersWidth = 72;
        dgvAlarm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAlarm.Size = new Size(1310, 405);
        dgvAlarm.TabIndex = 1;
        // 
        // colAlarmTime
        // 
        colAlarmTime.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAlarmTime.DataPropertyName = "TriggerTime";
        colAlarmTime.HeaderText = "时间";
        colAlarmTime.MinimumWidth = 9;
        colAlarmTime.Name = "colAlarmTime";
        colAlarmTime.ReadOnly = true;
        colAlarmTime.Width = 101;
        // 
        // colAlarmDesc
        // 
        colAlarmDesc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAlarmDesc.DataPropertyName = "AlarmDesc";
        colAlarmDesc.HeaderText = "报警描述";
        colAlarmDesc.MinimumWidth = 9;
        colAlarmDesc.Name = "colAlarmDesc";
        colAlarmDesc.ReadOnly = true;
        // 
        // colAlarmLevel
        // 
        colAlarmLevel.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAlarmLevel.DataPropertyName = "Level";
        colAlarmLevel.HeaderText = "等级";
        colAlarmLevel.MinimumWidth = 9;
        colAlarmLevel.Name = "colAlarmLevel";
        colAlarmLevel.ReadOnly = true;
        colAlarmLevel.Width = 101;
        // 
        // colAlarmState
        // 
        colAlarmState.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAlarmState.DataPropertyName = "State";
        colAlarmState.HeaderText = "状态";
        colAlarmState.MinimumWidth = 9;
        colAlarmState.Name = "colAlarmState";
        colAlarmState.ReadOnly = true;
        colAlarmState.Width = 101;
        // 
        // panel1
        // 
        panel1.Controls.Add(grpSync);
        panel1.Controls.Add(grpFlowControl);
        panel1.Controls.Add(grpSpray);
        panel1.Controls.Add(grpHeating);
        panel1.Dock = DockStyle.Top;
        panel1.Location = new Point(0, 0);
        panel1.Name = "panel1";
        panel1.Size = new Size(1310, 487);
        panel1.TabIndex = 2;
        // 
        // panelChart
        // 
        panelChart.BackColor = Color.FromArgb(12, 22, 40);
        panelChart.Controls.Add(cartesianChart);
        panelChart.Dock = DockStyle.Fill;
        panelChart.Location = new Point(0, 576);
        panelChart.Margin = new Padding(6, 5, 6, 5);
        panelChart.Name = "panelChart";
        panelChart.Size = new Size(1138, 892);
        panelChart.TabIndex = 0;
        // 
        // cartesianChart
        // 
        cartesianChart.AutoUpdateEnabled = true;
        cartesianChart.BackColor = Color.FromArgb(12, 22, 40);
        cartesianChart.ChartTheme = null;
        cartesianChart.Dock = DockStyle.Fill;
        skDefaultLegend1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend1.Content = null;
        skDefaultLegend1.IsValid = false;
        skDefaultLegend1.Opacity = 1F;
        padding1.Bottom = 0F;
        padding1.Left = 0F;
        padding1.Right = 0F;
        padding1.Top = 0F;
        skDefaultLegend1.Padding = padding1;
        skDefaultLegend1.RemoveOnCompleted = false;
        skDefaultLegend1.RotateTransform = 0F;
        skDefaultLegend1.X = 0F;
        skDefaultLegend1.Y = 0F;
        cartesianChart.Legend = skDefaultLegend1;
        cartesianChart.Location = new Point(0, 0);
        cartesianChart.Margin = new Padding(6, 5, 6, 5);
        cartesianChart.MatchAxesScreenDataRatio = false;
        cartesianChart.Name = "cartesianChart";
        cartesianChart.Size = new Size(1138, 892);
        cartesianChart.TabIndex = 1;
        skDefaultTooltip1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip1.Content = null;
        skDefaultTooltip1.IsValid = false;
        skDefaultTooltip1.Opacity = 1F;
        padding2.Bottom = 0F;
        padding2.Left = 0F;
        padding2.Right = 0F;
        padding2.Top = 0F;
        skDefaultTooltip1.Padding = padding2;
        skDefaultTooltip1.RemoveOnCompleted = false;
        skDefaultTooltip1.RotateTransform = 0F;
        skDefaultTooltip1.Wedge = 10;
        skDefaultTooltip1.X = 0F;
        skDefaultTooltip1.Y = 0F;
        cartesianChart.Tooltip = skDefaultTooltip1;
        cartesianChart.TooltipFindingStrategy = LiveChartsCore.Measure.TooltipFindingStrategy.Automatic;
        cartesianChart.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
        // 
        // tmrRefresh
        // 
        tmrRefresh.Tick += tmrRefresh_Tick;
        // 
        // tmrAlarm
        // 
        tmrAlarm.Interval = 1000;
        tmrAlarm.Tick += tmrAlarm_Tick;
        // 
        // DashboardForm
        // 
        AutoScaleDimensions = new SizeF(13F, 28F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(12, 22, 40);
        ClientSize = new Size(2448, 1468);
        Controls.Add(panelChart);
        Controls.Add(panelRight);
        Controls.Add(panelControl);
        Controls.Add(panelGauges);
        Controls.Add(panelLeds);
        Controls.Add(panelHeader);
        KeyPreview = true;
        Margin = new Padding(6, 5, 6, 5);
        Name = "DashboardForm";
        Text = "大屏看板";
        Load += DashboardForm_Load;
        KeyDown += DashboardForm_KeyDown;
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelLeds.ResumeLayout(false);
        panelLeds.PerformLayout();
        panelGauges.ResumeLayout(false);
        grpLevel.ResumeLayout(false);
        grpLevel.PerformLayout();
        grpTemp.ResumeLayout(false);
        grpTemp.PerformLayout();
        grpPress.ResumeLayout(false);
        grpPress.PerformLayout();
        grpFlow.ResumeLayout(false);
        grpFlow.PerformLayout();
        grpHeating.ResumeLayout(false);
        grpHeating.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numPowerSet).EndInit();
        grpSpray.ResumeLayout(false);
        grpSpray.PerformLayout();
        grpFlowControl.ResumeLayout(false);
        grpFlowControl.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numFlowSet).EndInit();
        grpSync.ResumeLayout(false);
        grpSync.PerformLayout();
        panelRight.ResumeLayout(false);
        grpAlarm.ResumeLayout(false);
        panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvAlarm).EndInit();
        panel1.ResumeLayout(false);
        panelChart.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label NL(string t, int x, int y) =>
        new() { Text = t, Left = x, Top = y, AutoSize = true };

    private void GaugeBox(System.Windows.Forms.Panel box, System.Windows.Forms.Label title, System.Windows.Forms.Label val, string titleText, string valText, int x, System.Drawing.Color color)
    {
        box.BackColor = System.Drawing.Color.FromArgb(25, 40, 65);
        box.Location = new System.Drawing.Point(x, 15);
        box.Size = new System.Drawing.Size(250, 170);
        title = new System.Windows.Forms.Label { Text = titleText, Left = 15, Top = 12, AutoSize = true, ForeColor = System.Drawing.Color.White, Font = new System.Drawing.Font("微软雅黑", 11F) };
        val = new System.Windows.Forms.Label { Text = valText, Left = 15, Top = 60, Width = 220, Height = 60, ForeColor = color, Font = new System.Drawing.Font("Consolas", 26F, System.Drawing.FontStyle.Bold), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        box.Controls.Add(title);
        box.Controls.Add(val);
        this.panelGauges.Controls.Add(box);
    }

    #endregion

    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.Label lblHeader;
    private System.Windows.Forms.Label lblClock;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Panel panelLeds;
    private System.Windows.Forms.Panel ledRun;
    private System.Windows.Forms.Label lblLedRun;
    private System.Windows.Forms.Panel ledMotor;
    private System.Windows.Forms.Label lblLedMotor;
    private System.Windows.Forms.Panel ledEstop;
    private System.Windows.Forms.Label lblLedEstop;
    private System.Windows.Forms.Panel ledPlc;
    private System.Windows.Forms.Label lblLedPlc;
    private System.Windows.Forms.Panel panelGauges;
    private System.Windows.Forms.Panel grpLevel;
    private System.Windows.Forms.Label lblLevelTitle;
    private System.Windows.Forms.Label lblLevel;
    private System.Windows.Forms.Label lblLevelUnit;
    private System.Windows.Forms.Label lblLevelRateTitle;
    private System.Windows.Forms.Label lblLevelRate;
    private System.Windows.Forms.ProgressBar progressLevel;
    private System.Windows.Forms.Label lblLevelHighTitle;
    private System.Windows.Forms.Label lblLevelHighVal;
    private System.Windows.Forms.Panel grpTemp;
    private System.Windows.Forms.Label lblTempTitle;
    private System.Windows.Forms.Label lblTemp;
    private System.Windows.Forms.Panel grpPress;
    private System.Windows.Forms.Label lblPressTitle;
    private System.Windows.Forms.Label lblPress;
    private System.Windows.Forms.Panel grpFlow;
    private System.Windows.Forms.Label lblFlowTitle;
    private System.Windows.Forms.Label lblFlow;
    private System.Windows.Forms.Panel panelControl;
    private System.Windows.Forms.Panel grpHeating;
    private System.Windows.Forms.Label lblHeatingTitle;
    private System.Windows.Forms.Button btnHeating;
    private System.Windows.Forms.Label lblHeatingStatus;
    private System.Windows.Forms.Label lblPowerTitle;
    private System.Windows.Forms.NumericUpDown numPowerSet;
    private System.Windows.Forms.Label lblPowerUnit;
    private System.Windows.Forms.Button btnPowerApply;
    private System.Windows.Forms.Label lblPowerCurrent;
    private System.Windows.Forms.Label lblPowerCurrentVal;
    private System.Windows.Forms.Panel grpSpray;
    private System.Windows.Forms.Label lblSprayTitle;
    private System.Windows.Forms.Button btnSpray;
    private System.Windows.Forms.Label lblSprayStatus;
    private System.Windows.Forms.Panel grpFlowControl;
    private System.Windows.Forms.Label lblFlowControlTitle;
    private System.Windows.Forms.NumericUpDown numFlowSet;
    private System.Windows.Forms.Label lblFlowSetUnit;
    private System.Windows.Forms.Button btnFlowApply;
    private System.Windows.Forms.Label lblFlowCurrent;
    private System.Windows.Forms.Label lblFlowCurrentVal;
    private System.Windows.Forms.Panel grpSync;
    private System.Windows.Forms.Label lblSyncTitle;
    private System.Windows.Forms.Button btnSync;
    private System.Windows.Forms.Label lblSyncStatus;
    private System.Windows.Forms.Panel panelRight;
    private System.Windows.Forms.Panel grpAlarm;
    private System.Windows.Forms.DataGridView dgvAlarm;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmTime;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmDesc;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmLevel;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmState;
    private System.Windows.Forms.Panel panelChart;
    private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChart;
    private System.Windows.Forms.Timer tmrRefresh;
    private System.Windows.Forms.Timer tmrAlarm;
    private Panel panel1;
    private Panel panel2;
}
