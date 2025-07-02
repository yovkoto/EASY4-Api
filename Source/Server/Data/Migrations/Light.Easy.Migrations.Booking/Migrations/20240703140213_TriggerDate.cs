using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Light.Easy.Migrations.Booking.Migrations
{
    /// <inheritdoc />
    public partial class TriggerDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "KId",
                schema: "booking",
                table: "DigitalSignArchive",
                newName: "Kid");

            migrationBuilder.AddColumn<DateTime>(
                name: "CallbackDate",
                schema: "booking",
                table: "DigitalSignArchive",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TriggeredDownloadDate",
                schema: "booking",
                table: "DigitalSignArchive",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CallbackDate",
                schema: "booking",
                table: "DigitalSignArchive");

            migrationBuilder.DropColumn(
                name: "TriggeredDownloadDate",
                schema: "booking",
                table: "DigitalSignArchive");

            migrationBuilder.RenameColumn(
                name: "Kid",
                schema: "booking",
                table: "DigitalSignArchive",
                newName: "KId");
        }
    }
}
