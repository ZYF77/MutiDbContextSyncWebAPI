using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Data.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Basic_Material",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "", comment: "物料编码"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, defaultValue: "", comment: "物料名称"),
                    Specs = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, defaultValue: "", comment: "物料规格"),
                    Model = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, defaultValue: "", comment: "物料型号"),
                    MinPackage = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false, defaultValue: 0m, comment: "物料单位"),
                    MaterialTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "物料类型"),
                    UnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "物料单位"),
                    LegacyId = table.Column<long>(type: "bigint", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, defaultValue: "", comment: "备注"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getutcdate()"),
                    LastUpdateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Basic_Material", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Basic_MaterialType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "", comment: "物料类型编码"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, defaultValue: "", comment: "物料类型名称"),
                    LegacyId = table.Column<long>(type: "bigint", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, defaultValue: "", comment: "备注"),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "状态"),
                    CreateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getutcdate()"),
                    LastUpdateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Basic_MaterialType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Basic_Unit",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "", comment: "单位编码"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, defaultValue: "", comment: "单位名称"),
                    LegacyId = table.Column<long>(type: "bigint", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, defaultValue: "", comment: "备注"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getutcdate()"),
                    LastUpdateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Basic_Unit", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Basic_Material");

            migrationBuilder.DropTable(
                name: "Basic_MaterialType");

            migrationBuilder.DropTable(
                name: "Basic_Unit");
        }
    }
}
