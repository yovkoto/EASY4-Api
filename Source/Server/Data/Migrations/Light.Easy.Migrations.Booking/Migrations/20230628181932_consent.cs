namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class consent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Consent",
                schema: "booking",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Advertising = table.Column<bool>(type: "bit", nullable: true),
                    SahreData = table.Column<bool>(type: "bit", nullable: true),
                    ContractTerms = table.Column<bool>(type: "bit", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consent_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "booking",
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Consent_CustomerId",
                schema: "booking",
                table: "Consent",
                column: "CustomerId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consent",
                schema: "booking");
        }
    }
}
