using System;
using API.Models.New.Basic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Persistence.Configurations;

public class UnitsConfiguration : IEntityTypeConfiguration<Basic_Unit>
{
    public void Configure(EntityTypeBuilder<Basic_Unit> builder)
    {
        //映射表名
        builder.ToTable("Basic_Unit");
        //配置主键
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
                .ValueGeneratedNever() 
                .IsRequired();

        builder.Property(t => t.Code)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("")
            .HasComment("单位编码");

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(150)
            .HasDefaultValue("")
            .HasComment("单位名称");
        builder.Property(t => t.Remark)
            .IsRequired()
            .HasMaxLength(150)
            .HasDefaultValue("")
            .HasComment("备注");

        builder.Property(t => t.CreateUserId)
            .IsRequired();

        builder.Property(t => t.LastUpdateUserId)
            .IsRequired();
    }
}
