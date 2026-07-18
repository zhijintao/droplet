using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using ScottPlot.Colormaps;
using ScottPlot.Palettes;
using SkiaSharp;
using System.Collections.ObjectModel;
using WinFormsAI.Common;
using WinFormsAI.DbContext;
using WinFormsAI.Entities;

namespace WinFormsAI.Forms;

public partial class DashboardForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    private int _tick = 0;
    private int _sampleCount = 0;
    private readonly Random _rnd = new();

    private readonly ObservableCollection<double> _tempHistory = new();
    private readonly ObservableCollection<double> _pressHistory = new();
    private readonly ObservableCollection<double> _flowHistory = new();
    private readonly ObservableCollection<double> _levelHistory = new();

    private bool _heatingOn = false;
    private bool _sprayOn = false;
    private bool _syncOn = false;
    private double _currentPower = 0;
    private double _currentFlow = 0;

    private readonly List<AlarmDefinition> _alarmDefs = new();
    private int _lastAlarmTick = 0;

    public DashboardForm()
    {
        InitializeComponent();
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;
        DoubleBuffered = true;
    }

    private void DashboardForm_Load(object sender, EventArgs e)
    {
        btnClose.Parent = this;
        btnClose.BringToFront();

        InitChart();
        LoadAlarms();

        tmrRefresh.Interval = AppConfig.DashboardRefreshMs;
        tmrRefresh.Start();
        tmrAlarm.Start();
        RefreshData();
    }

    private void InitChart()
    {
        var tempSeries = new LineSeries<double>
        {
            Name = "温度",
            Values = _tempHistory,
            Stroke = new SolidColorPaint(SKColors.Red, 3),
            Fill = null,
            GeometrySize = 0
        };

        cartesianChart.Series = new ISeries[] { tempSeries };
        cartesianChart.XAxes = new[] { new Axis
        {
            Name = "采样点",
            //Labels = new List<string>(),
            LabelsRotation = 0,
            TextSize = 24,
            NamePaint = new SolidColorPaint(SKColors.White),
            LabelsPaint = new SolidColorPaint(SKColors.White),
            TicksPaint = new SolidColorPaint(SKColors.LightGray),
            SubticksPaint = new SolidColorPaint(SKColors.LightGray)
        } };
        cartesianChart.YAxes = new[] { new Axis
        {
            Name = "温度 (°C)",
            TextSize = 24,
            MinLimit = 0,
            MaxLimit = 100,
            LabelsPaint = new SolidColorPaint(SKColors.White),
            TicksPaint = new SolidColorPaint(SKColors.LightGray),
            SubticksPaint = new SolidColorPaint(SKColors.LightGray)
        } };
        cartesianChart.LegendPosition = LegendPosition.Top;
        cartesianChart.LegendTextSize = 30;
        cartesianChart.LegendBackgroundPaint = new SolidColorPaint(new SKColor(30, 50, 80));
        cartesianChart.LegendTextPaint = new SolidColorPaint(SKColors.White);
        cartesianChart.TooltipPosition = TooltipPosition.Hidden;
    }

    private void RefreshData()
    {
        _tick++;
        try
        {
            double temp = 0, press = 0, flow = 0, level = 0;
            bool motor = false, estop = false;
            bool hasData = false;

            if (Global.UseMockData)
            {
                temp = 50 + 20 * Math.Sin(_tick * 0.1) + _rnd.Next(-2, 3);
                press = 1.5 + 0.5 * Math.Sin(_tick * 0.07) + _rnd.NextDouble() * 0.1;
                flow = 2.5 + 1.0 * Math.Sin(_tick * 0.08) + _rnd.NextDouble() * 0.2;
                level = 60 + 15 * Math.Sin(_tick * 0.03) + _rnd.Next(-3, 4);
                motor = true;
                estop = false;
                hasData = true;
            }
            else if (Global.PlcService != null && Global.PlcService.IsConnected)
            {
                temp = Global.PlcService.ReadFloat("DB1.DBD0").Content;
                press = Global.PlcService.ReadFloat("DB1.DBD4").Content;
                flow = Global.PlcService.ReadFloat("DB1.DBD8").Content;
                level = Global.PlcService.ReadFloat("DB1.DBD12").Content;
                motor = Global.PlcService.ReadBool("M10.2").Content;
                estop = Global.PlcService.ReadBool("M10.3").Content;
                hasData = true;
            }

            lblClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            if (temp < -100 || temp > 500) temp = 0;
            if (press < 0 || press > 100) press = 0;
            if (flow < 0 || flow > 100) flow = 0;
            if (level < 0 || level > 100) level = 0;

            lblTemp.Text = temp.ToString("F1");
            lblPress.Text = press.ToString("F2");
            lblFlow.Text = flow.ToString("F2");
            lblLevel.Text = level.ToString("F1");
            lblLevelRate.Text = level.ToString("F1") + "%";

            progressLevel.Value = (int)Math.Min(level, 100);

            if (level > 80)
            {
                lblLevel.ForeColor = Color.Red;
                progressLevel.ForeColor = Color.Red;
            }
            else if (level > 50)
            {
                lblLevel.ForeColor = Color.Yellow;
                progressLevel.ForeColor = Color.Yellow;
            }
            else
            {
                lblLevel.ForeColor = Color.LimeGreen;
                progressLevel.ForeColor = Color.LimeGreen;
            }

            SetLed(ledRun, true, Color.LimeGreen);
            SetLed(ledMotor, motor, motor ? Color.LimeGreen : Color.Red);
            SetLed(ledEstop, !estop, estop ? Color.Red : Color.LimeGreen);
            SetLed(ledPlc, Global.PlcService?.IsConnected ?? false, (Global.PlcService?.IsConnected ?? false) ? Color.LimeGreen : Color.Red);

            if (hasData)
            {
                UpdateTempChart(temp);
            }
        }
        catch (Exception ex)
        {
            _logger.Warn($"[看板] 刷新异常: {ex.Message}");
        }
    }

    private void UpdateTempChart(double temp)
    {
        _sampleCount++;
        _tempHistory.Add(temp);
        if (_tempHistory.Count > 50) _tempHistory.RemoveAt(0);

        var xAxis = cartesianChart.XAxes.FirstOrDefault() as Axis;
        xAxis.Labeler = value => (value % 5 == 0) ? value.ToString("F0") : "";
        //if (xAxis?.Labels is List<string> xLabels)
        //{
        //    xLabels.Clear();
        //    int startIdx = Math.Max(0, _sampleCount - _tempHistory.Count);
        //    for (int i = 0; i < _tempHistory.Count; i += 10)
        //        xLabels.Add((startIdx + i).ToString());
        //}
    }

    private void SetLed(Panel led, bool on, Color onColor)
    {
        if (led.InvokeRequired) { led.Invoke(new Action(() => SetLed(led, on, onColor))); return; }
        led.BackColor = on ? onColor : Color.Gray;
    }

    private void LoadAlarms()
    {
        try
        {
            using var db = SqlSugarContext.Instance.NewClient();
            var alarms = db.Queryable<AlarmRecord>()
                .Where(a => a.State == 0)
                .OrderByDescending(a => a.TriggerTime)
                .Take(50)
                .ToList();
            dgvAlarm.AutoGenerateColumns = false;
            dgvAlarm.DataSource = alarms;

            if (_alarmDefs.Count == 0)
            {
                _alarmDefs.AddRange(db.Queryable<AlarmDefinition>()
                    .Where(a => a.Status == 1)
                    .ToList());
            }
        }
        catch (Exception ex) { _logger.Warn($"[看板] 加载报警失败: {ex.Message}"); }
    }

    private void SimulateAlarm()
    {
        if (_alarmDefs.Count == 0) return;

        int alarmInterval = 20;
        if (_tick - _lastAlarmTick < alarmInterval) return;

        if (_rnd.NextDouble() > 0.3) return;

        var def = _alarmDefs[_rnd.Next(_alarmDefs.Count)];

        try
        {
            using var db = SqlSugarContext.Instance.NewClient();

            bool exists = db.Queryable<AlarmRecord>()
                .Any(a => a.AlarmCode == def.AlarmCode && a.State == 0);
            if (exists) return;

            var record = new AlarmRecord
            {
                AlarmCode = def.AlarmCode,
                AlarmDesc = def.AlarmDesc,
                CurrentValue = (50 + _rnd.Next(30)).ToString("F1"),
                Level = def.Level,
                TriggerTime = DateTime.Now,
                State = 0
            };
            db.Insertable(record).ExecuteCommand();
            _logger.Info($"[看板] 模拟报警触发: {def.AlarmCode}");
            _lastAlarmTick = _tick;
        }
        catch (Exception ex) { _logger.Warn($"[看板] 模拟报警失败: {ex.Message}"); }
    }

    private void tmrRefresh_Tick(object sender, EventArgs e) => RefreshData();

    private void tmrAlarm_Tick(object sender, EventArgs e)
    {
        if (_tick % 5 == 0) LoadAlarms();

        if (Global.PlcService == null || !Global.PlcService.IsConnected)
        {
            SimulateAlarm();
        }

        if (dgvAlarm.Rows.Count > 0)
        {
            try { dgvAlarm.FirstDisplayedScrollingRowIndex = (dgvAlarm.FirstDisplayedScrollingRowIndex + 1) % dgvAlarm.Rows.Count; }
            catch { }
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        if (tmrRefresh.Enabled)
        {
            tmrRefresh.Stop();
            tmrAlarm.Stop();
            btnClose.Text = "继续";
            btnClose.BackColor = Color.FromArgb(50, 150, 100);
        }
        else
        {
            tmrRefresh.Start();
            tmrAlarm.Start();
            btnClose.Text = "暂停";
            btnClose.BackColor = Color.FromArgb(200, 150, 50);
        }
    }

    private void DashboardForm_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape) btnClose_Click(sender, e);
    }

    private void btnHeating_Click(object sender, EventArgs e)
    {
        _heatingOn = !_heatingOn;
        UpdateControlButtons();

        if (Global.PlcService != null && Global.PlcService.IsConnected)
        {
            Global.PlcService.WriteBool("M10.0", _heatingOn);
        }
        else
        {
            _logger.Info($"[看板] 模拟加热控制: {(_heatingOn ? "开启" : "关闭")}");
        }
    }

    private void btnPowerApply_Click(object sender, EventArgs e)
    {
        _currentPower = (double)numPowerSet.Value;
        lblPowerCurrentVal.Text = _currentPower.ToString("F1");

        if (Global.PlcService != null && Global.PlcService.IsConnected)
        {
            Global.PlcService.WriteFloat("DB1.DBD20", (float)_currentPower);
        }
        else
        {
            _logger.Info($"[看板] 模拟设置激光功率: {_currentPower} W");
        }
    }

    private void btnSpray_Click(object sender, EventArgs e)
    {
        _sprayOn = !_sprayOn;
        UpdateControlButtons();

        if (Global.PlcService != null && Global.PlcService.IsConnected)
        {
            Global.PlcService.WriteBool("M10.1", _sprayOn);
        }
        else
        {
            _logger.Info($"[看板] 模拟喷射控制: {(_sprayOn ? "开启" : "关闭")}");
        }
    }

    private void btnFlowApply_Click(object sender, EventArgs e)
    {
        _currentFlow = (double)numFlowSet.Value;
        lblFlowCurrentVal.Text = _currentFlow.ToString("F2");

        if (Global.PlcService != null && Global.PlcService.IsConnected)
        {
            Global.PlcService.WriteFloat("DB1.DBD24", (float)_currentFlow);
        }
        else
        {
            _logger.Info($"[看板] 模拟设置流量: {_currentFlow} L/min");
        }
    }

    private void btnSync_Click(object sender, EventArgs e)
    {
        _syncOn = !_syncOn;
        UpdateControlButtons();

        if (Global.PlcService != null && Global.PlcService.IsConnected)
        {
            Global.PlcService.WriteBool("M10.4", _syncOn);
        }
        else
        {
            _logger.Info($"[看板] 模拟同步触发: {(_syncOn ? "开启" : "关闭")}");
        }
    }

    private void UpdateControlButtons()
    {
        btnHeating.BackColor = _heatingOn ? Color.FromArgb(255, 100, 50) : Color.FromArgb(60, 80, 100);
        btnHeating.Text = _heatingOn ? "关闭加热" : "开启加热";
        lblHeatingStatus.Text = _heatingOn ? "运行中" : "停止";
        lblHeatingStatus.ForeColor = _heatingOn ? Color.LimeGreen : Color.Gray;

        btnSpray.BackColor = _sprayOn ? Color.FromArgb(255, 100, 50) : Color.FromArgb(60, 80, 100);
        btnSpray.Text = _sprayOn ? "关闭喷射" : "开启喷射";
        lblSprayStatus.Text = _sprayOn ? "运行中" : "停止";
        lblSprayStatus.ForeColor = _sprayOn ? Color.LimeGreen : Color.Gray;

        btnSync.BackColor = _syncOn ? Color.FromArgb(255, 100, 50) : Color.FromArgb(60, 80, 100);
        btnSync.Text = _syncOn ? "关闭同步" : "开启同步";
        lblSyncStatus.Text = _syncOn ? "触发中" : "停止";
        lblSyncStatus.ForeColor = _syncOn ? Color.LimeGreen : Color.Gray;
    }
}
