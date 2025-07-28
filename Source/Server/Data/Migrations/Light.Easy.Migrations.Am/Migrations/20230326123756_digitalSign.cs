namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class digitalSign : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("2790775b-7cac-4b74-a199-f28288f4084e"));

            migrationBuilder.AddColumn<bool>(
                name: "DigitalSignAllowed",
                schema: "am",
                table: "AccountProperties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("6ad51fca-8bd9-40e1-80f6-e5e6a0c9a7fb"), "cm", "ContractManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("6ad51fca-8bd9-40e1-80f6-e5e6a0c9a7fb"));

            migrationBuilder.DropColumn(
                name: "DigitalSignAllowed",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("2790775b-7cac-4b74-a199-f28288f4084e"), "cm", "ContractManager" });
        }
    }
}
