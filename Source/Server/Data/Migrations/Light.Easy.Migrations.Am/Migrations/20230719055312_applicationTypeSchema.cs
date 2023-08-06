namespace Light.Easy.Migrations.Am.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class applicationTypeSchema : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "ApplicationType",
                schema: "am",
                newName: "ApplicationType",
                newSchema: "type");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "ApplicationType",
                schema: "type",
                newName: "ApplicationType",
                newSchema: "am");
        }
    }
}
