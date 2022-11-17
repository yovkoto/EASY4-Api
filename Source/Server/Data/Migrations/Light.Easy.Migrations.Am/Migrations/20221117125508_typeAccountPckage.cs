using Light.Easy.Domain.Data.Base;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Am.Migrations
{
    public partial class typeAccountPckage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountBookingPackageType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountBookingPackageType", x => x.Id);
                });

            migrationBuilder.AddColumn<string>(
                name: "UnitySalesId",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(table: "AccountBookingPackageType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "Brand-Paket 1 Freigabe (Vodafone Mobilfunk, otelo, DSL, Kable + TV, Unity)" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountBookingPackageType", columns: new[] { "Id", "Name" }, values: new object[] { 2, "Brand-Pakte 2 Freigabe (Vodafone Mobilfunk, DSL, Kabel + TV, Unity)" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountBookingPackageType", columns: new[] { "Id", "Name" }, values: new object[] { 3, "Brand-Paket 3 Freigabe (DSL, Kabel + TV, Unity)" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountBookingPackageType", columns: new[] { "Id", "Name" }, values: new object[] { 4, "Brand-Paket 4 Freigabe (Vodafone Mobilfunk)" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountBookingPackageType", columns: new[] { "Id", "Name" }, values: new object[] { 5, "Brand-Paket 5 Freigabe (Prepaid)" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountBookingPackageType", columns: new[] { "Id", "Name" }, values: new object[] { 6, "Brand-Paket 6 Freigabe (Auftragsversandhandel bei VVL) " }, schema: "type");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AccountBookingPackageType",
                table: "AccountBookingPackageType");

            migrationBuilder.DropTable(name: "AccountBookingPackageType", schema: "am");

            migrationBuilder.DropColumn(
                name: "NbaAllowed",
                schema: "am",
                table: "VAccountBooking");

            migrationBuilder.DropColumn(
                name: "UnitySalesId",
                schema: "am",
                table: "Account");
        }
    }
}
