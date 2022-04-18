using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Epm.Migrations
{
    public partial class addUltraCardColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UltraCard",
                schema: "epm",
                table: "ProductHardware",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UltraCard",
                schema: "epm",
                table: "ProductHardware");
        }
    }
}
