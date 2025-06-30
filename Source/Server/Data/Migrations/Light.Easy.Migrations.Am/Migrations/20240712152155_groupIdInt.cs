using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Light.Easy.Migrations.Am.Migrations
{
    /// <inheritdoc />
    public partial class groupIdInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Message_Group_GroupId",
                schema: "am",
                table: "Message");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupMembership_Group_GroupId",
                schema: "am",
                table: "GroupMembership");

            migrationBuilder.DropIndex(
                name: "IX_Message_GroupId",
                schema: "am",
                table: "Message");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Group",
                schema: "am",
                table: "Group");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GroupMembership",
                schema: "am",
                table: "GroupMembership");

            migrationBuilder.DropColumn(
                name: "GroupId",
                schema: "am",
                table: "Message");

            migrationBuilder.DropColumn(
                name: "GroupId",
                schema: "am",
                table: "GroupMembership");

            migrationBuilder.DropColumn(
              name: "Id",
              schema: "am",
              table: "Group");

            migrationBuilder.AddColumn<int>(
                name: "ContentTypeId",
                schema: "am",
                table: "Message",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "am",
                table: "Group",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                schema: "am",
                table: "Message",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                schema: "am",
                table: "GroupMembership",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Void",
                schema: "am",
                table: "GroupMembership",
                type: "nvarchar(31)",
                nullable: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Group",
                schema: "am",
                table: "Group",
                columns: new[] { "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_GroupMembership",
                schema: "am",
                table: "GroupMembership",
                columns: new[] { "GroupId", "Void" });

            migrationBuilder.AddForeignKey(
                name: "FK_GroupMembership_Group_GroupId",
                table: "GroupMembership",
                schema: "am",
                column: "GroupId",
                principalSchema: "am",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Message_Group_GroupId",
                table: "Message",
                schema: "am",
                column: "GroupId",
                principalSchema: "am",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.CreateIndex(
                name: "IX_Message_GroupId",
                schema: "am",
                table: "Message",
                column: "GroupId");

            //migrationBuilder.AlterColumn<int>(
            //    name: "Id",
            //    schema: "am",
            //    table: "Group",
            //    type: "int",
            //    nullable: false,
            //    oldClrType: typeof(Guid),
            //    oldType: "uniqueidentifier")
            //    .Annotation("SqlServer:Identity", "1, 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentTypeId",
                schema: "am",
                table: "Message");

            migrationBuilder.AlterColumn<Guid>(
                name: "GroupId",
                schema: "am",
                table: "Message",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<Guid>(
                name: "GroupId",
                schema: "am",
                table: "GroupMembership",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                schema: "am",
                table: "Group",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");
        }
    }
}
