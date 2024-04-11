using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Log.Migrations
{
    public partial class mailTableName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_LogMail",
                schema: "log",
                table: "LogMail");

            migrationBuilder.RenameTable(
                name: "LogMail",
                schema: "log",
                newName: "Mail",
                newSchema: "log");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Mail",
                schema: "log",
                table: "Mail",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Mail",
                schema: "log",
                table: "Mail");

            migrationBuilder.RenameTable(
                name: "Mail",
                schema: "log",
                newName: "LogMail",
                newSchema: "log");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogMail",
                schema: "log",
                table: "LogMail",
                column: "Id");
        }
    }
}
