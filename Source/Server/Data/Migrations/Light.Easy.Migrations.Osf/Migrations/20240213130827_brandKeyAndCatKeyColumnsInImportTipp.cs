using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Osf.Migrations
{
    public partial class brandKeyAndCatKeyColumnsInImportTipp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BrandKey",
                schema: "osf",
                table: "ImportTipp",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CatKey",
                schema: "osf",
                table: "ImportTipp",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BrandKey",
                schema: "osf",
                table: "ImportTipp");

            migrationBuilder.DropColumn(
                name: "CatKey",
                schema: "osf",
                table: "ImportTipp");
        }
    }
}
