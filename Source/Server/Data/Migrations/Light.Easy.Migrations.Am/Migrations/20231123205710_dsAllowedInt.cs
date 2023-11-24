using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Am.Migrations
{
    public partial class dsAllowedInt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "DigitalSignAllowed",
                schema: "am",
                table: "AccountProperties",
                type: "int",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "DigitalSignAllowed",
                schema: "am",
                table: "AccountProperties",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
