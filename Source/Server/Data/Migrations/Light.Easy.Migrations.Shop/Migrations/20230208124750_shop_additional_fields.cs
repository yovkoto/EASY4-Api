namespace Light.Easy.Migrations.Shop.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class shop_additional_fields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArticleId",
                schema: "shop",
                table: "Product",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Available",
                schema: "shop",
                table: "Product",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Bookable",
                schema: "shop",
                table: "Product",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                schema: "shop",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CreditDebitId",
                schema: "shop",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "shop",
                table: "Product",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TotalPrice",
                schema: "shop",
                table: "OrderProduct",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "VoidDelivery",
                schema: "shop",
                table: "Order",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArticleId",
                schema: "shop",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "Available",
                schema: "shop",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "Bookable",
                schema: "shop",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                schema: "shop",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "CreditDebitId",
                schema: "shop",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "shop",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "TotalPrice",
                schema: "shop",
                table: "OrderProduct");

            migrationBuilder.DropColumn(
                name: "VoidDelivery",
                schema: "shop",
                table: "Order");
        }
    }
}
