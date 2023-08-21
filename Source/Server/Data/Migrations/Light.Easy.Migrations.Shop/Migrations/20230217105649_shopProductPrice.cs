namespace Light.Easy.Migrations.Shop.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class shopProductPrice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Price",
                schema: "shop",
                table: "Product",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                schema: "shop",
                table: "Product");
        }
    }
}
