namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class orderConfigIdMulti : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderConfig",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                table: "OrderConfig",
                name: "Id",
                schema: "booking");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "booking",
                table: "OrderConfig",
                type: "int",
                nullable: false);

            migrationBuilder.DropColumn(
                name: "ActivationCode",
                schema: "booking",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Imei",
                schema: "booking",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Msisdn",
                schema: "booking",
                table: "Order");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderConfig",
                schema: "booking",
                table: "OrderConfig",
                columns: new[] { "Id", "OrderId" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderConfig",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                schema: "booking",
                table: "OrderConfig",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "ActivationCode",
                schema: "booking",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Imei",
                schema: "booking",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Msisdn",
                schema: "booking",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderConfig",
                schema: "booking",
                table: "OrderConfig",
                column: "Id");
        }
    }
}
