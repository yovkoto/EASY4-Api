namespace Light.Easy.Migrations.Osf.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class addContextFieldToCSummaryTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Context",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Context",
                schema: "osf",
                table: "ContractSummary");
        }
    }
}
