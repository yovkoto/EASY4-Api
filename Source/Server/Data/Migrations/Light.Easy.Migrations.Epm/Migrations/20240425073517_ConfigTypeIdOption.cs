using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Epm.Migrations
{
    public partial class ConfigTypeIdOption : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConfigType",
                schema: "epm",
                table: "ProductHardware",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ConfigTypeId",
                schema: "epm",
                table: "ProductHardware",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ConfigType",
                schema: "epm",
                table: "OptionMap",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ConfigTypeId",
                schema: "epm",
                table: "OptionMap",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConfigType",
                schema: "epm",
                table: "ProductHardware");

            migrationBuilder.DropColumn(
                name: "ConfigTypeId",
                schema: "epm",
                table: "ProductHardware");

            migrationBuilder.DropColumn(
                name: "ConfigType",
                schema: "epm",
                table: "OptionMap");

            migrationBuilder.DropColumn(
                name: "ConfigTypeId",
                schema: "epm",
                table: "OptionMap");
        }
    }
}
