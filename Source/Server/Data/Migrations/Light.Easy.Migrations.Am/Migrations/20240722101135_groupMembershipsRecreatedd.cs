using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Light.Easy.Migrations.Am.Migrations
{
    /// <inheritdoc />
    public partial class groupMembershipsRecreatedd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                 name: "GroupMembership",
                 schema: "am",
                 columns: table => new
                 {
                     Id = table.Column<int>(nullable: false)
                     .Annotation("SqlServer:Identity", "1, 1"),
                     GroupId = table.Column<int>(nullable: false),
                     Void = table.Column<string>(type: "nvarchar(max)", nullable: true)
                 },
                 constraints: table =>
                 {
                     table.PrimaryKey("PK_GroupMembership", x => x.Id);
                     table.ForeignKey(
                         name: "FK_GroupMembership_Group_GroupId",
                         column: x => x.GroupId,
                         principalSchema: "am",
                         principalTable: "Group",
                         principalColumn: "Id",
                         onDelete: ReferentialAction.Cascade);
                 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
               name: "GroupMembership",
               schema: "am");
        }
    }
}
