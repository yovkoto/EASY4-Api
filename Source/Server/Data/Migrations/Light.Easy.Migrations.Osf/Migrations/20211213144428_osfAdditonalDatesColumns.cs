namespace Light.Easy.Migrations.Osf.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class osfAdditonalDatesColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ArhivedDate",
                schema: "osf",
                table: "ContractSummary",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CallbackDate",
                schema: "osf",
                table: "ContractSummary",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArhivedDate",
                schema: "osf",
                table: "ContractSummary");

            migrationBuilder.DropColumn(
                name: "CallbackDate",
                schema: "osf",
                table: "ContractSummary");
        }
    }
}
