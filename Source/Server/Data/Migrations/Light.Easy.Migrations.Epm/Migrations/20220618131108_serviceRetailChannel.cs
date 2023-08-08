namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class serviceRetailChannel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Key",
                schema: "epm",
                table: "ProductCategory");

            migrationBuilder.AddColumn<int>(
                name: "RetailChannelId",
                schema: "epm",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RetailChannelId",
                schema: "epm",
                table: "Product");

            migrationBuilder.AddColumn<string>(
                name: "Key",
                schema: "epm",
                table: "ProductCategory",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
