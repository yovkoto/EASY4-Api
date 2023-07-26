namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class limitKeyColumnAndAddIdx : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Key",
                schema: "epm",
                table: "Product",
                type: "varchar(63)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                schema: "epm",
                table: "Option",
                type: "varchar(63)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(40)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                schema: "epm",
                table: "Hardware",
                type: "varchar(63)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "uidx_product_key",
                schema: "epm",
                table: "Product",
                column: "Key",
                unique: true,
                filter: "[Key] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "uidx_option_key",
                schema: "epm",
                table: "Option",
                column: "Key",
                unique: true,
                filter: "[Key] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "uidx_hardware_key",
                schema: "epm",
                table: "Hardware",
                column: "Key",
                unique: true,
                filter: "[Key] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "uidx_product_key",
                schema: "epm",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "uidx_option_key",
                schema: "epm",
                table: "Option");

            migrationBuilder.DropIndex(
                name: "uidx_hardware_key",
                schema: "epm",
                table: "Hardware");

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                schema: "epm",
                table: "Product",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(63)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                schema: "epm",
                table: "Option",
                type: "varchar(40)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(63)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Key",
                schema: "epm",
                table: "Hardware",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(63)",
                oldNullable: true);
        }
    }
}
