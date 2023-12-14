using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Booking.Migrations
{
    public partial class csFieldsInProcess : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CsConfirmId",
                schema: "booking",
                table: "Process",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CsInitiateId",
                schema: "booking",
                table: "Process",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CsConfirmId",
                schema: "booking",
                table: "Process");

            migrationBuilder.DropColumn(
                name: "CsInitiateId",
                schema: "booking",
                table: "Process");
        }
    }
}
