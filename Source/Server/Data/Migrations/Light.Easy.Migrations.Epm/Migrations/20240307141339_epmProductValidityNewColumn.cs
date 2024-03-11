using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Epm.Migrations
{
    public partial class epmProductValidityNewColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Validity",
                schema: "epm",
                table: "Product",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Validity",
                schema: "epm",
                table: "Product");
        }
    }
}
