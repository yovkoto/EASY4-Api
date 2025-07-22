namespace Light.Easy.Migrations.Shop.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class ExtendOrder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "shop",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderDate",
                schema: "shop",
                table: "Order",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                schema: "shop",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "OrderDate",
                schema: "shop",
                table: "Order");
        }
    }
}
