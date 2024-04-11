using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Osf.Migrations
{
    public partial class importTariffProductFamilyNamesColumnAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductFamilyName",
                schema: "osf",
                table: "ImportTipp",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductFamilyName",
                schema: "osf",
                table: "ImportTipp");
        }
    }
}
