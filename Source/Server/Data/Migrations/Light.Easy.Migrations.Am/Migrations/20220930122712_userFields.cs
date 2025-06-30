namespace Light.Easy.Migrations.Am.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class userFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Changed",
                schema: "am",
                table: "User",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                schema: "am",
                table: "User",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsSuperuser",
                schema: "am",
                table: "User",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginDate",
                schema: "am",
                table: "User",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PositionId",
                schema: "am",
                table: "User",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PwTryBlocked",
                schema: "am",
                table: "User",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "PwTryBlockedTime",
                schema: "am",
                table: "User",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PwTryCounter",
                schema: "am",
                table: "User",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Void",
                schema: "am",
                table: "User",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Fon",
                schema: "am",
                table: "Account",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Changed",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "Created",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "IsSuperuser",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "LastLoginDate",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "PositionId",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "PwTryBlocked",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "PwTryBlockedTime",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "PwTryCounter",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "Void",
                schema: "am",
                table: "User");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "am",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "Fon",
                schema: "am",
                table: "Account");
        }
    }
}
