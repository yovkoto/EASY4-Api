namespace Light.Easy.Migrations.Log.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class LogJournalCreateDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                schema: "log",
                table: "Journal",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Created",
                schema: "log",
                table: "Journal");
        }
    }
}
