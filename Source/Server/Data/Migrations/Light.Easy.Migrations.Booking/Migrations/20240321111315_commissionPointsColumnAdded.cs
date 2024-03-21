using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Booking.Migrations
{
    public partial class commissionPointsColumnAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CommissionPoints",
                schema: "booking",
                table: "Order",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommissionPoints",
                schema: "booking",
                table: "Order");
        }
    }
}
