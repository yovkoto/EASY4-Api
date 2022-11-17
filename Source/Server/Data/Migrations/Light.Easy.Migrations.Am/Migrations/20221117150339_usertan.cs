using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Am.Migrations
{
    public partial class usertan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(name: "type");
            migrationBuilder.EnsureSchema(name: "am");

            migrationBuilder.AddColumn<int>(
                name: "PositionTypeId",
                schema: "am",
                table: "User",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StatusTypeId",
                schema: "am",
                table: "User",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TotpSecret",
                schema: "am",
                table: "User",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TanType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TanType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserPositionType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPositionType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserStatusType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserStatusType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserTan",
                schema: "am",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Used = table.Column<bool>(type: "bit", nullable: true),
                    Tan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    ValidUntil = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserTan_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "am",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_PositionTypeId",
                schema: "am",
                table: "User",
                column: "PositionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_User_StatusTypeId",
                schema: "am",
                table: "User",
                column: "StatusTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTan_UserId",
                schema: "am",
                table: "UserTan",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_User_UserPositionType_PositionTypeId",
                schema: "am",
                table: "User",
                column: "PositionTypeId",
                principalSchema: "type",
                principalTable: "UserPositionType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_User_UserStatusType_StatusTypeId",
                schema: "am",
                table: "User",
                column: "StatusTypeId",
                principalSchema: "type",
                principalTable: "UserStatusType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.InsertData(table: "UserStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "USER_STATUS_NEW" }, schema: "type");
            migrationBuilder.InsertData(table: "UserStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 2, "USER_STATUS_ACTIVE" }, schema: "type");
            migrationBuilder.InsertData(table: "UserStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 3, "USER_STATUS_INACTIVE" }, schema: "type");
            migrationBuilder.InsertData(table: "UserStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 4, "USER_STATUS_BLOCKED_PW" }, schema: "type");
            migrationBuilder.InsertData(table: "UserStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 5, "USER_STATUS_BLOCKED_INACTIVE" }, schema: "type");
            migrationBuilder.InsertData(table: "UserStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 6, "USER_STATUS_RESETPASSWORD" }, schema: "type");
            migrationBuilder.InsertData(table: "UserStatusType", columns: new[] { "Id", "Name" }, values: new object[] { 7, "USER_STATUS_BLOCKEDFRAUD" }, schema: "type");

            migrationBuilder.InsertData(table: "TanType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "Login" }, schema: "type");
            migrationBuilder.InsertData(table: "TanType", columns: new[] { "Id", "Name" }, values: new object[] { 2, "Reset password" }, schema: "type");

            migrationBuilder.InsertData(table: "UserPositionType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "Hotline" }, schema: "type");
            migrationBuilder.InsertData(table: "UserPositionType", columns: new[] { "Id", "Name" }, values: new object[] { 2, "HAL" }, schema: "type");
            migrationBuilder.InsertData(table: "UserPositionType", columns: new[] { "Id", "Name" }, values: new object[] { 3, "KAM" }, schema: "type");
            migrationBuilder.InsertData(table: "UserPositionType", columns: new[] { "Id", "Name" }, values: new object[] { 4, "Backoffice" }, schema: "type");
            migrationBuilder.InsertData(table: "UserPositionType", columns: new[] { "Id", "Name" }, values: new object[] { 5, "VL" }, schema: "type");
            migrationBuilder.InsertData(table: "UserPositionType", columns: new[] { "Id", "Name" }, values: new object[] { 6, "VB" }, schema: "type");
            migrationBuilder.InsertData(table: "UserPositionType", columns: new[] { "Id", "Name" }, values: new object[] { 7, "NA" }, schema: "type");
            migrationBuilder.InsertData(table: "UserPositionType", columns: new[] { "Id", "Name" }, values: new object[] { 8, "NL" }, schema: "type");
            migrationBuilder.InsertData(table: "UserPositionType", columns: new[] { "Id", "Name" }, values: new object[] { 9, "NS" }, schema: "type");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_UserPositionType_PositionTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropForeignKey(
                name: "FK_User_UserStatusType_StatusTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropTable(
                name: "TanType",
                schema: "type");

            migrationBuilder.DropTable(
                name: "UserPositionType",
                schema: "type");

            migrationBuilder.DropTable(
                name: "UserStatusType",
                schema: "type");

            migrationBuilder.DropTable(
                name: "UserTan",
                schema: "am");

            migrationBuilder.DropIndex(
                name: "IX_User_PositionTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_StatusTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "PositionTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "StatusTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "TotpSecret",
                schema: "am",
                table: "User");

            migrationBuilder.RenameTable(
                name: "AccountBookingPackageType",
                schema: "type",
                newName: "AccountBookingPackageType");

            migrationBuilder.RenameColumn(
                name: "BookUnity",
                schema: "am",
                table: "VAccountBooking",
                newName: "BookKabel");
        }
    }
}
