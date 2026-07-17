using SqlSugar;

namespace WinFormsAI.Entities;

[SugarTable("experiment_data")]
public class ExperimentData
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "record_date", IsNullable = false)]
    public DateTime RecordDate { get; set; }

    [SugarColumn(ColumnName = "experiment_name", Length = 100, IsNullable = true)]
    public string ExperimentName { get; set; }

    [SugarColumn(ColumnName = "laser_power", IsNullable = true)]
    public float? LaserPower { get; set; }

    [SugarColumn(ColumnName = "spray_flow", IsNullable = true)]
    public float? SprayFlow { get; set; }

    [SugarColumn(ColumnName = "temperature", IsNullable = true)]
    public float? Temperature { get; set; }

    [SugarColumn(ColumnName = "pressure", IsNullable = true)]
    public float? Pressure { get; set; }

    [SugarColumn(ColumnName = "flow_rate", IsNullable = true)]
    public float? FlowRate { get; set; }

    [SugarColumn(ColumnName = "liquid_level", IsNullable = true)]
    public float? LiquidLevel { get; set; }

    [SugarColumn(ColumnName = "update_time", IsNullable = false)]
    public DateTime UpdateTime { get; set; } = DateTime.Now;
}
