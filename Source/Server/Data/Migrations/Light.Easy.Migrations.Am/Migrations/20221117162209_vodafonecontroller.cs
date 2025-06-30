namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class vodafonecontroller : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_UserPositionType_PositionTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_PositionTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "PositionTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.CreateTable(
                name: "UserPasswordHistory",
                schema: "am",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPasswordHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPasswordHistory_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "am",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VodafoneController",
                schema: "am",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    PositionId = table.Column<int>(type: "int", nullable: false),
                    ControllerId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VodafoneController", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VodafoneController_UserPositionType_PositionId",
                        column: x => x.PositionId,
                        principalSchema: "type",
                        principalTable: "UserPositionType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_PositionId",
                schema: "am",
                table: "User",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPasswordHistory_UserId",
                schema: "am",
                table: "UserPasswordHistory",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_VodafoneController_PositionId",
                schema: "am",
                table: "VodafoneController",
                column: "PositionId");

            migrationBuilder.AddForeignKey(
                name: "FK_User_UserPositionType_PositionId",
                schema: "am",
                table: "User",
                column: "PositionId",
                principalSchema: "type",
                principalTable: "UserPositionType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_UserPositionType_PositionId",
                schema: "am",
                table: "User");

            migrationBuilder.DropTable(
                name: "UserPasswordHistory",
                schema: "am");

            migrationBuilder.DropTable(
                name: "VodafoneController",
                schema: "am");

            migrationBuilder.DropIndex(
                name: "IX_User_PositionId",
                schema: "am",
                table: "User");

            migrationBuilder.AddColumn<int>(
                name: "PositionTypeId",
                schema: "am",
                table: "User",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_PositionTypeId",
                schema: "am",
                table: "User",
                column: "PositionTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_User_UserPositionType_PositionTypeId",
                schema: "am",
                table: "User",
                column: "PositionTypeId",
                principalSchema: "type",
                principalTable: "UserPositionType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
