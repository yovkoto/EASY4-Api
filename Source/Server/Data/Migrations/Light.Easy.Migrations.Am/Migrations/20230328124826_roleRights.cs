namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class roleRights : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("55da0bc5-d002-41eb-b1a1-6e7759d10714"));

            migrationBuilder.DropColumn(
                name: "IsAm",
                schema: "am",
                table: "Role");

            migrationBuilder.AddColumn<int>(
                name: "RoleRights",
                schema: "am",
                table: "Role",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("97818c9f-f911-4790-b641-ad5c52050967"), "cm", "ContractManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("97818c9f-f911-4790-b641-ad5c52050967"));

            migrationBuilder.DropColumn(
                name: "RoleRights",
                schema: "am",
                table: "Role");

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
                values: new object[] { new Guid("55da0bc5-d002-41eb-b1a1-6e7759d10714"), "cm", "ContractManager" });
        }
    }
}
