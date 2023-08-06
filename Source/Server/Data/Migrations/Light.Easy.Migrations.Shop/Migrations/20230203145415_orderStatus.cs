namespace Light.Easy.Migrations.Shop.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class orderStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(table: "OrderStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 0, "Wird bearbeitet" }, schema: "type");
            migrationBuilder.InsertData(table: "OrderStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "Storniert" }, schema: "type");
            migrationBuilder.InsertData(table: "OrderStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 2, "Verschickt" }, schema: "type");
            migrationBuilder.InsertData(table: "OrderStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 3, "Geändert" }, schema: "type");
            migrationBuilder.InsertData(table: "OrderStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 4, "k.a." }, schema: "type");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
