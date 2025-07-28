namespace Light.Easy.Migrations.Io.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class baseChanged : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActiveStatus",
                schema: "io",
                table: "UctDialer");

            migrationBuilder.DropColumn(
                name: "Key",
                schema: "io",
                table: "UctDialer");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "io",
                table: "UctDialer");

            migrationBuilder.AddColumn<DateTime>(
                name: "Changed",
                schema: "io",
                table: "UctDialer",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Changed",
                schema: "io",
                table: "UctDialer");

            migrationBuilder.AddColumn<int>(
                name: "ActiveStatus",
                table: "UctDialer",
                schema: "io",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Key",
                schema: "io",
                table: "UctDialer",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "io",
                table: "UctDialer",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
