namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class accountControllerId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NlDesc",
                schema: "am",
                table: "Account",
                newName: "ControllerId");

            migrationBuilder.AddColumn<bool>(
                name: "BookBusiness",
                schema: "am",
                table: "AccountProperties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "BookManualDate",
                schema: "am",
                table: "AccountProperties",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "NbaAllowed",
                schema: "am",
                table: "AccountProperties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "VfVvlHardware",
                schema: "am",
                table: "AccountProperties",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookBusiness",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "BookManualDate",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "NbaAllowed",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "VfVvlHardware",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.RenameColumn(
                name: "ControllerId",
                schema: "am",
                table: "Account",
                newName: "NlDesc");
        }
    }
}
