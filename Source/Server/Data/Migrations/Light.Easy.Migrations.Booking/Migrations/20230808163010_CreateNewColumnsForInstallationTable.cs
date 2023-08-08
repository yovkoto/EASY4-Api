using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Booking.Migrations
{
    public partial class CreateNewColumnsForInstallationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApartmentLocation",
                schema: "booking",
                table: "InstallationSite",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Details",
                schema: "booking",
                table: "InstallationSite",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntranceLocation",
                schema: "booking",
                table: "InstallationSite",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Floor",
                schema: "booking",
                table: "InstallationSite",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HomeLocation",
                schema: "booking",
                table: "InstallationSite",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HomePosition",
                schema: "booking",
                table: "InstallationSite",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HomeType",
                schema: "booking",
                table: "InstallationSite",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApartmentLocation",
                schema: "booking",
                table: "InstallationSite");

            migrationBuilder.DropColumn(
                name: "Details",
                schema: "booking",
                table: "InstallationSite");

            migrationBuilder.DropColumn(
                name: "EntranceLocation",
                schema: "booking",
                table: "InstallationSite");

            migrationBuilder.DropColumn(
                name: "Floor",
                schema: "booking",
                table: "InstallationSite");

            migrationBuilder.DropColumn(
                name: "HomeLocation",
                schema: "booking",
                table: "InstallationSite");

            migrationBuilder.DropColumn(
                name: "HomePosition",
                schema: "booking",
                table: "InstallationSite");

            migrationBuilder.DropColumn(
                name: "HomeType",
                schema: "booking",
                table: "InstallationSite");
        }
    }
}
