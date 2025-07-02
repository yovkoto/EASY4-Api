namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class deliveryWithPerson : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AddressId",
                schema: "booking",
                table: "DeliverySite",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Birthday",
                schema: "booking",
                table: "DeliverySite",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Firstname",
                schema: "booking",
                table: "DeliverySite",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SalutationId",
                schema: "booking",
                table: "DeliverySite",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Surname",
                schema: "booking",
                table: "DeliverySite",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddressId",
                schema: "booking",
                table: "DeliverySite");

            migrationBuilder.DropColumn(
                name: "Birthday",
                schema: "booking",
                table: "DeliverySite");

            migrationBuilder.DropColumn(
                name: "Firstname",
                schema: "booking",
                table: "DeliverySite");

            migrationBuilder.DropColumn(
                name: "SalutationId",
                schema: "booking",
                table: "DeliverySite");

            migrationBuilder.DropColumn(
                name: "Surname",
                schema: "booking",
                table: "DeliverySite");
        }
    }
}
