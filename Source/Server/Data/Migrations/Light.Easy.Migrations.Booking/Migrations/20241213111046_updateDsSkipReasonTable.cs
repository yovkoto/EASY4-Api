using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Light.Easy.Migrations.Booking.Migrations
{
    /// <inheritdoc />
    public partial class updateDsSkipReasonTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Void",
                schema: "booking",
                table: "DigitalSignSkipReason",
                newName: "Username");

            migrationBuilder.AddColumn<string>(
                name: "Brand",
                schema: "booking",
                table: "DigitalSignSkipReason",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                schema: "booking",
                table: "DigitalSignSkipReason",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Brand",
                schema: "booking",
                table: "DigitalSignSkipReason");

            migrationBuilder.DropColumn(
                name: "Created",
                schema: "booking",
                table: "DigitalSignSkipReason");

            migrationBuilder.RenameColumn(
                name: "Username",
                schema: "booking",
                table: "DigitalSignSkipReason",
                newName: "Void");
        }
    }
}
