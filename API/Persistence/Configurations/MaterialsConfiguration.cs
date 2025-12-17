using System;
using API.Models.Legacy;
using API.Models.New.Basic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Persistence.Configurations;

public class MaterialsConfiguration : IEntityTypeConfiguration<Basic_Material>
{
    public void Configure(EntityTypeBuilder<Basic_Material> builder)
    {
        //映射表名
        builder.ToTable("Basic_Material");
        //配置主键
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
                .ValueGeneratedNever() 
                .IsRequired();

        builder.Property(t => t.Code)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("")
            .HasComment("物料编码");

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(150)
            .HasDefaultValue("")
            .HasComment("物料名称");

        builder.Property(t => t.Specs)
            .IsRequired()
            .HasMaxLength(150)
            .HasDefaultValue("")
            .HasComment("物料规格");

        builder.Property(t => t.Model)
            .IsRequired()
            .HasMaxLength(150)
            .HasDefaultValue("")
            .HasComment("物料型号");

        builder.Property(t => t.MinPackage)
            .IsRequired()
            .HasPrecision(18, 6)
            .HasDefaultValue(0m)
            .HasComment("物料单位");

        builder.Property(t => t.Remark)
            .IsRequired()
            .HasMaxLength(150)
            .HasDefaultValue("")
            .HasComment("备注");

        builder.Property(t => t.MaterialTypeId)
            .IsRequired()
            .HasComment("物料类型");

        builder.Property(t => t.UnitId)
            .IsRequired()
            .HasComment("物料单位");

        builder.Property(t => t.CreateUserId)
            .IsRequired();

        builder.Property(t => t.LastUpdateUserId)
            .IsRequired();

    }
}
