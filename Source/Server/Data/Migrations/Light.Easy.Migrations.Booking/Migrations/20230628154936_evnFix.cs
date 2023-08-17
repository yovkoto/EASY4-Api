namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class evnFix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BillingType",
                schema: "booking",
                table: "Evn");

            migrationBuilder.DropColumn(
                name: "Iban",
                schema: "booking",
                table: "Evn");

            migrationBuilder.DropColumn(
                name: "Owner",
                schema: "booking",
                table: "Evn");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BillingType",
                schema: "booking",
                table: "Evn",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Iban",
                schema: "booking",
                table: "Evn",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Owner",
                schema: "booking",
                table: "Evn",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
