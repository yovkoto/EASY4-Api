namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class BookVfBusinessBrand : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("a0b1e76d-a093-4fc8-bc16-00b988c14d9b"));

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("c78b2551-d281-445f-bb02-5071327d8cd9"), "cm", "ContractManager" });

            migrationBuilder.AddColumn<bool>(
                name: "BookVfBusinessBrand",
                schema: "am",
                table: "AccountProperties",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("c78b2551-d281-445f-bb02-5071327d8cd9"));

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("a0b1e76d-a093-4fc8-bc16-00b988c14d9b"), "cm", "ContractManager" });

            migrationBuilder.DropColumn(
             name: "BookVfBusinessBrand",
             schema: "am",
             table: "AccountProperties");
        }
    }
}
