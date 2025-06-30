namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class addOptionTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Option",
                schema: "booking",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OptionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PromotionType = table.Column<int>(type: "int", nullable: false),
                    PromotionContext = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: true),
                    BookableProductId = table.Column<int>(type: "int", nullable: true),
                    BookedProductId = table.Column<int>(type: "int", nullable: true),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Option", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Option_BookableProduct_BookableProductId",
                        column: x => x.BookableProductId,
                        principalSchema: "booking",
                        principalTable: "BookableProduct",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Option_BookedProduct_BookedProductId",
                        column: x => x.BookedProductId,
                        principalSchema: "booking",
                        principalTable: "BookedProduct",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Option_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "booking",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Option_BookableProductId",
                schema: "booking",
                table: "Option",
                column: "BookableProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Option_BookedProductId",
                schema: "booking",
                table: "Option",
                column: "BookedProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Option_ProductId",
                schema: "booking",
                table: "Option",
                column: "ProductId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Option",
                schema: "booking");
        }
    }
}
