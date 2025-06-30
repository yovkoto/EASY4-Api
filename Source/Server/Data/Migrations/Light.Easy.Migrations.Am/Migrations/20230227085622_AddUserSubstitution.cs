namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class AddUserSubstitution : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AccessToken_UserId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("75d4b606-6a56-46b8-bae6-8c7ca13daac6"));

            migrationBuilder.CreateTable(
                name: "UserSubstitution",
                schema: "am",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    From = table.Column<DateTime>(type: "datetime2", nullable: false),
                    To = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSubstitution", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserSubstitution_User_SourceId",
                        column: x => x.SourceId,
                        principalSchema: "am",
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserSubstitution_User_TargetId",
                        column: x => x.TargetId,
                        principalSchema: "am",
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("7e6a7dbb-6e44-4ed6-b1b1-875e6f8c49cc"), "cm", "ContractManager" });

            migrationBuilder.CreateIndex(
                name: "IX_AccessToken_UserId",
                schema: "am",
                table: "AccessToken",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserSubstitution_SourceId",
                schema: "am",
                table: "UserSubstitution",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSubstitution_TargetId",
                schema: "am",
                table: "UserSubstitution",
                column: "TargetId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserSubstitution",
                schema: "am");

            migrationBuilder.DropIndex(
                name: "IX_AccessToken_UserId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("7e6a7dbb-6e44-4ed6-b1b1-875e6f8c49cc"));

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("75d4b606-6a56-46b8-bae6-8c7ca13daac6"), "cm", "ContractManager" });

            migrationBuilder.CreateIndex(
                name: "IX_AccessToken_UserId",
                schema: "am",
                table: "AccessToken",
                column: "UserId");
        }
    }
}
