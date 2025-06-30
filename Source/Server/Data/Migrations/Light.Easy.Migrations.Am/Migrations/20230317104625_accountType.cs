namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class accountType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("b305cd57-0944-4ca2-9a6e-96af79e53b6a"));

            migrationBuilder.AddColumn<int>(
                name: "AccountTypeId",
                schema: "am",
                table: "Account",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AccountType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountType", x => x.Id);
                });

            migrationBuilder.InsertData(table: "AccountType", columns: new[] { "Id", "Name" }, values: new object[] { 0, "Offline" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "Online" }, schema: "type");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("839ed1e9-54d6-4b07-8c0f-c5ada43a3581"), "cm", "ContractManager" });

            migrationBuilder.CreateIndex(
                name: "IX_Account_AccountTypeId",
                schema: "am",
                table: "Account",
                column: "AccountTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Account_AccountType_AccountTypeId",
                schema: "am",
                table: "Account",
                column: "AccountTypeId",
                principalSchema: "type",
                principalTable: "AccountType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Account_AccountType_AccountTypeId",
                schema: "am",
                table: "Account");

            migrationBuilder.DropTable(
                name: "AccountType",
                schema: "type");

            migrationBuilder.DropIndex(
                name: "IX_Account_AccountTypeId",
                schema: "am",
                table: "Account");

            migrationBuilder.DeleteData(
                schema: "am",
                table: "ApplicationType",
                keyColumn: "Id",
                keyValue: new Guid("839ed1e9-54d6-4b07-8c0f-c5ada43a3581"));

            migrationBuilder.DropColumn(
                name: "AccountTypeId",
                schema: "am",
                table: "Account");

            migrationBuilder.InsertData(
                schema: "am",
                table: "ApplicationType",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[] { new Guid("b305cd57-0944-4ca2-9a6e-96af79e53b6a"), "cm", "ContractManager" });
        }
    }
}
