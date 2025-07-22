using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Light.Easy.Migrations.Osf.Migrations
{
    public partial class importTipps : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ImportTipp",
                schema: "osf",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CellCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductFamilyIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransActionType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Beschreibung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TariffOption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SOC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ebene = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Hinweis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportTipp", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImportTipp",
                schema: "osf");
        }
    }
}
