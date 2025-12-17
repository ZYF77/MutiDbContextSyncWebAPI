using System;
using API.Models.New.Basic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace API.Data;

public class NewAppDbContext(DbContextOptions<NewAppDbContext> options) : DbContext(options)
{
    public DbSet<Basic_Material> Materials { get; set; }
    public DbSet<Basic_MaterialType> MaterialTypes { get; set; }
    public DbSet<Basic_Unit> Units { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //  加载所有实体配置 (HasKey, Property等其他配置)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NewAppDbContext).Assembly);

        // 1. 定义转换器（写入时保持原样，读取时标记为 UTC）
        var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => v, // 【修改点】不要 ToUniversalTime，信任业务层传入的是 UtcNow
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
        );

        var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
            v => v, // 【修改点】保持原样
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null
        );

        // 2. 批量应用
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // 遍历所有属性
            foreach (var property in entityType.GetProperties())
            {
                // --- A. 针对所有 DateTime 类型的通用处理 ---
            if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
            {
                // 1. 设置转换器
                property.SetValueConverter(
                    property.ClrType == typeof(DateTime) ? dateTimeConverter : nullableDateTimeConverter
                );

                // 2. 统一数据库列类型为 datetime (而不是 datetime2)
                property.SetColumnType("datetime");
            }

            // --- B. 针对特定名字字段的特殊处理 (约定优于配置) ---
            if (property.Name == "CreateDate" || property.Name == "LastUpdateDate")
            {
                // 3. 设置默认值 SQL
                property.SetDefaultValueSql("getutcdate()");
                
                // 4. 强制设为必填 (如果你的实体里还没写 IsRequired)
                property.IsNullable = false; 
            }
            }
        }
    }
}
