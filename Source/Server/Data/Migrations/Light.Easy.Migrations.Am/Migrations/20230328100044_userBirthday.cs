namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class userBirthday : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("396b4775-338e-4cd5-b639-90fe685cf27c"));

            migrationBuilder.AddColumn<DateTime>(
                name: "Birthdate",
                schema: "am",
                table: "User",
                type: "datetime2",
                nullable: true);

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("55da0bc5-d002-41eb-b1a1-6e7759d10714"), "cm", "ContractManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("55da0bc5-d002-41eb-b1a1-6e7759d10714"));

            migrationBuilder.DropColumn(
                name: "Birthdate",
                schema: "am",
                table: "User");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("396b4775-338e-4cd5-b639-90fe685cf27c"), "cm", "ContractManager" });
        }
    }
}
