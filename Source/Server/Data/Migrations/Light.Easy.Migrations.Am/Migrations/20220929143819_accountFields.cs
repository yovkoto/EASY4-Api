namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class accountFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InternalId",
                schema: "am",
                table: "Account",
                newName: "StatusCode");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "am",
                table: "Account",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "BookCable",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BookCallya",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BookDsl",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BookOtelo",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BookTivano",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BookVodafone",
                schema: "am",
                table: "Account",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Fnvoid",
                schema: "am",
                table: "Account",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Latitude",
                schema: "am",
                table: "Account",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Level",
                schema: "am",
                table: "Account",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<float>(
                name: "Longitude",
                schema: "am",
                table: "Account",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParentId",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RmsId",
                schema: "am",
                table: "Account",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Void",
                schema: "am",
                table: "Account",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vpkn",
                schema: "am",
                table: "Account",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookCable",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "BookCallya",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "BookDsl",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "BookOtelo",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "BookTivano",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "BookVodafone",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "Fnvoid",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "Latitude",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "Level",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "Longitude",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "ParentId",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "RmsId",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "Void",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "Vpkn",
                schema: "am",
                table: "Account");

            migrationBuilder.RenameColumn(
                name: "StatusCode",
                schema: "am",
                table: "Account",
                newName: "InternalId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true);
        }
    }
}
