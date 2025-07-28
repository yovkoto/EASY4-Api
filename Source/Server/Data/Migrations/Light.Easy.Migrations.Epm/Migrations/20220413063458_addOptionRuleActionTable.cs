namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class addOptionRuleActionTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OptionAction",
                schema: "epm",
                columns: table => new
                {
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    TargetId = table.Column<int>(type: "int", nullable: false),
                    ActionId = table.Column<int>(type: "int", nullable: false),
                    Changed = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionAction", x => new { x.OptionId, x.TargetId });
                    table.ForeignKey(
                        name: "FK_OptionAction_Option_OptionId",
                        column: x => x.OptionId,
                        principalSchema: "epm",
                        principalTable: "Option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OptionAction_Option_TargetId",
                        column: x => x.TargetId,
                        principalSchema: "epm",
                        principalTable: "Option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OptionRule",
                schema: "epm",
                columns: table => new
                {
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    RemoveSOC = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionRule", x => new { x.OptionId, x.TypeId });
                    table.ForeignKey(
                        name: "FK_OptionRule_Option_OptionId",
                        column: x => x.OptionId,
                        principalSchema: "epm",
                        principalTable: "Option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OptionAction_TargetId",
                schema: "epm",
                table: "OptionAction",
                column: "TargetId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OptionAction",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "OptionRule",
                schema: "epm");
        }
    }
}
