namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class accessIpAccount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccessIp_User_UserId",
                schema: "am",
                table: "AccessIp");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessToken_User_UserId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DropIndex(
                name: "IX_AccessToken_UserId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("29176f09-0dc8-4731-bac7-0736b232bd06"));

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                schema: "am",
                table: "AccessToken",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "AccountId",
                schema: "am",
                table: "AccessToken",
                type: "nvarchar(16)",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                schema: "am",
                table: "AccessIp",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_AccessToken_AccountId",
                schema: "am",
                table: "AccessToken",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccessToken_UserId",
                schema: "am",
                table: "AccessToken",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_AccessIp_User_UserId",
                schema: "am",
                table: "AccessIp",
                column: "UserId",
                principalSchema: "am",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AccessToken_Account_AccountId",
                schema: "am",
                table: "AccessToken",
                column: "AccountId",
                principalSchema: "am",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AccessToken_User_UserId",
                schema: "am",
                table: "AccessToken",
                column: "UserId",
                principalSchema: "am",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.InsertData(table: "ApplicationType", columns: new[] { "Id", "Name", "Key" }, values: new object[] { Guid.Parse("2525A727-6468-496F-95B8-5B7BFF7B99D6"), "ContractManager", "cm" }, schema: "am");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccessIp_User_UserId",
                schema: "am",
                table: "AccessIp");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessToken_Account_AccountId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessToken_User_UserId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DropIndex(
                name: "IX_AccessToken_AccountId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DropIndex(
                name: "IX_AccessToken_UserId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DropColumn(
                name: "AccountId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                schema: "am",
                table: "AccessToken",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                schema: "am",
                table: "AccessIp",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("2525A727-6468-496F-95B8-5B7BFF7B99D6"));

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("29176f09-0dc8-4731-bac7-0736b232bd06"), "cm", "ContractManager" });

            migrationBuilder.CreateIndex(
                name: "IX_AccessToken_UserId",
                schema: "am",
                table: "AccessToken",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AccessIp_User_UserId",
                schema: "am",
                table: "AccessIp",
                column: "UserId",
                principalSchema: "am",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccessToken_User_UserId",
                schema: "am",
                table: "AccessToken",
                column: "UserId",
                principalSchema: "am",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
