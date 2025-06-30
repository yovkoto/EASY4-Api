using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Light.Easy.Migrations.Log.Migrations
{
    public partial class monitoringTablesCreated : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "type");

            migrationBuilder.AddColumn<Guid>(
                name: "KId",
                schema: "log",
                table: "WebRequest",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MonitoringStatusType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitoringStatusType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MonitoringType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitoringType", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "type",
                table: "MonitoringStatusType",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Ok" },
                    { 2, "Warning" },
                    { 4, "Error" },
                    { 8, "Info" },
                    { 16, "Json" }
                });

            migrationBuilder.InsertData(
                schema: "type",
                table: "MonitoringType",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Info" },
                    { 2, "Status" },
                    { 3, "Login" },
                    { 4, "Booking" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MonitoringStatusType",
                schema: "type");

            migrationBuilder.DropTable(
                name: "MonitoringType",
                schema: "type");

            migrationBuilder.DropColumn(
                name: "KId",
                schema: "log",
                table: "WebRequest");
        }
    }
}
