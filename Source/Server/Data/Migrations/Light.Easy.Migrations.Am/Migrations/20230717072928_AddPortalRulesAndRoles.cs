namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class AddPortalRulesAndRoles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("29176f09-0dc8-4731-bac7-0736b232bd06"));

            migrationBuilder.RenameColumn(
                name: "Void",
                schema: "am",
                table: "VAccountBooking",
                newName: "Id");

            migrationBuilder.CreateTable(
                name: "PortalAccessRules",
                schema: "am",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    From = table.Column<DateTime>(type: "datetime2", nullable: true),
                    To = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Void = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Changed = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortalAccessRules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PortalAccessRoles",
                schema: "am",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PortalAccessRuleId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortalAccessRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PortalAccessRoles_PortalAccessRules_PortalAccessRuleId",
                        column: x => x.PortalAccessRuleId,
                        principalSchema: "am",
                        principalTable: "PortalAccessRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PortalAccessRoles_Role_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "am",
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("aad5acf4-1395-464c-8a3b-e6a08373ca2b"), "cm", "ContractManager" });

            migrationBuilder.CreateIndex(
                name: "IX_PortalAccessRoles_PortalAccessRuleId",
                schema: "am",
                table: "PortalAccessRoles",
                column: "PortalAccessRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_PortalAccessRoles_RoleId",
                schema: "am",
                table: "PortalAccessRoles",
                column: "RoleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PortalAccessRoles",
                schema: "am");

            migrationBuilder.DropTable(
                name: "PortalAccessRules",
                schema: "am");

            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("aad5acf4-1395-464c-8a3b-e6a08373ca2b"));

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "am",
                table: "VAccountBooking",
                newName: "Void");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("29176f09-0dc8-4731-bac7-0736b232bd06"), "cm", "ContractManager" });
        }
    }
}
