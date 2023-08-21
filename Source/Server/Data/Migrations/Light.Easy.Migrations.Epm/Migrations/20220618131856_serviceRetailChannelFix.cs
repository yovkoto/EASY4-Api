namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class serviceRetailChannelFix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RetailChannelId",
                schema: "epm",
                table: "Product");

            migrationBuilder.AddColumn<int>(
                name: "RetailChannelId",
                schema: "epm",
                table: "Option",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RetailChannelId",
                schema: "epm",
                table: "Option");

            migrationBuilder.AddColumn<int>(
                name: "RetailChannelId",
                schema: "epm",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
