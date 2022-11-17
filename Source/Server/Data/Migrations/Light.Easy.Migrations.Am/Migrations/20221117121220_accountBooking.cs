using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Am.Migrations
{
    public partial class accountBooking : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SfForm",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SfType",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AccountBookingPackage",
                schema: "am",
                columns: table => new
                {
                    Type = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Form = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountBookingPackage", x => new { x.Type, x.Form, x.PackageId });
                });

            string sql =
@"CREATE VIEW am.VAccountBooking AS 
SELECT * FROM am.Account";

            migrationBuilder.Sql(sql);

            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "D ", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "EU", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "EX", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "F ", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "GV", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "HK", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "I ", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "LD", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "NE", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "PH", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "RF", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "W ", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "PW", "D ", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "PW", "GV", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "PW", "LD", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DL", "ST", 1 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "PB", 2 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "PW", "PB", 2 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "MO", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "DC", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "EV", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "G1", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "G2", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "G3", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "G4", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "G6", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "G8", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "GT", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "H1", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "MD", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "RA", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SA", "SF", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "MO", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "DC", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "EV", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "G0", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "G1", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "G2", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "G3", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "G4", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "G6", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "G8", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "GT", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "H1", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "MD", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "RA", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "SF", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "MM", "Z ", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "CO", "SA", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "CO", "CM", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "CO", "EV", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "CO", "HW", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "PV", "DS", 3 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "SR", "Z ", 4 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "PW", "LW", 4 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "D ", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "EU", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "EX", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "F ", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "GV", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "HK", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "I ", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "NE", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "PH", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "RF", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "W ", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "PW", "D ", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "PW", "GV", 5 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "D ", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "EU", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "EX", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "F ", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "GV", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "HK", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "I ", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "NE", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "PB", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "PH", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "RF", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "DS", "W ", 6 }, schema: "am");
            migrationBuilder.InsertData(table: "AccountBookingPackage", columns: new[] { "Type", "Form", "PackageId" }, values: new object[] { "PW", "PB", 6 }, schema: "am");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountBookingPackage",
                schema: "am");

            migrationBuilder.DropColumn(
                name: "SfForm",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "SfType",
                schema: "am",
                table: "Account");

            string sql = @"DROP VIEW am.VAccountBooking";
            migrationBuilder.Sql(sql);
        }
    }
}
