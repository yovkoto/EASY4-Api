namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class userSalutation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PwChangedDate",
                schema: "am",
                table: "User",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SalutationId",
                schema: "am",
                table: "User",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SalutationType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalutationType", x => x.Id);
                });

            migrationBuilder.InsertData(table: "SalutationType", columns: new[] { "Id", "Name" }, values: new object[] { 0, "k.a." }, schema: "type");
            migrationBuilder.InsertData(table: "SalutationType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "Herr" }, schema: "type");
            migrationBuilder.InsertData(table: "SalutationType", columns: new[] { "Id", "Name" }, values: new object[] { 2, "Frau" }, schema: "type");
            migrationBuilder.InsertData(table: "SalutationType", columns: new[] { "Id", "Name" }, values: new object[] { 3, "k.A." }, schema: "type");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalutationType",
                schema: "type");

            migrationBuilder.DropColumn(
                name: "PwChangedDate",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "SalutationId",
                schema: "am",
                table: "User");
        }
    }
}
