namespace Light.Easy.Migrations.Osf.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class contractSummaryChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ContractSummary",
                schema: "osf",
                table: "ContractSummary");

            migrationBuilder.DropColumn(
                name: "OldContractSummaryId",
                schema: "osf",
                table: "ContractSummary");

            migrationBuilder.AlterColumn<string>(
                name: "ArchivedContractSummaryId",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(30)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(30)");

            migrationBuilder.AlterColumn<string>(
                name: "ProcessId",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(30)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(30)");

            migrationBuilder.AddColumn<string>(
                name: "ContractSummaryId",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(30)",
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(260)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VoId",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(8)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ContractSummary",
                schema: "osf",
                table: "ContractSummary",
                column: "ContractSummaryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ContractSummary",
                schema: "osf",
                table: "ContractSummary");

            migrationBuilder.DropColumn(
                name: "ContractSummaryId",
                schema: "osf",
                table: "ContractSummary");

            migrationBuilder.DropColumn(
                name: "FileName",
                schema: "osf",
                table: "ContractSummary");

            migrationBuilder.DropColumn(
                name: "VoId",
                schema: "osf",
                table: "ContractSummary");

            migrationBuilder.AlterColumn<string>(
                name: "ProcessId",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(30)",
                nullable: false,
                defaultValue: string.Empty,
                oldClrType: typeof(string),
                oldType: "varchar(30)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ArchivedContractSummaryId",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(30)",
                nullable: false,
                defaultValue: string.Empty,
                oldClrType: typeof(string),
                oldType: "varchar(30)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OldContractSummaryId",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(30)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ContractSummary",
                schema: "osf",
                table: "ContractSummary",
                columns: new[] { "ProcessId", "ArchivedContractSummaryId" });
        }
    }
}
