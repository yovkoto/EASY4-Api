namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class bookUnityField : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("f830b9aa-e0df-4917-8c18-213681a34e68"));

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("1f5319ef-74b5-4986-883f-0b7d8ebe6e52"), "cm", "ContractManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("1f5319ef-74b5-4986-883f-0b7d8ebe6e52"));

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("f830b9aa-e0df-4917-8c18-213681a34e68"), "cm", "ContractManager" });
        }
    }
}
