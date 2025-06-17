#nullable disable

namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class DropColumnKabelOrderState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
           name: "KabelOrderState",
           schema: "am",
           table: "AccountProperties");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
            name: "KabelOrderState",
            schema: "am",
            table: "AccountProperties",
            type: "bit",
            nullable: false,
            defaultValue: false);
        }
    }
}
