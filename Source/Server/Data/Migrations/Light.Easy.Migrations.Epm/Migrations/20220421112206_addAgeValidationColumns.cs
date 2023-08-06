namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class addAgeValidationColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Key",
                schema: "epm",
                table: "ProductCategory",
                type: "nvarchar(max)",
                nullable: true);

            // migrationBuilder.AddColumn<int>(
            //    name: "ActivationTypeId",
            //    schema: "epm",
            //    table: "Product",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "AgeValidation",
                schema: "epm",
                table: "Product",
                type: "varchar(40)",
                nullable: true);

            // migrationBuilder.AddColumn<int>(
            //    name: "CustomerTypeId",
            //    schema: "epm",
            //    table: "Product",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            // migrationBuilder.RenameColumn(
            //    name: "MonthlyFee",
            //    schema: "epm",
            //    table: "Product",
            //    newName: "monthlyFee");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Key",
                schema: "epm",
                table: "ProductCategory");

            // migrationBuilder.DropColumn(
            //    name: "ActivationTypeId",
            //    schema: "epm",
            //    table: "Product");

            migrationBuilder.DropColumn(
                name: "AgeValidation",
                schema: "epm",
                table: "Product");

            // migrationBuilder.DropColumn(
            //    name: "CustomerTypeId",
            //    schema: "epm",
            //    table: "Product");

            // migrationBuilder.DropColumn(
            //    name: "MonthlyFee",
            //    schema: "epm",
            //    table: "Product");
        }
    }
}
