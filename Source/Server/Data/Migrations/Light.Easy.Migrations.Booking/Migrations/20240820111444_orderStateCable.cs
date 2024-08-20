using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Light.Easy.Migrations.Booking.Migrations
{
    /// <inheritdoc />
    public partial class orderStateCable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrderStateCable",
                schema: "booking",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Stack = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BackendCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MappingLayer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MHVFrontendLabel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VFEasyFrontendLabel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Konditionenliste = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderStateCable", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderStateCable",
                schema: "booking");
        }
    }
}
