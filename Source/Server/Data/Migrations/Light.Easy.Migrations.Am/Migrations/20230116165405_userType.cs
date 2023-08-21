namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class userType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserType", x => x.Id);
                });

            migrationBuilder.InsertData(table: "UserType", columns: new[] { "Id", "Name" }, values: new object[] { 0, "k.a." }, schema: "type");
            migrationBuilder.InsertData(table: "UserType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "Dealer" }, schema: "type");
            migrationBuilder.InsertData(table: "UserType", columns: new[] { "Id", "Name" }, values: new object[] { 2, "Vodafone" }, schema: "type");
            migrationBuilder.InsertData(table: "UserType", columns: new[] { "Id", "Name" }, values: new object[] { 3, "Admin" }, schema: "type");

            migrationBuilder.CreateIndex(
                name: "IX_User_TypeId",
                schema: "am",
                table: "User",
                column: "TypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_User_UserType_TypeId",
                schema: "am",
                table: "User",
                column: "TypeId",
                principalSchema: "type",
                principalTable: "UserType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_UserType_TypeId",
                schema: "am",
                table: "User");

            migrationBuilder.DropTable(
                name: "UserType",
                schema: "type");

            migrationBuilder.DropIndex(
                name: "IX_User_TypeId",
                schema: "am",
                table: "User");
        }
    }
}
