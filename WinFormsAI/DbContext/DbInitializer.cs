using SqlSugar;
using WinFormsAI.Entities;
using WinFormsAI.Common;

namespace WinFormsAI.DbContext;

/// <summary>
/// 数据库初始化器
/// 启动时自动建库、建表、插入种子数据
/// </summary>
public static class DbInitializer
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetLogger("Operation");

    /// <summary>所有需要自动建表的实体类型</summary>
    private static readonly Type[] EntityTypes =
    {
        typeof(SysUser),
        typeof(SysRole),
        typeof(SysPermission),
        typeof(SysRolePermission),
        typeof(SysOperationLog),
        typeof(SysExceptionLog),
        typeof(PlcCommLog),
        typeof(Recipe),
        typeof(RecipeItem),
        typeof(RealtimeData),
        typeof(HistoryData),
        typeof(ExperimentData),
        typeof(AlarmDefinition),
        typeof(AlarmRecord)
    };

    /// <summary>
    /// 初始化数据库
    /// </summary>
    public static bool Initialize(string connectionString, bool autoCreateTable = true)
    {
        try
        {
            // 第一步：先连接 MySQL 服务器（不指定库名），创建数据库
            CreateDatabaseIfNotExists(connectionString);

            // 第二步：初始化 SqlSugar 上下文
            SqlSugarContext.Instance.Init(connectionString, false);
            var db = SqlSugarContext.Instance.Db;

            // 第三步：自动建表
            if (autoCreateTable)
            {
                foreach (var type in EntityTypes)
                {
                    db.CodeFirst.InitTables(type);
                    _logger.Info($"[DB] 表已就绪: {type.Name}");
                }
            }

            // 第四步：插入种子数据
            SeedData(db);

            _logger.Info("[DB] 数据库初始化完成。");
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[DB] 数据库初始化失败");
            return false;
        }
    }

    /// <summary>
    /// 在 MySQL 服务器上创建目标数据库（若不存在）
    /// </summary>
    private static void CreateDatabaseIfNotExists(string connectionString)
    {
        // 解析连接串中的库名
        var builder = new MySqlConnector.MySqlConnectionStringBuilder(connectionString);
        string dbName = builder.Database;

        // 用不带库名的连接串执行 CREATE DATABASE
        builder.Database = null;
        using var conn = new MySqlConnector.MySqlConnection(builder.ConnectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"CREATE DATABASE IF NOT EXISTS `{dbName}` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;";
        cmd.ExecuteNonQuery();

        _logger.Info($"[DB] 确认数据库存在: {dbName}");
    }

    /// <summary>
    /// 种子数据：默认角色、权限、管理员账号
    /// </summary>
    private static void SeedData(SqlSugarClient db)
    {
        // 1. 默认角色
        if (!db.Queryable<SysRole>().Any())
        {
            var roles = new List<SysRole>
            {
                new SysRole { RoleCode = "Admin",    RoleName = "实验管理员", Sort = 1, Remark = "液滴实验系统超级管理员，全部权限" },
                new SysRole { RoleCode = "Engineer", RoleName = "实验工程师", Sort = 2, Remark = "液滴实验配置与调试权限" },
                new SysRole { RoleCode = "Operator", RoleName = "实验操作员", Sort = 3, Remark = "液滴实验基础操作权限" }
            };
            db.Insertable(roles).ExecuteCommand();
            _logger.Info("[DB] 种子数据：3 个角色已插入。");
        }

        // 2. 默认权限
        if (!db.Queryable<SysPermission>().Any())
        {
            var perms = new List<SysPermission>
            {
                // 菜单权限
                new SysPermission { PermCode = "menu_dashboard",     PermName = "实验大屏",    PermType = 1, Sort = 1 },
                new SysPermission { PermCode = "menu_realtime",      PermName = "实时趋势",    PermType = 1, Sort = 2 },
                new SysPermission { PermCode = "menu_history",       PermName = "实验历史",    PermType = 1, Sort = 3 },
                new SysPermission { PermCode = "menu_recipe",        PermName = "配方管理",    PermType = 1, Sort = 4 },
                new SysPermission { PermCode = "menu_alarm",         PermName = "报警管理",    PermType = 1, Sort = 5 },
                new SysPermission { PermCode = "menu_user",          PermName = "用户管理",    PermType = 1, Sort = 6 },
                new SysPermission { PermCode = "menu_settings",      PermName = "系统设置",    PermType = 1, Sort = 7 },
                // 按钮权限
                new SysPermission { PermCode = "btn_recipe_download", PermName = "配方下发",   PermType = 2, Sort = 10 },
                new SysPermission { PermCode = "btn_recipe_import",   PermName = "配方导入",   PermType = 2, Sort = 11 },
                new SysPermission { PermCode = "btn_recipe_export",   PermName = "配方导出",   PermType = 2, Sort = 12 },
                new SysPermission { PermCode = "btn_user_manage",     PermName = "用户增删改", PermType = 2, Sort = 13 },
                new SysPermission { PermCode = "btn_alarm_ack",       PermName = "报警确认",   PermType = 2, Sort = 14 },
                new SysPermission { PermCode = "btn_alarm_manage",    PermName = "报警管理",   PermType = 2, Sort = 15 },
                new SysPermission { PermCode = "btn_settings_save",   PermName = "保存设置",   PermType = 2, Sort = 16 }
            };
            db.Insertable(perms).ExecuteCommand();
            _logger.Info("[DB] 种子数据：权限项已插入。");
        }

        // 3. 角色-权限映射（管理员拥有全部，工程师除用户管理外，操作员仅查看）
        if (!db.Queryable<SysRolePermission>().Any())
        {
            var allPerms = db.Queryable<SysPermission>().ToList();
            var adminRoleId = db.Queryable<SysRole>().First(r => r.RoleCode == "Admin").Id;
            var engineerRoleId = db.Queryable<SysRole>().First(r => r.RoleCode == "Engineer").Id;
            var operatorRoleId = db.Queryable<SysRole>().First(r => r.RoleCode == "Operator").Id;

            var rpList = new List<SysRolePermission>();

            // 管理员：全部
            foreach (var p in allPerms)
                rpList.Add(new SysRolePermission { RoleId = adminRoleId, PermissionId = p.Id });

            // 工程师：除用户管理外
            foreach (var p in allPerms)
            {
                if (p.PermCode == "menu_user" || p.PermCode == "btn_user_manage") continue;
                rpList.Add(new SysRolePermission { RoleId = engineerRoleId, PermissionId = p.Id });
            }

            // 操作员：看板/趋势/历史/报警查看
            var operatorCodes = new[] { "menu_dashboard", "menu_realtime", "menu_history", "menu_alarm" };
            foreach (var p in allPerms.Where(x => operatorCodes.Contains(x.PermCode)))
                rpList.Add(new SysRolePermission { RoleId = operatorRoleId, PermissionId = p.Id });

            db.Insertable(rpList).ExecuteCommand();
            _logger.Info("[DB] 种子数据：角色权限映射已插入。");
        }

        // 4. 默认管理员 admin/123456
        if (!db.Queryable<SysUser>().Any(u => u.UserName == "admin"))
        {
            var adminRole = db.Queryable<SysRole>().First(r => r.RoleCode == "Admin");
            string salt = SecurityHelper.GenerateSalt();
            string hashed = SecurityHelper.HashPassword("123456", salt);

            db.Insertable(new SysUser
            {
                UserName = "admin",
                Password = hashed,
                Salt = salt,
                RealName = "液滴实验管理员",
                RoleId = adminRole.Id,
                Phone = "13800000000",
                Email = "admin@dropletexperiment.local",
                Status = 1,
                CreateTime = DateTime.Now,
                Remark = "液滴实验系统默认管理员（admin/123456）"
            }).ExecuteCommand();

            _logger.Info("[DB] 种子数据：默认管理员 admin/123456 已创建。");
        }

        // 5. 液滴实验报警定义示例
        if (!db.Queryable<AlarmDefinition>().Any())
        {
            db.Insertable(new List<AlarmDefinition>
            {
                new AlarmDefinition { AlarmCode = "ALM_TEMP_HIGH",     AlarmDesc = "温度超上限",     TagCode = "temperature", Address = "M10.0", Level = 3 },
                new AlarmDefinition { AlarmCode = "ALM_TEMP_LOW",      AlarmDesc = "温度低于下限",   TagCode = "temperature", Address = "M10.1", Level = 2 },
                new AlarmDefinition { AlarmCode = "ALM_PRESS_HIGH",    AlarmDesc = "压力超上限",     TagCode = "pressure",    Address = "M10.2", Level = 3 },
                new AlarmDefinition { AlarmCode = "ALM_FLOW_HIGH",     AlarmDesc = "流量超上限",     TagCode = "flow",        Address = "M10.3", Level = 2 },
                new AlarmDefinition { AlarmCode = "ALM_LEVEL_HIGH",    AlarmDesc = "液位超上限",     TagCode = "level",       Address = "M10.4", Level = 3 },
                new AlarmDefinition { AlarmCode = "ALM_LEVEL_LOW",     AlarmDesc = "液位低于下限",   TagCode = "level",       Address = "M10.5", Level = 2 },
                new AlarmDefinition { AlarmCode = "ALM_HEATING_ERROR", AlarmDesc = "加热模块异常",   TagCode = null,          Address = "M10.6", Level = 3 },
                new AlarmDefinition { AlarmCode = "ALM_ESTOP",         AlarmDesc = "急停按下",       TagCode = null,          Address = "M10.7", Level = 3 }
            }).ExecuteCommand();
            _logger.Info("[DB] 种子数据：液滴实验报警定义已插入。");
        }

        // 6. 液滴实验实时点位示例
        if (!db.Queryable<RealtimeData>().Any())
        {
            db.Insertable(new List<RealtimeData>
            {
                new RealtimeData { TagCode = "temperature", TagName = "温度",    Address = "DB1.DBD0",  DataType = "Float",  Unit = "℃",     Value = "25.0" },
                new RealtimeData { TagCode = "pressure",    TagName = "压力",    Address = "DB1.DBD4",  DataType = "Float",  Unit = "MPa",   Value = "0.0" },
                new RealtimeData { TagCode = "flow",        TagName = "流量",    Address = "DB1.DBD8",  DataType = "Float",  Unit = "L/min", Value = "0.0" },
                new RealtimeData { TagCode = "level",       TagName = "液位",    Address = "DB1.DBD12", DataType = "Float",  Unit = "%",     Value = "0.0" },
                new RealtimeData { TagCode = "laser_power", TagName = "激光功率",Address = "DB1.DBD16", DataType = "Float",  Unit = "W",     Value = "0.0" },
                new RealtimeData { TagCode = "spray_flow",  TagName = "喷射流量",Address = "DB1.DBD20", DataType = "Float",  Unit = "L/min", Value = "0.0" },
                new RealtimeData { TagCode = "heating",     TagName = "加热状态",Address = "M10.0",     DataType = "Bool",   Unit = "",      Value = "False" },
                new RealtimeData { TagCode = "spray",       TagName = "喷射状态",Address = "M10.1",     DataType = "Bool",   Unit = "",      Value = "False" },
                new RealtimeData { TagCode = "sync",        TagName = "同步触发",Address = "M10.2",     DataType = "Bool",   Unit = "",      Value = "False" }
            }).ExecuteCommand();
            _logger.Info("[DB] 种子数据：液滴实验实时点位已插入。");
        }

        // 7. 实验数据示例
        if (!db.Queryable<ExperimentData>().Any())
        {
            db.Insertable(new ExperimentData
            {
                RecordDate = DateTime.Today,
                ExperimentName = "液滴实验-001",
                LaserPower = 0,
                SprayFlow = 0,
                Temperature = 25.0f,
                Pressure = 0.0f,
                FlowRate = 0.0f,
                LiquidLevel = 0.0f,
                UpdateTime = DateTime.Now
            }).ExecuteCommand();
            _logger.Info("[DB] 种子数据：实验数据已插入。");
        }

        // 8. 模拟报警记录（用于大屏看板展示）
        if (!db.Queryable<AlarmRecord>().Any())
        {
            var now = DateTime.Now;
            db.Insertable(new List<AlarmRecord>
            {
                new AlarmRecord { AlarmCode = "ALM_TEMP_HIGH", AlarmDesc = "温度超上限", CurrentValue = "78.5", Level = 3, TriggerTime = now.AddMinutes(-5), State = 0 },
                new AlarmRecord { AlarmCode = "ALM_PRESS_HIGH", AlarmDesc = "压力超上限", CurrentValue = "2.8", Level = 3, TriggerTime = now.AddMinutes(-12), State = 1, AckTime = now.AddMinutes(-10), AckBy = "admin" },
                new AlarmRecord { AlarmCode = "ALM_LEVEL_HIGH", AlarmDesc = "液位超上限", CurrentValue = "95", Level = 3, TriggerTime = now.AddMinutes(-25), State = 2, AckTime = now.AddMinutes(-23), AckBy = "admin", RecoverTime = now.AddMinutes(-15) },
                new AlarmRecord { AlarmCode = "ALM_ESTOP", AlarmDesc = "急停按下", CurrentValue = "1", Level = 3, TriggerTime = now.AddMinutes(-35), State = 2, AckTime = now.AddMinutes(-34), AckBy = "admin", RecoverTime = now.AddMinutes(-30) },
                new AlarmRecord { AlarmCode = "ALM_FLOW_HIGH", AlarmDesc = "流量超上限", CurrentValue = "8.5", Level = 2, TriggerTime = now.AddMinutes(-45), State = 1, AckTime = now.AddMinutes(-40), AckBy = "engineer" }
            }).ExecuteCommand();
            _logger.Info("[DB] 种子数据：模拟报警记录已插入。");
        }

        // 9. 加热液滴碰撞实验配方数据
        if (!db.Queryable<Recipe>().Any())
        {
            int recipeAId = db.Insertable(new Recipe { RecipeCode = "RECIPE_DROP01", RecipeName = "常温蒸馏水碰撞配方", ProductType = "蒸馏水", Version = "V1.0", DbBlock = 1, StartByte = 0, Status = 1, CreateBy = "admin", CreateTime = DateTime.Now, Remark = "常温蒸馏水液滴碰撞实验标准参数" }).ExecuteReturnIdentity();
            int recipeBId = db.Insertable(new Recipe { RecipeCode = "RECIPE_DROP02", RecipeName = "加热乙醇碰撞配方", ProductType = "乙醇溶液", Version = "V1.0", DbBlock = 1, StartByte = 100, Status = 1, CreateBy = "admin", CreateTime = DateTime.Now, Remark = "加热乙醇溶液液滴碰撞实验参数" }).ExecuteReturnIdentity();
            int recipeCId = db.Insertable(new Recipe { RecipeCode = "RECIPE_DROP03", RecipeName = "高温甘油碰撞配方", ProductType = "甘油溶液", Version = "V1.0", DbBlock = 1, StartByte = 200, Status = 1, CreateBy = "admin", CreateTime = DateTime.Now, Remark = "高温甘油液滴碰撞实验参数" }).ExecuteReturnIdentity();

            var items = new List<RecipeItem>();
            
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "碰撞速度", ItemCode = "IMPACT_VEL", DataType = "Float", Offset = 0, Value = "5.0", Unit = "m/s", MinValue = "1.0", MaxValue = "15.0", Sort = 1 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "液滴直径", ItemCode = "DROPLET_DIA", DataType = "Float", Offset = 4, Value = "0.5", Unit = "mm", MinValue = "0.1", MaxValue = "2.0", Sort = 2 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "目标温度", ItemCode = "SET_TEMP", DataType = "Float", Offset = 8, Value = "25", Unit = "℃", MinValue = "15", MaxValue = "40", Sort = 3 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "目标压力", ItemCode = "SET_PRESS", DataType = "Float", Offset = 12, Value = "0.8", Unit = "MPa", MinValue = "0.3", MaxValue = "1.5", Sort = 4 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "碰撞角度", ItemCode = "IMPACT_ANGLE", DataType = "Float", Offset = 16, Value = "90", Unit = "°", MinValue = "15", MaxValue = "180", Sort = 5 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "液位上限", ItemCode = "LEVEL_MAX", DataType = "Float", Offset = 20, Value = "80", Unit = "%", MinValue = "50", MaxValue = "95", Sort = 6 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "加热开关", ItemCode = "HEAT_ON", DataType = "Bool", Offset = 24, BitOffset = 0, Value = "false", Sort = 7 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "喷射开关", ItemCode = "SPRAY_ON", DataType = "Bool", Offset = 24, BitOffset = 1, Value = "true", Sort = 8 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "同步触发", ItemCode = "SYNC_ON", DataType = "Bool", Offset = 24, BitOffset = 2, Value = "true", Sort = 9 });
            items.Add(new RecipeItem { RecipeId = recipeAId, ItemName = "实验时长", ItemCode = "EXPT_DURATION", DataType = "Int32", Offset = 28, Value = "300", Unit = "s", MinValue = "60", MaxValue = "3600", Sort = 10 });
            
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "碰撞速度", ItemCode = "IMPACT_VEL", DataType = "Float", Offset = 100, Value = "6.5", Unit = "m/s", MinValue = "1.0", MaxValue = "15.0", Sort = 1 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "液滴直径", ItemCode = "DROPLET_DIA", DataType = "Float", Offset = 104, Value = "0.4", Unit = "mm", MinValue = "0.1", MaxValue = "2.0", Sort = 2 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "目标温度", ItemCode = "SET_TEMP", DataType = "Float", Offset = 108, Value = "75", Unit = "℃", MinValue = "50", MaxValue = "120", Sort = 3 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "目标压力", ItemCode = "SET_PRESS", DataType = "Float", Offset = 112, Value = "1.2", Unit = "MPa", MinValue = "0.5", MaxValue = "2.0", Sort = 4 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "碰撞角度", ItemCode = "IMPACT_ANGLE", DataType = "Float", Offset = 116, Value = "60", Unit = "°", MinValue = "15", MaxValue = "180", Sort = 5 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "液位上限", ItemCode = "LEVEL_MAX", DataType = "Float", Offset = 120, Value = "75", Unit = "%", MinValue = "50", MaxValue = "95", Sort = 6 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "加热开关", ItemCode = "HEAT_ON", DataType = "Bool", Offset = 124, BitOffset = 0, Value = "true", Sort = 7 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "喷射开关", ItemCode = "SPRAY_ON", DataType = "Bool", Offset = 124, BitOffset = 1, Value = "true", Sort = 8 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "同步触发", ItemCode = "SYNC_ON", DataType = "Bool", Offset = 124, BitOffset = 2, Value = "true", Sort = 9 });
            items.Add(new RecipeItem { RecipeId = recipeBId, ItemName = "实验时长", ItemCode = "EXPT_DURATION", DataType = "Int32", Offset = 128, Value = "600", Unit = "s", MinValue = "60", MaxValue = "3600", Sort = 10 });
            
            items.Add(new RecipeItem { RecipeId = recipeCId, ItemName = "碰撞速度", ItemCode = "IMPACT_VEL", DataType = "Float", Offset = 200, Value = "4.0", Unit = "m/s", MinValue = "1.0", MaxValue = "15.0", Sort = 1 });
            items.Add(new RecipeItem { RecipeId = recipeCId, ItemName = "液滴直径", ItemCode = "DROPLET_DIA", DataType = "Float", Offset = 204, Value = "0.6", Unit = "mm", MinValue = "0.1", MaxValue = "2.0", Sort = 2 });
            items.Add(new RecipeItem { RecipeId = recipeCId, ItemName = "目标温度", ItemCode = "SET_TEMP", DataType = "Float", Offset = 208, Value = "100", Unit = "℃", MinValue = "60", MaxValue = "150", Sort = 3 });
            items.Add(new RecipeItem { RecipeId = recipeCId, ItemName = "目标压力", ItemCode = "SET_PRESS", DataType = "Float", Offset = 212, Value = "1.5", Unit = "MPa", MinValue = "0.5", MaxValue = "2.5", Sort = 4 });
            items.Add(new RecipeItem { RecipeId = recipeCId, ItemName = "碰撞角度", ItemCode = "IMPACT_ANGLE", DataType = "Float", Offset = 216, Value = "45", Unit = "°", MinValue = "15", MaxValue = "180", Sort = 5 });
            items.Add(new RecipeItem { RecipeId = recipeCId, ItemName = "液位上限", ItemCode = "LEVEL_MAX", DataType = "Float", Offset = 220, Value = "70", Unit = "%", MinValue = "50", MaxValue = "95", Sort = 6 });
            items.Add(new RecipeItem { RecipeId = recipeCId, ItemName = "加热开关", ItemCode = "HEAT_ON", DataType = "Bool", Offset = 224, BitOffset = 0, Value = "true", Sort = 7 });
            items.Add(new RecipeItem { RecipeId = recipeCId, ItemName = "喷射开关", ItemCode = "SPRAY_ON", DataType = "Bool", Offset = 224, BitOffset = 1, Value = "true", Sort = 8 });
            items.Add(new RecipeItem { RecipeId = recipeCId, ItemName = "同步触发", ItemCode = "SYNC_ON", DataType = "Bool", Offset = 224, BitOffset = 2, Value = "true", Sort = 9 });
            items.Add(new RecipeItem { RecipeId = recipeCId, ItemName = "实验时长", ItemCode = "EXPT_DURATION", DataType = "Int32", Offset = 228, Value = "900", Unit = "s", MinValue = "60", MaxValue = "3600", Sort = 10 });

            db.Insertable(items).ExecuteCommand();
            _logger.Info("[DB] 种子数据：加热液滴碰撞实验配方数据已插入。");
        }
    }
}
