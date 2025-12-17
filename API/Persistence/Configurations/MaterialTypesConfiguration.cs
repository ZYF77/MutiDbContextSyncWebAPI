using System;
using API.Models.New.Basic;
using API.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Persistence.Configurations;

public class MaterialTypesConfiguration : IEntityTypeConfiguration<Basic_MaterialType>
{
    public void Configure(EntityTypeBuilder<Basic_MaterialType> builder)
    {
        //映射表名
        builder.ToTable("Basic_MaterialType");
        //配置主键
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
                .ValueGeneratedNever() 
                .IsRequired();

        builder.Property(t => t.Code)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("")
            .HasComment("物料类型编码");

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(150)
            .HasDefaultValue("")
            .HasComment("物料类型名称");
        builder.Property(t => t.Remark)
            .IsRequired()
            .HasMaxLength(150)
            .HasDefaultValue("")
            .HasComment("备注");
        
        builder.Property(t => t.Status)
            .IsRequired()
            .HasDefaultValue(BasicStatus.Nomal)
            .HasComment("状态");

        builder.Property(t => t.CreateUserId)
            .IsRequired();

        builder.Property(t => t.LastUpdateUserId)
            .IsRequired();
    }
}
