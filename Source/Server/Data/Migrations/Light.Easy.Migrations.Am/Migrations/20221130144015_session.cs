namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class session : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Session",
                schema: "am",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserIdAs = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClientIp = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    ClientBrowser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoginCompleted = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LogoutDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Session", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Session_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "am",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Session_UserId",
                schema: "am",
                table: "Session",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Session",
                schema: "am");
        }
    }
}
