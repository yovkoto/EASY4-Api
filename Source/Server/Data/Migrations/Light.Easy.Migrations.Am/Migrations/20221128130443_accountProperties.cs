namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class accountProperties : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Account_AccountRegionType_RegionId",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "ShortName",
                schema: "type",
                table: "AccountRegionType");

            migrationBuilder.DropColumn(
                name: "BookCable",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "BookCallya",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "BookDsl",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "BookOtelo",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "BookTivano",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "BookVodafone",
                schema: "am",
                table: "Account");

            migrationBuilder.DropTable(
                name: "AccountRegionType",
                schema: "type");

            migrationBuilder.CreateTable(
                name: "AccountRegionType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(31)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountRegionType", x => x.Id);
                });

            migrationBuilder.AlterColumn<string>(
                name: "RegionId",
                schema: "am",
                table: "Account",
                type: "nvarchar(31)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "KamControllerId",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KamName",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NlDesc",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbName",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VlName",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AccountProperties",
                schema: "am",
                columns: table => new
                {
                    Void = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Changed = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BookVodafone = table.Column<bool>(type: "bit", nullable: false),
                    BookOtelo = table.Column<bool>(type: "bit", nullable: false),
                    BookCable = table.Column<bool>(type: "bit", nullable: false),
                    BookDsl = table.Column<bool>(type: "bit", nullable: false),
                    BookTivano = table.Column<bool>(type: "bit", nullable: false),
                    BookCallya = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountProperties", x => x.Void);
                });

            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { "Nord-West", "NW" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { "Nord", "N " }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { "Nord-Ost", "NO" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { "Zentrale", "ZV" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { "Ost", "O " }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { "Rhein-Main", "RM" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { "West", "W " }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { "Süd-West", "SW" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { "Süd", "S " }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { "k.A.", "k.A." }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name" }, values: new object[] { string.Empty, string.Empty }, schema: "type");

            migrationBuilder.Sql("UPDATE am.Account SET RegionId = '';");

            migrationBuilder.AddForeignKey(
                name: "FK_Account_AccountRegionType_RegionId",
                schema: "am",
                table: "Account",
                column: "RegionId",
                principalSchema: "type",
                principalTable: "AccountRegionType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Account_AccountRegionType_RegionId",
                schema: "am",
                table: "Account");

            migrationBuilder.DropTable(
                name: "AccountProperties",
                schema: "am");

            migrationBuilder.DropColumn(
                name: "KamControllerId",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "KamName",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "NlDesc",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "VbName",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "VlName",
                schema: "am",
                table: "Account");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                schema: "type",
                table: "AccountRegionType",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "ShortName",
                schema: "type",
                table: "AccountRegionType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RegionId",
                schema: "am",
                table: "Account",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "BookCable",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BookCallya",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BookDsl",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BookOtelo",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BookTivano",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BookVodafone",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_Account_AccountRegionType_RegionId",
                schema: "am",
                table: "Account",
                column: "RegionId",
                principalSchema: "type",
                principalTable: "AccountRegionType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
