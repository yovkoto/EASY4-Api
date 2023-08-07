namespace Light.Easy.Migrations.Epm.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class productCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductCategory",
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
                    table.PrimaryKey("PK_ProductCategory", x => x.Id);
                });

            migrationBuilder.InsertData(table: "ProductCategory", columns: new[] { "Id", "Name", "Sort" }, values: new object[] { 0, "Undefined", 0 }, schema: "epm");
            migrationBuilder.InsertData(table: "ProductCategory", columns: new[] { "Id", "Name", "Sort" }, values: new object[] { 1, "Vodafone", 0 }, schema: "epm");
            migrationBuilder.InsertData(table: "ProductCategory", columns: new[] { "Id", "Name", "Sort" }, values: new object[] { 2, "Oteo", 0 }, schema: "epm");
            migrationBuilder.InsertData(table: "ProductCategory", columns: new[] { "Id", "Name", "Sort" }, values: new object[] { 3, "Fn", 0 }, schema: "epm");
            migrationBuilder.InsertData(table: "ProductCategory", columns: new[] { "Id", "Name", "Sort" }, values: new object[] { 4, "Tv", 0 }, schema: "epm");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                schema: "epm",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Product_CategoryId",
                schema: "epm",
                table: "Product",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_ProductCategory_CategoryId",
                schema: "epm",
                table: "Product",
                column: "CategoryId",
                principalSchema: "epm",
                principalTable: "ProductCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductCategory_CategoryId",
                schema: "epm",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_CategoryId",
                schema: "epm",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                schema: "epm",
                table: "Product");

            migrationBuilder.DropTable(
                name: "ProductCategory",
                schema: "epm");
        }

        /*
          insert into [dbo].[__EFMigrationsHistory]([MigrationId],[ProductVersion]) values('20220404141249_productCategory', '5.0.1');

          CREATE TABLE [epm].[ProductCategory](
            [Id] [int] IDENTITY(1,1) NOT NULL,
            [Sort] [int] NULL,
            [Name] [nvarchar](max) NULL,
         CONSTRAINT [PK_ProductCategory] PRIMARY KEY CLUSTERED
        (
            [Id] ASC
        )WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
        ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
        GO


        alter table product add constraint fk_product_productCategory foreign key references epm.ProductCategory(id);

        update p set
            p.categoryId = pp.cat_id
        from easy4prod.easy4_prodt.epm.product as p
        from easy4int.easy4_test.epm.product as p
        inner join otelo_Raw..epm_act_product pp on pp.l_key = p.[key]
        */
    }
}
