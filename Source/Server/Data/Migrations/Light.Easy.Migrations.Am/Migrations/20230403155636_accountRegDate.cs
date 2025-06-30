namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class accountRegDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("8d0bf897-1cda-44f9-8b0c-06be6c58c411"));

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationDate",
                schema: "am",
                table: "Account",
                type: "datetime2",
                nullable: true);

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("a0b1e76d-a093-4fc8-bc16-00b988c14d9b"), "cm", "ContractManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("a0b1e76d-a093-4fc8-bc16-00b988c14d9b"));

            migrationBuilder.DropColumn(
                name: "RegistrationDate",
                schema: "am",
                table: "Account");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("8d0bf897-1cda-44f9-8b0c-06be6c58c411"), "cm", "ContractManager" });
        }
    }
}
