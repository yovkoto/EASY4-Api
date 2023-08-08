namespace Light.Easy.Migrations.Shop.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class shopOrderAddress : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "shop",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nr",
                schema: "shop",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nre",
                schema: "shop",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "shop",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Void",
                schema: "shop",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Zip",
                schema: "shop",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                schema: "shop",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Nr",
                schema: "shop",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Nre",
                schema: "shop",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "shop",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Void",
                schema: "shop",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Zip",
                schema: "shop",
                table: "Order");
        }
    }
}
