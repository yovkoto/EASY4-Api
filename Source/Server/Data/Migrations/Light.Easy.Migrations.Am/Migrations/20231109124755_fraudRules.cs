using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Am.Migrations
{
    public partial class fraudRules : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FraudRules",
                schema: "am",
                table: "AccountProperties",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FraudRules",
                schema: "am",
                table: "AccountProperties");
        }
    }
}
