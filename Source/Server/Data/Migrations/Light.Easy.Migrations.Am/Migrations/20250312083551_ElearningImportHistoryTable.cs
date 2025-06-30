using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Light.Easy.Migrations.Am.Migrations
{
    /// <inheritdoc />
    public partial class ElearningImportHistoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Elearning",
                schema: "am",
                table: "Elearning");

            migrationBuilder.RenameTable(
                name: "Elearning",
                schema: "am",
                newName: "ELearning",
                newSchema: "am");

            migrationBuilder.AlterColumn<string>(
                name: "ActivationCode",
                schema: "am",
                table: "ELearning",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ELearning",
                schema: "am",
                table: "ELearning",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ElearningImportHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    RecordCount = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Container = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Data = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElearningImportHistory", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ElearningImportHistory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ELearning",
                schema: "am",
                table: "ELearning");

            migrationBuilder.RenameTable(
                name: "ELearning",
                schema: "am",
                newName: "Elearning",
                newSchema: "am");

            migrationBuilder.AlterColumn<string>(
                name: "ActivationCode",
                schema: "am",
                table: "Elearning",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Elearning",
                schema: "am",
                table: "Elearning",
                column: "Id");
        }
    }
}
