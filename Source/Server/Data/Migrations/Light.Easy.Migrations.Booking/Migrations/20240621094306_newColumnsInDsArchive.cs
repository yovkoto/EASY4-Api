using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Light.Easy.Migrations.Booking.Migrations
{
    /// <inheritdoc />
    public partial class newColumnsInDsArchive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SessionId",
                schema: "booking",
                table: "DigitalSignArchive",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Downloaded",
                schema: "booking",
                table: "DigitalSignArchive",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Downloaded",
                schema: "booking",
                table: "DigitalSignArchive");

            migrationBuilder.AlterColumn<Guid>(
                name: "SessionId",
                schema: "booking",
                table: "DigitalSignArchive",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
