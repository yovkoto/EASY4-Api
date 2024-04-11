namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class UAMintoAmSchema : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccessIps_Account_AccountId",
                table: "AccessIps");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessIps_ApplicationTypes_ApplicationId",
                table: "AccessIps");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessIps_User_UserId",
                table: "AccessIps");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessTokens_ApplicationTypes_ApplicationId",
                table: "AccessTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessTokens_User_UserId",
                table: "AccessTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApplicationTypes",
                table: "ApplicationTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AccessTokens",
                table: "AccessTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AccessIps",
                table: "AccessIps");

            migrationBuilder.RenameTable(
                name: "ApplicationTypes",
                newName: "ApplicationType",
                newSchema: "am");

            migrationBuilder.RenameTable(
                name: "AccessTokens",
                newName: "AccessToken",
                newSchema: "am");

            migrationBuilder.RenameTable(
                name: "AccessIps",
                newName: "AccessIp",
                newSchema: "am");

            migrationBuilder.RenameIndex(
                name: "IX_AccessTokens_UserId",
                schema: "am",
                table: "AccessToken",
                newName: "IX_AccessToken_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AccessTokens_ApplicationId",
                schema: "am",
                table: "AccessToken",
                newName: "IX_AccessToken_ApplicationId");

            migrationBuilder.RenameIndex(
                name: "IX_AccessIps_UserId",
                schema: "am",
                table: "AccessIp",
                newName: "IX_AccessIp_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AccessIps_ApplicationId",
                schema: "am",
                table: "AccessIp",
                newName: "IX_AccessIp_ApplicationId");

            migrationBuilder.RenameIndex(
                name: "IX_AccessIps_AccountId",
                schema: "am",
                table: "AccessIp",
                newName: "IX_AccessIp_AccountId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ApplicationType",
                schema: "am",
                table: "ApplicationType",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AccessToken",
                schema: "am",
                table: "AccessToken",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AccessIp",
                schema: "am",
                table: "AccessIp",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccessIp_Account_AccountId",
                schema: "am",
                table: "AccessIp",
                column: "AccountId",
                principalSchema: "am",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccessIp_ApplicationType_ApplicationId",
                schema: "am",
                table: "AccessIp",
                column: "ApplicationId",
                principalSchema: "am",
                principalTable: "ApplicationType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
                name: "FK_AccessToken_ApplicationType_ApplicationId",
                schema: "am",
                table: "AccessToken",
                column: "ApplicationId",
                principalSchema: "am",
                principalTable: "ApplicationType",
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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccessIp_Account_AccountId",
                schema: "am",
                table: "AccessIp");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessIp_ApplicationType_ApplicationId",
                schema: "am",
                table: "AccessIp");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessIp_User_UserId",
                schema: "am",
                table: "AccessIp");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessToken_ApplicationType_ApplicationId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DropForeignKey(
                name: "FK_AccessToken_User_UserId",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApplicationType",
                schema: "am",
                table: "ApplicationType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AccessToken",
                schema: "am",
                table: "AccessToken");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AccessIp",
                schema: "am",
                table: "AccessIp");

            migrationBuilder.RenameTable(
                name: "ApplicationType",
                schema: "am",
                newName: "ApplicationTypes");

            migrationBuilder.RenameTable(
                name: "AccessToken",
                schema: "am",
                newName: "AccessTokens");

            migrationBuilder.RenameTable(
                name: "AccessIp",
                schema: "am",
                newName: "AccessIps");

            migrationBuilder.RenameIndex(
                name: "IX_AccessToken_UserId",
                table: "AccessTokens",
                newName: "IX_AccessTokens_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AccessToken_ApplicationId",
                table: "AccessTokens",
                newName: "IX_AccessTokens_ApplicationId");

            migrationBuilder.RenameIndex(
                name: "IX_AccessIp_UserId",
                table: "AccessIps",
                newName: "IX_AccessIps_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AccessIp_ApplicationId",
                table: "AccessIps",
                newName: "IX_AccessIps_ApplicationId");

            migrationBuilder.RenameIndex(
                name: "IX_AccessIp_AccountId",
                table: "AccessIps",
                newName: "IX_AccessIps_AccountId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ApplicationTypes",
                table: "ApplicationTypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AccessTokens",
                table: "AccessTokens",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AccessIps",
                table: "AccessIps",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccessIps_Account_AccountId",
                table: "AccessIps",
                column: "AccountId",
                principalSchema: "am",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccessIps_ApplicationTypes_ApplicationId",
                table: "AccessIps",
                column: "ApplicationId",
                principalTable: "ApplicationTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccessIps_User_UserId",
                table: "AccessIps",
                column: "UserId",
                principalSchema: "am",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccessTokens_ApplicationTypes_ApplicationId",
                table: "AccessTokens",
                column: "ApplicationId",
                principalTable: "ApplicationTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccessTokens_User_UserId",
                table: "AccessTokens",
                column: "UserId",
                principalSchema: "am",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
