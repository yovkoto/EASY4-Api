using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Am.Migrations
{
    public partial class additionalColumnsFromOldAccounts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
               name: "TanAuthDateSet",
               schema: "am",
               table: "AccountProperties",
               type: "datetime2",
               nullable: true
               );

            migrationBuilder.AddColumn<bool>(
               name: "KabelOrderState",
               schema: "am",
               table: "AccountProperties",
               type: "bit",
               nullable: false,
               defaultValue: false);

            migrationBuilder.AddColumn<bool>(
               name: "BookHardwarelistBNTmnpDCS",
               schema: "am",
               table: "AccountProperties",
               type: "bit",
               nullable: false,
               defaultValue: false);

            migrationBuilder.AddColumn<int>(
             name: "FraudCounter",
             schema: "am",
             table: "AccountProperties",
             type: "int",
             nullable: false,
             defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
             name: "BuvLimit",
             schema: "am",
             table: "AccountProperties",
             type: "bit",
             nullable: false,
             defaultValue: false);

            migrationBuilder.AddColumn<bool>(
             name: "FreeTextCMallowed",
             schema: "am",
             table: "AccountProperties",
             type: "bit",
             nullable: false,
             defaultValue: false);

            migrationBuilder.AddColumn<int>(
             name: "RegionId",
             schema: "am",
             table: "AccountProperties",
             type: "int",
             nullable: true
             );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                 name: "TanAuthDateSet",
                 schema: "am",
                 table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "KabelOrderState",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "BookHardwarelistBNTmnpDCS",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "FraudCounter",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "BuvLimit",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "FreeTextCMallowed",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropColumn(
                name: "RegionId",
                schema: "am",
                table: "AccountProperties");
        }
    }
}
