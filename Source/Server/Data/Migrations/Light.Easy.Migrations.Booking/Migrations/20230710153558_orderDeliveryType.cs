namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class orderDeliveryType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeliveryTypeId",
                schema: "booking",
                table: "Order",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryTypeId",
                schema: "booking",
                table: "Order");
        }
    }
}
