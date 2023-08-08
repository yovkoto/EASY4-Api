namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class fkSalutation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_User_SalutationId",
                schema: "am",
                table: "User",
                column: "SalutationId");

            migrationBuilder.AddForeignKey(
                name: "FK_User_SalutationType_SalutationId",
                schema: "am",
                table: "User",
                column: "SalutationId",
                principalSchema: "type",
                principalTable: "SalutationType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_SalutationType_SalutationId",
                schema: "am",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_SalutationId",
                schema: "am",
                table: "User");
        }
    }
}
