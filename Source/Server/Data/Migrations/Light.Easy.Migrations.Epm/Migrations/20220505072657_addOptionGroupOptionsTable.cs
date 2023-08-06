namespace Light.Easy.Migrations.Epm.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class addOptionGroupOptionsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OptionGroup",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BrandId = table.Column<int>(type: "int", nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: true),
                    HardwareId = table.Column<int>(type: "int", nullable: true),
                    OptionId = table.Column<int>(type: "int", nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: true),
                    BusinesscaseId = table.Column<int>(type: "int", nullable: true),
                    ActivationTypeId = table.Column<int>(type: "int", nullable: true),
                    Changed = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OptionGroup_Brand_BrandId",
                        column: x => x.BrandId,
                        principalSchema: "epm",
                        principalTable: "Brand",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OptionGroup_Hardware_HardwareId",
                        column: x => x.HardwareId,
                        principalSchema: "epm",
                        principalTable: "Hardware",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OptionGroup_Option_OptionId",
                        column: x => x.OptionId,
                        principalSchema: "epm",
                        principalTable: "Option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OptionGroup_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "epm",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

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

            // migrationBuilder.CreateTable(
            //    name: "OptionOptionGroup",
            //    schema: "epm",
            //    columns: table => new
            //    {
            //        OptionGroupsId = table.Column<int>(type: "int", nullable: false),
            //        OptionsId = table.Column<int>(type: "int", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_OptionOptionGroup", x => new { x.OptionGroupsId, x.OptionsId });
            //        table.ForeignKey(
            //            name: "FK_OptionOptionGroup_Option_OptionsId",
            //            column: x => x.OptionsId,
            //            principalSchema: "epm",
            //            principalTable: "Option",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //        table.ForeignKey(
            //            name: "FK_OptionOptionGroup_OptionGroup_OptionGroupsId",
            //            column: x => x.OptionGroupsId,
            //            principalSchema: "epm",
            //            principalTable: "OptionGroup",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            migrationBuilder.CreateIndex(
                name: "IX_OptionGroup_BrandId",
                schema: "epm",
                table: "OptionGroup",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionGroup_HardwareId",
                schema: "epm",
                table: "OptionGroup",
                column: "HardwareId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionGroup_OptionId",
                schema: "epm",
                table: "OptionGroup",
                column: "OptionId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionGroup_ProductId",
                schema: "epm",
                table: "OptionGroup",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionGroupOption_OptionId",
                schema: "epm",
                table: "OptionGroupOption",
                column: "OptionId");

            // migrationBuilder.CreateIndex(
            //    name: "IX_OptionOptionGroup_OptionsId",
            //    schema: "epm",
            //    table: "OptionOptionGroup",
            //    column: "OptionsId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OptionGroupOption",
                schema: "epm");

            // migrationBuilder.DropTable(
            //    name: "OptionOptionGroup",
            //    schema: "epm");

            migrationBuilder.DropTable(
                name: "OptionGroup",
                schema: "epm");
        }
    }
}
