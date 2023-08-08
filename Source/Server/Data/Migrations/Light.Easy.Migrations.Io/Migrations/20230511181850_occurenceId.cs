namespace Light.Easy.Migrations.Io.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class occurenceId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OccurenceNo",
                table: "UctDialer",
                type: "nvarchar(20)",
                schema: "io",
                maxLength: 20,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OccurenceNo",
                schema: "io",
                table: "UctDialer");
        }
    }
}
