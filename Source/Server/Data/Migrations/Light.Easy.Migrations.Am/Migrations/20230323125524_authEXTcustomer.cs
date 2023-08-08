namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class authEXTcustomer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TanAuthExtCustomer",
                schema: "am",
                table: "AccountProperties");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "TanAuthExtCustomer",
                schema: "am",
                table: "AccountProperties",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
