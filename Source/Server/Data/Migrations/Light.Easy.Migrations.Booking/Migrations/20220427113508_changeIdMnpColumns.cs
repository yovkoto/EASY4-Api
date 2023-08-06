using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Booking.Migrations
{
    public partial class changeIdMnpColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropPrimaryKey(
              name: "PK_Mnp",
              table: "Mnp",
              schema: "booking");

            migrationBuilder.DropColumn(
              name: "Id",
              table: "Mnp",
              schema: "booking");

            migrationBuilder.AddColumn<Guid>(
              name: "Id",
              schema: "booking",
              table: "Mnp",
              type: "uniqueidentifier",
              nullable: false,
              defaultValueSql: "newid()").Annotation("ColumnOrder", 0);

            migrationBuilder.AddPrimaryKey(
                   name: "PK_Mnp",
                   table: "Mnp",
                   column: "Id",
                   schema: "booking"
                );
            // migrationBuilder.AddColumn<int>(
            //    name: "BusinessCaseId",
            //    schema: "booking",
            //    table: "Order",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            // migrationBuilder.AlterColumn<Guid>(
            //    name: "Id",
            //    schema: "booking",
            //    table: "Mnp",
            //    type: "uniqueidentifier",
            //    nullable: false,
            //    oldClrType: typeof(int),
            //    oldType: "int")
            //    .OldAnnotation("SqlServer:Identity", "1, 1");

            // migrationBuilder.AddColumn<DateTime>(
            //    name: "Changed",
            //    schema: "booking",
            //    table: "Mnp",
            //    type: "datetime2",
            //    nullable: true);

            // migrationBuilder.AddColumn<DateTime>(
            //    name: "Created",
            //    schema: "booking",
            //    table: "Mnp",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropPrimaryKey(
               name: "PK_Mnp",
               schema: "booking",
               table: "Mnp");

            migrationBuilder.DropColumn(
              name: "Id",
              schema: "booking",
              table: "Mnp");

            migrationBuilder.AddColumn<int>(
              name: "Id",
              schema: "booking",
              table: "Mnp",
              type: "int",
              nullable: false
              ).Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                  name: "PK_Mnp",
                  table: "Mnp",
                  column: "Id",
                  schema: "booking"
               );
            // migrationBuilder.DropColumn(
            //    name: "BusinessCaseId",
            //    schema: "booking",
            //    table: "Order");

            // migrationBuilder.DropColumn(
            //    name: "Changed",
            //    schema: "booking",
            //    table: "Mnp");

            // migrationBuilder.DropColumn(
            //    name: "Created",
            //    schema: "booking",
            //    table: "Mnp");

            // migrationBuilder.AlterColumn<int>(
            //    name: "Id",
            //    schema: "booking",
            //    table: "Mnp",
            //    type: "int",
            //    nullable: false,
            //    oldClrType: typeof(Guid),
            //    oldType: "uniqueidentifier")
            //    .Annotation("SqlServer:Identity", "1, 1");
        }
    }
}
