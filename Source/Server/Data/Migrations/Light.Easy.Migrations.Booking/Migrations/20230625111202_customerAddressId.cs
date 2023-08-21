namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class customerAddressId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AddressId",
                schema: "booking",
                table: "Customer",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddressId",
                schema: "booking",
                table: "Customer");
        }
    }
}
