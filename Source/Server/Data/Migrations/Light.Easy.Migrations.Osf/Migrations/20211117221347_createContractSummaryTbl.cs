namespace Light.Easy.Migrations.Osf.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class createContractSummaryTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "osf");

            migrationBuilder.CreateTable(
                name: "ContractSummary",
                schema: "osf",
                columns: table => new
                {
                    ProcessId = table.Column<string>(type: "varchar(30)", nullable: false),
                    ArchivedContractSummaryId = table.Column<string>(type: "varchar(30)", nullable: false),
                    OldContractSummaryId = table.Column<string>(type: "varchar(30)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractSummary", x => new { x.ProcessId, x.ArchivedContractSummaryId });
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContractSummary",
                schema: "osf");
        }
    }
}
