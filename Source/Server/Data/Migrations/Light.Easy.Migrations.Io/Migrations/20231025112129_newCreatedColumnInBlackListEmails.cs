using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Light.Easy.Migrations.Io.Migrations
{
    public partial class newCreatedColumnInBlackListEmails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                schema: "io",
                table: "EmailBlackList",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Created",
                schema: "io",
                table: "EmailBlackList");
        }
    }
}
