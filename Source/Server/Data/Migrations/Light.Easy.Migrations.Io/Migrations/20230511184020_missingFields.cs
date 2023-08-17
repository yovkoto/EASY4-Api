namespace Light.Easy.Migrations.Io.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class missingFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AoMTransactionID",
                table: "UctDialer",
                type: "nvarchar(36)",
                schema: "io",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BPID",
                table: "UctDialer",
                type: "nvarchar(36)",
                schema: "io",
                maxLength: 36,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AoMTransactionID",
                schema: "io",
                table: "UctDialer");

            migrationBuilder.DropColumn(
                name: "BPID",
                schema: "io",
                table: "UctDialer");
        }
    }
}
