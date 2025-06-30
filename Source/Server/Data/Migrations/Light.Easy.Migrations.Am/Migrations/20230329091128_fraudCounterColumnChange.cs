namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class fraudCounterColumnChange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("97818c9f-f911-4790-b641-ad5c52050967"));

            migrationBuilder.AlterColumn<int>(
                name: "FraudCounter",
                schema: "am",
                table: "AccountProperties",
                type: "int",
                nullable: false,
                oldClrType: typeof(bool),
                defaultValue: 0,
                oldType: "bit");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("8d0bf897-1cda-44f9-8b0c-06be6c58c411"), "cm", "ContractManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("8d0bf897-1cda-44f9-8b0c-06be6c58c411"));

            migrationBuilder.AlterColumn<bool>(
                name: "FraudCounter",
                schema: "am",
                table: "AccountProperties",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("97818c9f-f911-4790-b641-ad5c52050967"), "cm", "ContractManager" });
        }
    }
}
