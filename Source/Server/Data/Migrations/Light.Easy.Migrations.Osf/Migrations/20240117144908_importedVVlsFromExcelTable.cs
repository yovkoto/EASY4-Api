using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Light.Easy.Migrations.Osf.Migrations
{
    public partial class importedVVlsFromExcelTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ImportVVL",
                schema: "osf",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cellcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TariffOption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RabattSOC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SOCTwo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TippText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MtId = table.Column<int>(type: "int", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportVVL", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImportVVL",
                schema: "osf");
        }
    }
}
