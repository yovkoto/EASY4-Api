namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class optionFamilyAndSort : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OptionGroupOption",
                table: "OptionOptionGroup",
                schema: "epm");

            migrationBuilder.DropIndex(
                name: "IX_OptionGroupOption_OptionId",
                table: "OptionOptionGroup",
                schema: "epm");

            migrationBuilder.DropForeignKey(
                name: "FK_OptionOptionGroup_Option_OptionsId",
                table: "OptionOptionGroup",
                schema: "epm");

            migrationBuilder.DropForeignKey(
                name: "FK_OptionOptionGroup_OptionGroup_OptionGroupsId",
                table: "OptionOptionGroup",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "OptionGroupOption",
                schema: "epm");

            migrationBuilder.AddColumn<int>(
                name: "Sort",
                schema: "epm",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "AgeValidation",
                schema: "epm",
                table: "Option",
                type: "varchar(31)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FamilyId",
                schema: "epm",
                table: "Option",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Sort",
                schema: "epm",
                table: "Option",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HardwareOptions",
                schema: "epm",
                table: "Hardware",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Sort",
                schema: "epm",
                table: "Hardware",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OptionFamily",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sort = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionFamily", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Option_FamilyId",
                schema: "epm",
                table: "Option",
                column: "FamilyId");

            migrationBuilder.Sql("insert into epm.OptionFamily(name) values('Dummy');");

            migrationBuilder.Sql("UPDATE epm.[Option] set FamilyId = 1;");

            migrationBuilder.AddForeignKey(
                name: "FK_Option_OptionFamily_FamilyId",
                schema: "epm",
                table: "Option",
                column: "FamilyId",
                principalSchema: "epm",
                principalTable: "OptionFamily",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OptionOptionGroup_Option_OptionId",
                schema: "epm",
                table: "OptionOptionGroup",
                column: "OptionId",
                principalSchema: "epm",
                principalTable: "Option",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OptionOptionGroup_OptionGroup_OptionGroupId",
                schema: "epm",
                table: "OptionOptionGroup",
                column: "OptionGroupId",
                principalSchema: "epm",
                principalTable: "OptionGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Option_OptionFamily_FamilyId",
                schema: "epm",
                table: "Option");

            migrationBuilder.DropIndex(
                name: "IX_OptionGroupOption_OptionId",
                schema: "epm",
                table: "OptionOptionGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_OptionOptionGroup_Option_OptionId",
                schema: "epm",
                table: "OptionOptionGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_OptionOptionGroup_OptionGroup_OptionGroupId",
                schema: "epm",
                table: "OptionOptionGroup");

            migrationBuilder.DropColumn(
                name: "Sort",
                schema: "epm",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "AgeValidation",
                schema: "epm",
                table: "Option");

            migrationBuilder.DropColumn(
                name: "FamilyId",
                schema: "epm",
                table: "Option");

            migrationBuilder.DropColumn(
                name: "Sort",
                schema: "epm",
                table: "Option");

            migrationBuilder.DropColumn(
                name: "HardwareOptions",
                schema: "epm",
                table: "Hardware");

            migrationBuilder.DropColumn(
                name: "Sort",
                schema: "epm",
                table: "Hardware");

            migrationBuilder.RenameTable(
                name: "OptionOptionGroup",
                schema: "epm",
                newName: "OptionOptionGroup");

            migrationBuilder.AddColumn<int>(
                name: "OptionGroupsId",
                table: "OptionOptionGroup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OptionsId",
                table: "OptionOptionGroup",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OptionGroupOption",
                schema: "epm",
                columns: table => new
                {
                    OptionGroupId = table.Column<int>(type: "int", nullable: false),
                    OptionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionGroupOption", x => new { x.OptionGroupId, x.OptionId });
                    table.ForeignKey(
                        name: "FK_OptionGroupOption_Option_OptionId",
                        column: x => x.OptionId,
                        principalSchema: "epm",
                        principalTable: "Option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OptionGroupOption_OptionGroup_OptionGroupId",
                        column: x => x.OptionGroupId,
                        principalSchema: "epm",
                        principalTable: "OptionGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OptionGroupOption_OptionId",
                schema: "epm",
                table: "OptionOptionGroup",
                column: "OptionId");

            migrationBuilder.AddForeignKey(
                name: "FK_OptionOptionGroup_Option_OptionsId",
                table: "OptionOptionGroup",
                column: "OptionsId",
                principalSchema: "epm",
                principalTable: "Option",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OptionOptionGroup_OptionGroup_OptionGroupsId",
                table: "OptionOptionGroup",
                column: "OptionGroupsId",
                principalSchema: "epm",
                principalTable: "OptionGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
