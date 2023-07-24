using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Booking.Migrations
{
    public partial class customerEMail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "booking",
                table: "Customer",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                schema: "booking",
                table: "Customer");
        }
    }
}
