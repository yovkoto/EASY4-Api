using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Epm.Migrations
{
    public partial class productSortFocus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SortFocus",
                schema: "epm",
                table: "Product",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SortFocus",
                schema: "epm",
                table: "Product");
        }
    }
}
