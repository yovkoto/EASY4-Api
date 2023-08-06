namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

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
@"alter view am.[VAccountBooking] as 
select 
	tt.Void,
	cast(tt.bookvodafone as bit) as bookvodafone,
	cast(tt.bookotelo as bit) as bookotelo,
	cast(tt.nbaallowed as bit) as nbaallowed,
	cast(tt.bookcable as bit) as bookcable,
	cast(tt.bookdsl as bit) as bookdsl,
	cast(tt.bookunity as bit) as bookunity,
	cast(tt.bookcallya as bit) as bookcallya,
	cast(tt.BookVodafoneHardware as bit) as BookVodafoneHardware
from 
(
	select 
		t.Void,
		case 
			when t.p1 = 1 then 1 
			else 0
		end as bookotelo,
		case 
			when t.p1 = 1 or t.p2 = 1 or t.p4 = 1 then 1 
			else 0
		end as bookvodafone,
		case 
			when t.p1 = 1 or t.p2 = 1 or t.p4 = 1 then 1 
			else 0
		end as nbaallowed,
		case 
			when (t.p1 = 1 or t.p2 = 1 or t.p3 = 1) and isnull(t.fnVoid, '') <> '' then 1 
			else 0 
		end as bookdsl,
		case 
			when (t.p1 = 1 or t.p2 = 1 or t.p3 = 1) and isnull(t.VPKN, '') <> '' then 1 
			else 0 
		end as bookcable,
		case 
			when (t.p1 = 1 or t.p2 = 1 or t.p3 = 1) and isnull(t.UnitySalesId, '') <> '' then 1 
			else 0 
		end as bookunity,
		t.p5 as bookcallya,
		t.p6 as BookVodafoneHardware
	from 
	(
	select 
		a.Void	,
		a.VPKN,
		a.fnVoid,
		a.UnitySalesId,
		case when p1.form is null then 0 else 1 end as p1,
		case when p2.form is null then 0 else 1 end as p2,
		case when p3.form is null then 0 else 1 end as p3,
		case when p4.form is null then 0 else 1 end as p4,
		case when p5.form is null then 0 else 1 end as p5,
		case when p6.form is null then 0 else 1 end as p6
	from am.account a 
	-- Brand - Paket 1 Freigabe(Vodafone Mobilfunk, otelo, DSL, Kable + TV, Unity)
	left outer join am.AccountBookingPackage p1 on p1.form = a.SfForm and p1.[type] = a.SfType and p1.packageid = 1
	-- Brand - Pakte 2 Freigabe(Vodafone Mobilfunk, DSL, Kabel + TV, Unity)
	left outer join am.AccountBookingPackage p2 on p2.form = a.SfForm and p2.[type] = a.SfType and p2.packageid = 2
	-- Brand - Paket 3 Freigabe(DSL, Kabel + TV, Unity)
	left outer join am.AccountBookingPackage p3 on p3.form = a.SfForm and p3.[type] = a.SfType and p3.packageid = 3
	-- Brand - Paket 4 Freigabe(Vodafone Mobilfunk)
	left outer join am.AccountBookingPackage p4 on p4.form = a.SfForm and p4.[type] = a.SfType and p4.packageid = 4
	-- Brand - Paket 5 Freigabe(Prepaid)
	left outer join am.AccountBookingPackage p5 on p5.form = a.SfForm and p5.[type] = a.SfType and p5.packageid = 5
	-- Brand - Paket 6 Freigabe(Auftragsversandhandel bei VVL)
	left outer join am.AccountBookingPackage p6 on p6.form = a.SfForm and p6.[type] = a.SfType and p6.packageid = 6
	) as t
) as tt ";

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
