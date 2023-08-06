namespace Light.Easy.Migrations.Am.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class comment_changedby_columns_acccountproperties : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("c78b2551-d281-445f-bb02-5071327d8cd9"));

            // migrationBuilder.AddColumn<bool>(
            //    name: "BookVfBusinessBrand",
            //    schema: "am",
            //    table: "AccountProperties",
            //    type: "bit",
            //    nullable: false,
            //    defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUsername",
                schema: "am",
                table: "AccountProperties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                schema: "am",
                table: "AccountProperties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("63466f59-2396-48f9-b9af-7da064cac051"), "cm", "ContractManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("63466f59-2396-48f9-b9af-7da064cac051"));

            // migrationBuilder.DropColumn(
            //    name: "BookVfBusinessBrand",
            //    schema: "am",
            //    table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "ChangedByUsername",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "Comment",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("c78b2551-d281-445f-bb02-5071327d8cd9"), "cm", "ContractManager" });
        }
    }
}
