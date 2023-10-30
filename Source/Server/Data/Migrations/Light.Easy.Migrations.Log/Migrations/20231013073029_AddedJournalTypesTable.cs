using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Log.Migrations
{
    public partial class AddedJournalTypesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JournalType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalType", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "type",
                table: "JournalType",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "BookingPrint" },
                    { 2, "BookingConfirm" },
                    { 3, "Login" },
                    { 4, "Exception" },
                    { 5, "AddAccountFromProvis" },
                    { 6, "NewUserAdded" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JournalType",
                schema: "type");
        }
    }
}
