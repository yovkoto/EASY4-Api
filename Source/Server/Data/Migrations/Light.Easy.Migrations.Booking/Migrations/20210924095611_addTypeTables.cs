namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class addTypeTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "type");

            migrationBuilder.CreateTable(
                name: "ActivationType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivationType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BusinessCase",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessCase", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PortationType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortationType", x => x.Id);
                });

            migrationBuilder.InsertData(table: "ActivationType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "activation default" }, schema: "type");
            migrationBuilder.InsertData(table: "ActivationType", columns: new[] { "Id", "Name" }, values: new object[] { 2, "portation default" }, schema: "type");

            migrationBuilder.InsertData(table: "BusinessCase", columns: new[] { "Id", "Name" }, values: new object[] { 1, "bnt" }, schema: "type");
            migrationBuilder.InsertData(table: "BusinessCase", columns: new[] { "Id", "Name" }, values: new object[] { 2, "vvl" }, schema: "type");
            migrationBuilder.InsertData(table: "BusinessCase", columns: new[] { "Id", "Name" }, values: new object[] { 3, "tw" }, schema: "type");

            migrationBuilder.InsertData(table: "PortationType", columns: new[] { "Id", "Name" }, values: new object[] { 1, "asap" }, schema: "type");
            migrationBuilder.InsertData(table: "PortationType", columns: new[] { "Id", "Name" }, values: new object[] { 2, "contract end" }, schema: "type");
            migrationBuilder.InsertData(table: "PortationType", columns: new[] { "Id", "Name" }, values: new object[] { 3, "custom" }, schema: "type");
            migrationBuilder.InsertData(table: "PortationType", columns: new[] { "Id", "Name" }, values: new object[] { 4, "date" }, schema: "type");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivationType",
                schema: "type");

            migrationBuilder.DropTable(
                name: "BusinessCase",
                schema: "type");

            migrationBuilder.DropTable(
                name: "PortationType",
                schema: "type");
        }
    }
}
