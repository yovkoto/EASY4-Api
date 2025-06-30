namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class eposconfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("60858f3c-85a1-4b76-bab8-de77868016b1"));

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                schema: "am",
                table: "AccountProperties",
                type: "nvarchar(16)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Void",
                schema: "am",
                table: "Account",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: string.Empty,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16,
                oldNullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Account_Void",
                schema: "am",
                table: "Account",
                column: "Void");

            migrationBuilder.CreateTable(
                name: "AccountEposConfig",
                schema: "am",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(16)", nullable: false),
                    Cc = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    Ndc = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Sn = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Zip = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nre = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountEposConfig", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountEposConfig_Account_Id",
                        column: x => x.Id,
                        principalSchema: "am",
                        principalTable: "Account",
                        principalColumn: "Void",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("f830b9aa-e0df-4917-8c18-213681a34e68"), "cm", "ContractManager" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AccountProperties",
                schema: "am",
                table: "AccountProperties",
                columns: new[] { "Id" });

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountProperties_Account_Id",
                schema: "am",
                table: "AccountProperties");

            migrationBuilder.DropTable(
                name: "AccountEposConfig",
                schema: "am");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Account_Void",
                schema: "am",
                table: "Account");

            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("f830b9aa-e0df-4917-8c18-213681a34e68"));

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                schema: "am",
                table: "AccountProperties",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)");

            migrationBuilder.AlterColumn<string>(
                name: "Void",
                schema: "am",
                table: "Account",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16);

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("60858f3c-85a1-4b76-bab8-de77868016b1"), "cm", "ContractManager" });
        }
    }
}
