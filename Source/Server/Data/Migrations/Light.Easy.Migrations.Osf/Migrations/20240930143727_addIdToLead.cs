using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Light.Easy.Migrations.Osf.Migrations
{
    /// <inheritdoc />
    public partial class addIdToLead : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                schema: "osf",
                table: "Lead",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "RequestId",
                schema: "osf",
                table: "Lead",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestId",
                schema: "osf",
                table: "Lead");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                schema: "osf",
                table: "Lead",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");
        }
    }
}
