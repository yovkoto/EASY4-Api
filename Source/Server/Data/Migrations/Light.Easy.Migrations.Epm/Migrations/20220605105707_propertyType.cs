namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class propertyType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.RenameTable(
            //    name: "OptionOptionGroup",
            //    newName: "OptionOptionGroup",
            //    newSchema: "epm");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                schema: "epm",
                table: "PropertyType",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                schema: "epm",
                table: "PropertyType");

            // migrationBuilder.RenameTable(
            //    name: "OptionOptionGroup",
            //    schema: "epm",
            //    newName: "OptionOptionGroup");
        }
    }
}
