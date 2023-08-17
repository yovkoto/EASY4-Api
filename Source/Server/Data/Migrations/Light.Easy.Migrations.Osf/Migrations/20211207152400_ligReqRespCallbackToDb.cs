namespace Light.Easy.Migrations.Osf.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class ligReqRespCallbackToDb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Callback",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Request",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Response",
                schema: "osf",
                table: "ContractSummary",
                type: "varchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Callback",
                schema: "osf",
                table: "ContractSummary");

            migrationBuilder.DropColumn(
                name: "Request",
                schema: "osf",
                table: "ContractSummary");

            migrationBuilder.DropColumn(
                name: "Response",
                schema: "osf",
                table: "ContractSummary");
        }
    }
}
