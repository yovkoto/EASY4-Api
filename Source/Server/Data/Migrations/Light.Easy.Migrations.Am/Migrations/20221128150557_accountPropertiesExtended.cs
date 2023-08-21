namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class accountPropertiesExtended : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Void",
                schema: "am",
                table: "AccountProperties",
                newName: "Id");

            migrationBuilder.AddColumn<string>(
                name: "Creator",
                schema: "am",
                table: "AccountProperties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "am",
                table: "AccountProperties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "State",
                schema: "am",
                table: "AccountProperties",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Creator",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "am",
                table: "AccountProperties",
                newName: "Void");
        }
    }
}
