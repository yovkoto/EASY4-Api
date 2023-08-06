using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Am.Migrations
{
    public partial class userFilterTypeTableAddPrimaryKeys : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
            name: "PK_UserAccountFilter",
            schema: "am",
            table: "UserAccountFilter"
            );

            // migrationBuilder.AlterColumn<string>(
            //   name: "FilterValue",
            //   schema: "am",
            //   table: "UserAccountFilter",
            //   nullable: false,
            //   oldNullable: true);

        
            migrationBuilder.AddPrimaryKey(
            name: "PK_CompositePrimaryKey",
            schema: "am",
            table: "UserAccountFilter",
            columns: new[] { "UserId", "AccountFilterTypeId", "FilterValue" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
            name: "PK_CompositePrimaryKey",
            schema: "am",
            table: "UserAccountFilter"
            );

            migrationBuilder.AddPrimaryKey(
            name: "PK_UserAccountFilter",
            schema: "am",
            table: "UserAccountFilter",
            columns: new[] { "UserId" });

            // migrationBuilder.AlterColumn<string>(
            //  name: "FilterValue",
            //  schema: "am",
            //  table: "UserAccountFilter",
            //  nullable: true,
            //  oldNullable: false
            //  );
        }
    }
}
