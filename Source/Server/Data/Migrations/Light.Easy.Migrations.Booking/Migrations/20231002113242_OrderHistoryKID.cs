using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Light.Easy.Migrations.Booking.Migrations
{
    public partial class OrderHistoryKID : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "KId",
                schema: "booking",
                table: "OrderHistory",
                type: "uniqueidentifier",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KId",
                schema: "booking",
                table: "OrderHistory");
        }
    }
}
