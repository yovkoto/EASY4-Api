namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class AddedNewDatePropToPortalAccess : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("aad5acf4-1395-464c-8a3b-e6a08373ca2b"));

            migrationBuilder.RenameColumn(
                name: "To",
                schema: "am",
                table: "PortalAccessRules",
                newName: "HourTo");

            migrationBuilder.RenameColumn(
                name: "From",
                schema: "am",
                table: "PortalAccessRules",
                newName: "HourFrom");

            migrationBuilder.RenameColumn(
                name: "Date",
                schema: "am",
                table: "PortalAccessRules",
                newName: "DateTo");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateFrom",
                schema: "am",
                table: "PortalAccessRules",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("93105540-1c62-492e-93fc-bc123784072a"), "cm", "ContractManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("93105540-1c62-492e-93fc-bc123784072a"));

            migrationBuilder.DropColumn(
                name: "DateFrom",
                schema: "am",
                table: "PortalAccessRules");

            migrationBuilder.RenameColumn(
                name: "HourTo",
                schema: "am",
                table: "PortalAccessRules",
                newName: "To");

            migrationBuilder.RenameColumn(
                name: "HourFrom",
                schema: "am",
                table: "PortalAccessRules",
                newName: "From");

            migrationBuilder.RenameColumn(
                name: "DateTo",
                schema: "am",
                table: "PortalAccessRules",
                newName: "Date");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("aad5acf4-1395-464c-8a3b-e6a08373ca2b"), "cm", "ContractManager" });
        }
    }
}
