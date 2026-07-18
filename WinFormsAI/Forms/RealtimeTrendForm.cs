using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;
using System.Collections.ObjectModel;
using WinFormsAI.Common;
using WinFormsAI.DbContext;

namespace WinFormsAI.Forms;

public partial class RealtimeTrendForm : Form
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    private const int POINTS = 120;

    private readonly ObservableCollection<double> _temp = new();
    private readonly ObservableCollection<double> _press = new();
    private readonly ObservableCollection<double> _flow = new();
    private readonly ObservableCollection<double> _level = new();

    private class TagDef { public string Code; public string Name; public string Unit; public string Address; public string Type; }
    private readonly List<TagDef> _tags = new()
    {
        new TagDef { Code="temperature", Name="温度", Unit="℃",   Address="DB1.DBD0",  Type="Float" },
        new TagDef { Code="pressure",    Name="压力", Unit="MPa", Address="DB1.DBD4",  Type="Float" },
        new TagDef { Code="flow",        Name="流量", Unit="L/min", Address="DB1.DBD8", Type="Float" },
        new TagDef { Code="level",       Name="液位", Unit="%",   Address="DB1.DBD12", Type="Float" }
    };

    private int _tick = 0;
    private int _sampleCount = 0;
    private readonly Random _rnd = new();

    private LineSeries<double> _tempSeries;
    private LineSeries<double> _pressSeries;
    private LineSeries<double> _flowSeries;
    private LineSeries<double> _levelSeries;

    public RealtimeTrendForm()
    {
        InitializeComponent();
        Text = "实时趋势";
        FormBorderStyle = FormBorderStyle.Sizable;
        WindowState = FormWindowState.Maximized;
    }

    private void RealtimeTrendForm_Load(object sender, EventArgs e)
    {
        InitializeCharts();

        cmbInterval.SelectedIndex = 0;
        tmrRefresh.Interval = 1000;
        tmrRefresh.Start();
    }

    private void InitializeCharts()
    {
        _tempSeries = new LineSeries<double>
        {
            Name = "温度",
            Values = _temp,
            Stroke = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.Red, 2),
            Fill = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.Red.WithAlpha(20)),
            GeometrySize = 0
        };

        _pressSeries = new LineSeries<double>
        {
            Name = "压力",
            Values = _press,
            Stroke = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.DodgerBlue, 2),
            Fill = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.DodgerBlue.WithAlpha(20)),
            GeometrySize = 0
        };

        _flowSeries = new LineSeries<double>
        {
            Name = "流量",
            Values = _flow,
            Stroke = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LimeGreen, 2),
            Fill = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.LimeGreen.WithAlpha(20)),
            GeometrySize = 0
        };

        _levelSeries = new LineSeries<double>
        {
            Name = "液位",
            Values = _level,
            Stroke = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.Magenta, 2),
            Fill = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.Magenta.WithAlpha(20)),
            GeometrySize = 0
        };

        chartTemp.Series = new ISeries[] { _tempSeries };
        chartTemp.XAxes = new[] { new Axis
        {
            Name = "采样点",
            //Labels = new List<string>(),
            TextSize = 24,
            NamePaint = new SolidColorPaint(SKColors.White),
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White)
        } };
        chartTemp.YAxes = new[] { new Axis
        {
            Name = "温度(℃)",
            TextSize = 24,
            MinLimit = 0,
            MaxLimit = 100,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White)
        } };
        chartTemp.LegendPosition = LiveChartsCore.Measure.LegendPosition.Top;
        chartTemp.LegendTextSize = 24;
        chartTemp.BackColor = Color.FromArgb(30, 40, 60);
        chartTemp.LegendTextPaint = new SolidColorPaint(SKColors.White);

        chartPress.Series = new ISeries[] { _pressSeries };
        chartPress.XAxes = new[] { new Axis
        {
            Name = "采样点",
            //Labels = new List<string>(),
            TextSize = 24,
            NamePaint = new SolidColorPaint(SKColors.White),
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White)
        } };
        chartPress.YAxes = new[] { new Axis
        {
            Name = "压力(MPa)",
            TextSize = 24,
            MinLimit = 0,
            MaxLimit = 5,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White)
        } };
        chartPress.LegendPosition = LiveChartsCore.Measure.LegendPosition.Top;
        chartPress.LegendTextSize = 24;
        chartPress.BackColor = Color.FromArgb(30, 40, 60);
        chartPress.LegendTextPaint = new SolidColorPaint(SKColors.White);

        chartFlow.Series = new ISeries[] { _flowSeries };
        chartFlow.XAxes = new[] { new Axis
        {
            Name = "采样点",
            //Labels = new List<string>(),
            TextSize = 24,
            NamePaint = new SolidColorPaint(SKColors.White),
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White)
        } };
        chartFlow.YAxes = new[] { new Axis
        {
            Name = "流量(L/min)",
            TextSize = 24,
            MinLimit = 0,
            MaxLimit = 10,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White)
        } };
        chartFlow.LegendPosition = LiveChartsCore.Measure.LegendPosition.Top;
        chartFlow.LegendTextSize = 24;
        chartFlow.BackColor = Color.FromArgb(30, 40, 60);
        chartFlow.LegendTextPaint = new SolidColorPaint(SKColors.White);

        chartLevel.Series = new ISeries[] { _levelSeries };
        chartLevel.XAxes = new[] { new Axis
        {
            Name = "采样点",
            //Labels = new List<string>(),
            TextSize = 24,
            NamePaint = new SolidColorPaint(SKColors.White),
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White)
        } };
        chartLevel.YAxes = new[] { new Axis
        {
            Name = "液位(%)",
            TextSize = 24,
            MinLimit = 0,
            MaxLimit = 100,
            LabelsPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            TicksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White),
            SubticksPaint = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(SKColors.White)
        } };
        chartLevel.LegendPosition = LiveChartsCore.Measure.LegendPosition.Top;
        chartLevel.LegendTextSize = 24;
        chartLevel.BackColor = Color.FromArgb(30, 40, 60);
        chartLevel.LegendTextPaint = new SolidColorPaint(SKColors.White);
    }

    private void RefreshData()
    {
        _tick++;
        double t = 0, p = 0, f = 0, l = 0;
        bool hasData = false;

        try
        {
            if (Global.UseMockData)
            {
                t = Simulate(_tags[0].Code);
                p = Simulate(_tags[1].Code);
                f = Simulate(_tags[2].Code);
                l = Simulate(_tags[3].Code);
                hasData = true;
            }
            else if (Global.PlcService != null && Global.PlcService.IsConnected)
            {
                t = Global.PlcService.ReadFloat(_tags[0].Address).Content;
                p = Global.PlcService.ReadFloat(_tags[1].Address).Content;
                f = Global.PlcService.ReadFloat(_tags[2].Address).Content;
                l = Global.PlcService.ReadFloat(_tags[3].Address).Content;
                hasData = true;
            }
        }
        catch (Exception ex)
        {
            _logger.Warn($"[趋势] 采集异常: {ex.Message}");
            if (Global.UseMockData)
            {
                t = Simulate(_tags[0].Code);
                p = Simulate(_tags[1].Code);
                f = Simulate(_tags[2].Code);
                l = Simulate(_tags[3].Code);
                hasData = true;
            }
        }

        if (!hasData) return;

        _sampleCount++;

        UpdateCollection(_temp, t);
        UpdateCollection(_press, p);
        UpdateCollection(_flow, f);
        UpdateCollection(_level, l);

        lblTemp.Text = t.ToString("F2");
        lblPress.Text = p.ToString("F3");
        lblFlow.Text = f.ToString("F2");
        lblLevel.Text = l.ToString("F2");

        UpdateXLabels();
        SaveHistory(t, p, f, l);
    }

    private void UpdateCollection(ObservableCollection<double> col, double value)
    {
        col.Add(value);
        if (col.Count > POINTS) col.RemoveAt(0);
    }

    private void UpdateXLabels()
    {
        UpdateChartXLabels(chartTemp);
        UpdateChartXLabels(chartPress);
        UpdateChartXLabels(chartFlow);
        UpdateChartXLabels(chartLevel);
    }

    private void UpdateChartXLabels(CartesianChart chart)
    {
        var xAxis = chart.XAxes.FirstOrDefault() as Axis;
        if (xAxis != null)
        {
            xAxis.Labeler = value => (value % 5 == 0) ? value.ToString("F0") : "";
        }
        //var xAxis = chart.XAxes.FirstOrDefault() as Axis;
        //if (xAxis != null)
        //{
        //    if (_sampleCount <= POINTS)
        //    {
        //        xAxis.MinLimit = 0;
        //        xAxis.MaxLimit = POINTS;
        //    }
        //    else
        //    {
        //        // 数据填满 120 个点后，视窗随实际采样数精准向右平移
        //        xAxis.MinLimit = _sampleCount - POINTS;
        //        xAxis.MaxLimit = _sampleCount;
        //    }
        //}
    }

    private double Simulate(string code)
    {
        double phase = _tick * 0.1;
        return code switch
        {
            "temperature" => 50 + 20 * Math.Sin(phase) + _rnd.Next(-2, 3),
            "pressure"    => 1.5 + 0.5 * Math.Sin(phase * 0.7) + _rnd.NextDouble() * 0.1,
            "flow"        => 2.5 + 1.0 * Math.Sin(phase * 0.8) + _rnd.NextDouble() * 0.2,
            "level"       => 60 + 15 * Math.Sin(phase * 0.3) + _rnd.Next(-3, 4),
            _ => 0
        };
    }

    private void SaveHistory(double t, double p, double f, double l)
    {
        Task.Run(() =>
        {
            try
            {
                using var db = SqlSugarContext.Instance.NewClient();
                var now = DateTime.Now;
                db.Insertable(new Entities.HistoryData { TagCode = "temperature", TagName = "温度", Value = t.ToString("F2"), Unit = "℃",   RecordTime = now }).ExecuteCommand();
                db.Insertable(new Entities.HistoryData { TagCode = "pressure",    TagName = "压力", Value = p.ToString("F3"), Unit = "MPa", RecordTime = now }).ExecuteCommand();
                db.Insertable(new Entities.HistoryData { TagCode = "flow",        TagName = "流量", Value = f.ToString("F2"), Unit = "L/min", RecordTime = now }).ExecuteCommand();
                db.Insertable(new Entities.HistoryData { TagCode = "level",       TagName = "液位", Value = l.ToString("F2"), Unit = "%",   RecordTime = now }).ExecuteCommand();
            }
            catch (Exception ex)
            {
                _logger.Warn($"[趋势] 历史数据保存失败: {ex.Message}");
            }
        });
    }

    private void tmrRefresh_Tick(object sender, EventArgs e) => RefreshData();

    private void cmbInterval_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbInterval.SelectedItem == null) return;
        int ms = int.Parse(cmbInterval.SelectedItem.ToString()!);
        tmrRefresh.Interval = ms;
    }

    private void btnPause_Click(object sender, EventArgs e)
    {
        if (tmrRefresh.Enabled)
        {
            tmrRefresh.Stop();
            btnPause.Text = "继续";
        }
        else
        {
            tmrRefresh.Start();
            btnPause.Text = "暂停";
        }
    }

    private void btnTemp_Click(object sender, EventArgs e)
    {
        chartTemp.Visible = true;
        chartPress.Visible = false;
        chartFlow.Visible = false;
        chartLevel.Visible = false;
    }

    private void btnPress_Click(object sender, EventArgs e)
    {
        chartTemp.Visible = false;
        chartPress.Visible = true;
        chartFlow.Visible = false;
        chartLevel.Visible = false;
    }

    private void btnFlow_Click(object sender, EventArgs e)
    {
        chartTemp.Visible = false;
        chartPress.Visible = false;
        chartFlow.Visible = true;
        chartLevel.Visible = false;
    }

    private void btnLevel_Click(object sender, EventArgs e)
    {
        chartTemp.Visible = false;
        chartPress.Visible = false;
        chartFlow.Visible = false;
        chartLevel.Visible = true;
    }

    private void RealtimeTrendForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        tmrRefresh.Stop();
    }
}
