namespace Light.Easy.Migrations.Io.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UctDialer",
                schema: "io",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AgencyShortName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ActivityNo = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    CustomerNumber = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    SubscriberNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CellCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ExtractDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CampCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Salutation = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NameTitle = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddtionalTitle = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LastOrBusinessName2 = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LastOrBusinessName3 = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ContactInfo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CampEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Command = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    DispositionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Topic = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Skill = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CallingList = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Sort1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Sort2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Sort3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Sort4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Sort5 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActiveStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UctDialer", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UctDialer",
                schema: "io");
        }
    }
}
