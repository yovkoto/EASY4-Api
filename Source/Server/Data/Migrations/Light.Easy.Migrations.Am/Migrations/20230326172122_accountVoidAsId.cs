namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class accountVoidAsId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccessIp_Account_AccountId",
                schema: "am",
                table: "AccessIp");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountEposConfig_Account_Id",
                schema: "am",
                table: "AccountEposConfig");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountProperties_Account_Id",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropUniqueConstraint(
                name: "uq_accounts_void",
                schema: "am",
                table: "Account");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Account_Void",
                schema: "am",
                table: "Account");

            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("6ad51fca-8bd9-40e1-80f6-e5e6a0c9a7fb"));

            migrationBuilder.DropPrimaryKey(
                name: "PK_Account",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "am",
                table: "Account");

            migrationBuilder.AddColumn<string>(
                name: "Id",
                schema: "am",
                table: "Account",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "x");

            migrationBuilder.Sql("UPDATE am.Account SET id = void;");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Accounts",
                schema: "am",
                table: "Account",
                columns: new[] { "Id" });

            migrationBuilder.DropColumn(
                name: "Void",
                schema: "am",
                table: "Account");

            migrationBuilder.AlterColumn<string>(
                name: "AccountId",
                schema: "am",
                table: "AccessIp",
                type: "nvarchar(16)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("396b4775-338e-4cd5-b639-90fe685cf27c"), "cm", "ContractManager" });

            migrationBuilder.AddForeignKey(
                name: "FK_AccessIp_Account_AccountId",
                schema: "am",
                table: "AccessIp",
                column: "AccountId",
                principalSchema: "am",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountEposConfig_Account_Id",
                schema: "am",
                table: "AccountEposConfig",
                column: "Id",
                principalSchema: "am",
                principalTable: "Account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountProperties_Account_Id",
                schema: "am",
                table: "AccountProperties",
                column: "Id",
                principalSchema: "am",
                principalTable: "Account",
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
                name: "FK_AccountEposConfig_Account_Id",
                schema: "am",
                table: "AccountEposConfig");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountProperties_Account_Id",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("396b4775-338e-4cd5-b639-90fe685cf27c"));

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                schema: "am",
                table: "Account",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "Void",
                schema: "am",
                table: "Account",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AlterColumn<int>(
                name: "AccountId",
                schema: "am",
                table: "AccessIp",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldNullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Account_Void",
                schema: "am",
                table: "Account",
                column: "Void");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("6ad51fca-8bd9-40e1-80f6-e5e6a0c9a7fb"), "cm", "ContractManager" });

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
                name: "FK_AccountEposConfig_Account_Id",
                schema: "am",
                table: "AccountEposConfig",
                column: "Id",
                principalSchema: "am",
                principalTable: "Account",
                principalColumn: "Void",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountProperties_Account_Id",
                schema: "am",
                table: "AccountProperties",
                column: "Id",
                principalSchema: "am",
                principalTable: "Account",
                principalColumn: "Void",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
