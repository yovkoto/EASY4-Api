using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Epm.Migrations
{
    public partial class compareFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CombineKeys",
                schema: "epm",
                table: "ProductHardware",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VvlHardware",
                schema: "epm",
                table: "ProductFamily",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BrandId",
                schema: "epm",
                table: "OptionFamily",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CombineKeys",
                schema: "epm",
                table: "ProductHardware");

            migrationBuilder.DropColumn(
                name: "VvlHardware",
                schema: "epm",
                table: "ProductFamily");

            migrationBuilder.DropColumn(
                name: "BrandId",
                schema: "epm",
                table: "OptionFamily");
        }
    }
}
