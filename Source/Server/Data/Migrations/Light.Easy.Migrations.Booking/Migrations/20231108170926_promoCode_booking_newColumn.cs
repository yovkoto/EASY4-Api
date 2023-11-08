using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Booking.Migrations
{
    public partial class promoCode_booking_newColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PromoCode",
                schema: "booking",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PromoCode",
                schema: "booking",
                table: "Order");
        }
    }
}
