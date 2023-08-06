namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class morePрoperties : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.RenameTable(
            //    name: "OptionOptionGroup",
            //    newName: "OptionOptionGroup",
            //    newSchema: "epm");

            migrationBuilder.CreateTable(
                name: "HardwareProperty",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HardwareId = table.Column<int>(type: "int", nullable: false),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HardwareProperty", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HardwareProperty_Hardware_HardwareId",
                        column: x => x.HardwareId,
                        principalSchema: "epm",
                        principalTable: "Hardware",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HardwareProperty_PropertyType_PropertyId",
                        column: x => x.PropertyId,
                        principalSchema: "epm",
                        principalTable: "PropertyType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OptionProperty",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionProperty", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OptionProperty_Option_OptionId",
                        column: x => x.OptionId,
                        principalSchema: "epm",
                        principalTable: "Option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OptionProperty_PropertyType_PropertyId",
                        column: x => x.PropertyId,
                        principalSchema: "epm",
                        principalTable: "PropertyType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HardwareProperty_HardwareId",
                schema: "epm",
                table: "HardwareProperty",
                column: "HardwareId");

            migrationBuilder.CreateIndex(
                name: "IX_HardwareProperty_PropertyId",
                schema: "epm",
                table: "HardwareProperty",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionProperty_OptionId",
                schema: "epm",
                table: "OptionProperty",
                column: "OptionId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionProperty_PropertyId",
                schema: "epm",
                table: "OptionProperty",
                column: "PropertyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HardwareProperty",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "OptionProperty",
                schema: "epm");

            migrationBuilder.RenameTable(
                name: "OptionOptionGroup",
                schema: "epm",
                newName: "OptionOptionGroup");
        }
    }
}
