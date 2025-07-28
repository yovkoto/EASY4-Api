namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class roleIsAm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("7e6a7dbb-6e44-4ed6-b1b1-875e6f8c49cc"));

            migrationBuilder.AddColumn<bool>(
                name: "IsAm",
                schema: "am",
                table: "Role",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("b305cd57-0944-4ca2-9a6e-96af79e53b6a"), "cm", "ContractManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("b305cd57-0944-4ca2-9a6e-96af79e53b6a"));

            migrationBuilder.DropColumn(
                name: "IsAm",
                schema: "am",
                table: "Role");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("7e6a7dbb-6e44-4ed6-b1b1-875e6f8c49cc"), "cm", "ContractManager" });
        }
    }
}
