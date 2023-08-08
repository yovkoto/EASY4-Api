namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class addBookableConditionTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BookableCondition",
                schema: "booking",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    RequiresContractRenewal = table.Column<bool>(type: "bit", nullable: false),
                    IncludesHardware = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookableCondition", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookableCondition_BookableProduct_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "booking",
                        principalTable: "BookableProduct",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookableCondition_ProductId",
                schema: "booking",
                table: "BookableCondition",
                column: "ProductId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookableCondition",
                schema: "booking");
        }
    }
}
