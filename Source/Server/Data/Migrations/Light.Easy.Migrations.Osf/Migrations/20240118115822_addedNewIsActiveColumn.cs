using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Osf.Migrations
{
    public partial class addedNewIsActiveColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "osf",
                table: "ImportVVL",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "osf",
                table: "ImportVVL");
        }
    }
}
