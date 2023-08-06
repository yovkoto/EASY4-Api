namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class seedBrandTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OptionExclude_Option_OptionId",
                schema: "epm",
                table: "OptionExclude");

            migrationBuilder.DropColumn(
                name: "demo_field",
                schema: "epm",
                table: "Product");

            migrationBuilder.AddColumn<int>(
                name: "CreditDebitType",
                schema: "epm",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_OptionExclude_Option_OptionId",
                schema: "epm",
                table: "OptionExclude",
                column: "OptionId",
                principalSchema: "epm",
                principalTable: "Option",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);


            migrationBuilder.InsertData(table: "Brand", columns: new[] { "Id", "Name", "Key" }, values: new object[] { 1, "Vodafone", "vf" }, schema: "epm");
            migrationBuilder.InsertData(table: "Brand", columns: new[] { "Id", "Name", "Key" }, values: new object[] { 2, "otelo", "otelo" }, schema: "epm");
            migrationBuilder.InsertData(table: "Brand", columns: new[] { "Id", "Name", "Key" }, values: new object[] { 3, "Kabel Deutschland", "cabel" }, schema: "epm");
            migrationBuilder.InsertData(table: "Brand", columns: new[] { "Id", "Name", "Key" }, values: new object[] { 4, "DSL", "dsl" }, schema: "epm");
            migrationBuilder.InsertData(table: "Brand", columns: new[] { "Id", "Name", "Key" }, values: new object[] { 5, "Unity media", "unity" }, schema: "epm");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OptionExclude_Option_OptionId",
                schema: "epm",
                table: "OptionExclude");

            migrationBuilder.DropColumn(
                name: "CreditDebitType",
                schema: "epm",
                table: "Product");

            migrationBuilder.AddColumn<string>(
                name: "demo_field",
                schema: "epm",
                table: "Product",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OptionExclude_Option_OptionId",
                schema: "epm",
                table: "OptionExclude",
                column: "OptionId",
                principalSchema: "epm",
                principalTable: "Option",
                principalColumn: "Id");
        }
    }
}
