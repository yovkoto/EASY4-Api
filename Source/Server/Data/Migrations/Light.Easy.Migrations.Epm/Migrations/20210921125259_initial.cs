namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "epm");

            migrationBuilder.CreateTable(
                name: "Brand",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brand", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OsfPropertyMap",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TargetId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CsType = table.Column<int>(type: "int", nullable: false),
                    Changed = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OsfPropertyMap", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductFamily",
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
                    table.PrimaryKey("PK_ProductFamily", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyType",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hardware",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OsfKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BrandId = table.Column<int>(type: "int", nullable: false),
                    ActivationFee = table.Column<int>(type: "int", nullable: true),
                    MonthlyFee = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hardware", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hardware_Brand_BrandId",
                        column: x => x.BrandId,
                        principalSchema: "epm",
                        principalTable: "Brand",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Option",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OsfKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BrandId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ActivationFee = table.Column<int>(type: "int", nullable: true),
                    MonthlyFee = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Option", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Option_Brand_BrandId",
                        column: x => x.BrandId,
                        principalSchema: "epm",
                        principalTable: "Brand",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OsfKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BrandId = table.Column<int>(type: "int", nullable: false),
                    FamilyId = table.Column<int>(type: "int", nullable: false),
                    demo_field = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Changed = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActivationFee = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Product_Brand_BrandId",
                        column: x => x.BrandId,
                        principalSchema: "epm",
                        principalTable: "Brand",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Product_ProductFamily_FamilyId",
                        column: x => x.FamilyId,
                        principalSchema: "epm",
                        principalTable: "ProductFamily",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OptionExclude",
                schema: "epm",
                columns: table => new
                {
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    ExcludeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionExclude", x => new { x.OptionId, x.ExcludeId });
                    table.ForeignKey(
                        name: "FK_OptionExclude_Option_ExcludeId",
                        column: x => x.ExcludeId,
                        principalSchema: "epm",
                        principalTable: "Option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OptionExclude_Option_OptionId",
                        column: x => x.OptionId,
                        principalSchema: "epm",
                        principalTable: "Option",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProductHardware",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    HardwareId = table.Column<int>(type: "int", nullable: true),
                    BusinessCaseId = table.Column<int>(type: "int", nullable: false),
                    ActivationTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductHardware", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductHardware_Hardware_HardwareId",
                        column: x => x.HardwareId,
                        principalSchema: "epm",
                        principalTable: "Hardware",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductHardware_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "epm",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductProperty",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductProperty", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductProperty_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "epm",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductProperty_PropertyType_PropertyId",
                        column: x => x.PropertyId,
                        principalSchema: "epm",
                        principalTable: "PropertyType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OptionMap",
                schema: "epm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductHardwareId = table.Column<int>(type: "int", nullable: false),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    Mandatory = table.Column<bool>(type: "bit", nullable: true),
                    Available = table.Column<bool>(type: "bit", nullable: true),
                    BusinessCaseId = table.Column<int>(type: "int", nullable: false),
                    ActivationTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionMap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OptionMap_Option_OptionId",
                        column: x => x.OptionId,
                        principalSchema: "epm",
                        principalTable: "Option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OptionMap_ProductHardware_ProductHardwareId",
                        column: x => x.ProductHardwareId,
                        principalSchema: "epm",
                        principalTable: "ProductHardware",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hardware_BrandId",
                schema: "epm",
                table: "Hardware",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Option_BrandId",
                schema: "epm",
                table: "Option",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionExclude_ExcludeId",
                schema: "epm",
                table: "OptionExclude",
                column: "ExcludeId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionMap_OptionId",
                schema: "epm",
                table: "OptionMap",
                column: "OptionId");

            migrationBuilder.CreateIndex(
                name: "IX_OptionMap_ProductHardwareId",
                schema: "epm",
                table: "OptionMap",
                column: "ProductHardwareId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_BrandId",
                schema: "epm",
                table: "Product",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_FamilyId",
                schema: "epm",
                table: "Product",
                column: "FamilyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductHardware_HardwareId",
                schema: "epm",
                table: "ProductHardware",
                column: "HardwareId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductHardware_ProductId",
                schema: "epm",
                table: "ProductHardware",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductProperty_ProductId",
                schema: "epm",
                table: "ProductProperty",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductProperty_PropertyId",
                schema: "epm",
                table: "ProductProperty",
                column: "PropertyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OptionExclude",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "OptionMap",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "OsfPropertyMap",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "ProductProperty",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "Option",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "ProductHardware",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "PropertyType",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "Hardware",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "Product",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "Brand",
                schema: "epm");

            migrationBuilder.DropTable(
                name: "ProductFamily",
                schema: "epm");
        }
    }
}
