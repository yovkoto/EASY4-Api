namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class accountFilterTypeTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_UserStatusType_StatusTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_StatusTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "StatusTypeId",
                schema: "am",
                table: "User");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                schema: "type",
                table: "AccountStatusType",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateTable(
                name: "AccountFilterType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountFilterType", x => x.Id);
                });

            migrationBuilder.InsertData(table: "AccountFilterType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "Controller_id" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountFilterType", columns: new[] { "Id", "Name" }, values: new object[] { 2, "KA_Controller_id" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountFilterType", columns: new[] { "Id", "Name" }, values: new object[] { 3, "NL_DESC" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountFilterType", columns: new[] { "Id", "Name" }, values: new object[] { 4, "No Filter" }, schema: "type");

            migrationBuilder.CreateTable(
                name: "UserAccountFilter",
                schema: "am",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountFilterTypeId = table.Column<int>(type: "int", nullable: false),
                    FilterValue = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccountFilter", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_UserAccountFilter_AccountFilterType_AccountFilterTypeId",
                        column: x => x.AccountFilterTypeId,
                        principalSchema: "type",
                        principalTable: "AccountFilterType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_StatusId",
                schema: "am",
                table: "User",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccountFilter_AccountFilterTypeId",
                schema: "am",
                table: "UserAccountFilter",
                column: "AccountFilterTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_User_UserStatusType_StatusId",
                schema: "am",
                table: "User",
                column: "StatusId",
                principalSchema: "type",
                principalTable: "UserStatusType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_UserStatusType_StatusId",
                schema: "am",
                table: "User");

            migrationBuilder.DropTable(
                name: "UserAccountFilter",
                schema: "am");

            migrationBuilder.DropTable(
                name: "AccountFilterType",
                schema: "type");

            migrationBuilder.DropIndex(
                name: "IX_User_StatusId",
                schema: "am",
                table: "User");

            migrationBuilder.AddColumn<int>(
                name: "StatusTypeId",
                schema: "am",
                table: "User",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                schema: "type",
                table: "AccountStatusType",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2);

            migrationBuilder.CreateIndex(
                name: "IX_User_StatusTypeId",
                schema: "am",
                table: "User",
                column: "StatusTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_User_UserStatusType_StatusTypeId",
                schema: "am",
                table: "User",
                column: "StatusTypeId",
                principalSchema: "type",
                principalTable: "UserStatusType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
