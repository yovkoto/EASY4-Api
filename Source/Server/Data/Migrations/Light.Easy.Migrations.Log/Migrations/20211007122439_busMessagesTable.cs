namespace Light.Easy.Migrations.Log.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class busMessagesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BusMessages",
                schema: "log",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(260)", nullable: false),
                    Message = table.Column<string>(type: "varchar(max)", nullable: true),
                    QueueName = table.Column<string>(type: "varchar(260)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusMessages", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusMessages",
                schema: "log");
        }
    }
}
