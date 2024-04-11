namespace Light.Easy.Migrations.Shop.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class shopOrderText : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderDate",
                schema: "shop",
                table: "Order");

            migrationBuilder.AddColumn<string>(
                name: "Text",
                schema: "shop",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Text",
                schema: "shop",
                table: "Order");

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderDate",
                schema: "shop",
                table: "Order",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
