namespace Light.Easy.Migrations.Booking.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class processParentId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ParentId",
                schema: "booking",
                table: "Process",
                type: "uniqueidentifier",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParentId",
                schema: "booking",
                table: "Process");
        }
    }
}
