namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class activeStatusColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ActiveStatus",
                schema: "epm",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "ActiveStatus",
                schema: "epm",
                table: "Option",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "ActiveStatus",
                schema: "epm",
                table: "Hardware",
                type: "int",
                nullable: false,
                defaultValue: 1);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActiveStatus",
                schema: "epm",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "ActiveStatus",
                schema: "epm",
                table: "Option");

            migrationBuilder.DropColumn(
                name: "ActiveStatus",
                schema: "epm",
                table: "Hardware");
        }
    }
}
