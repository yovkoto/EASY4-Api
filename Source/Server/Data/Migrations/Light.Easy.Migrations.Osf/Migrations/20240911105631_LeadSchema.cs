using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Light.Easy.Migrations.Osf.Migrations
{
    /// <inheritdoc />
    public partial class LeadSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Leads",
                table: "Leads");

            migrationBuilder.RenameTable(
                name: "Leads",
                newName: "Lead",
                newSchema: "osf");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Lead",
                schema: "osf",
                table: "Lead",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Lead",
                schema: "osf",
                table: "Lead");

            migrationBuilder.RenameTable(
                name: "Lead",
                schema: "osf",
                newName: "Leads");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Leads",
                table: "Leads",
                column: "Id");
        }
    }
}
