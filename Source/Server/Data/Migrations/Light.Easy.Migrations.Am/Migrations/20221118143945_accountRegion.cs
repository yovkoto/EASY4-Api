namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class accountRegion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                schema: "am",
                table: "Account",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AccountRegionType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShortName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountRegionType", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Account_RegionId",
                schema: "am",
                table: "Account",
                column: "RegionId");

            migrationBuilder.Sql("UPDATE am.Account SET RegionId = 210");

            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name", "ShortName" }, values: new object[] { 201, "Nordwest", "NW" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name", "ShortName" }, values: new object[] { 202, "Nord", "N " }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name", "ShortName" }, values: new object[] { 203, "Nordost", "NO" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name", "ShortName" }, values: new object[] { 204, "Zentrale", "ZV" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name", "ShortName" }, values: new object[] { 205, "Ost", "O " }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name", "ShortName" }, values: new object[] { 206, "Rhein-Main", "RM" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name", "ShortName" }, values: new object[] { 207, "West", "W " }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name", "ShortName" }, values: new object[] { 208, "Südwest", "SW" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name", "ShortName" }, values: new object[] { 209, "Süd", "S " }, schema: "type");
            migrationBuilder.InsertData(table: "AccountRegionType", columns: new[] { "Id", "Name", "ShortName" }, values: new object[] { 210, "k.A.", "k.A." }, schema: "type");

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Account_AccountRegionType_RegionId",
                schema: "am",
                table: "Account");

            migrationBuilder.DropTable(
                name: "AccountRegionType",
                schema: "type");

            migrationBuilder.DropIndex(
                name: "IX_Account_RegionId",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "RegionId",
                schema: "am",
                table: "Account");
        }
    }
}
