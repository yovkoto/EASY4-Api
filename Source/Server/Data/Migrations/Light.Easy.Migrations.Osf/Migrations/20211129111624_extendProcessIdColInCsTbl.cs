namespace Light.Easy.Migrations.Osf.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class extendProcessIdColInCsTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ProcessId",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(36)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(30)",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ProcessId",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(30)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(36)",
                oldNullable: true);
        }
    }
}
