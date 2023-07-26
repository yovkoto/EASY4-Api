namespace Light.Easy.Migrations.Am.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class managerId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ManagerId",
                schema: "am",
                table: "User",
                type: "uniqueidentifier",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManagerId",
                schema: "am",
                table: "User");
        }
    }
}
