namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class tanAuthEx : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("16bcaf45-b53a-4003-a7a4-52459921f0f9"));

            migrationBuilder.AddColumn<bool>(
                name: "TanAuthExCustomer",
                schema: "am",
                table: "AccountProperties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("75d4b606-6a56-46b8-bae6-8c7ca13daac6"), "cm", "ContractManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("75d4b606-6a56-46b8-bae6-8c7ca13daac6"));

            migrationBuilder.DropColumn(
                name: "TanAuthExCustomer",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("16bcaf45-b53a-4003-a7a4-52459921f0f9"), "cm", "ContractManager" });
        }
    }
}
