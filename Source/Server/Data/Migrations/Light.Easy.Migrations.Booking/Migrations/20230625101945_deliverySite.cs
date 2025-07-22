namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;
    using System;

    public partial class deliverySite : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Order_Process_ProcessId",
                schema: "booking",
                table: "Order");

            migrationBuilder.AlterColumn<Guid>(
                name: "ProcessId",
                schema: "booking",
                table: "Order",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tel",
                schema: "booking",
                table: "InstallationSite",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CallbackTime",
                schema: "booking",
                table: "DeliverySite",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveryDate",
                schema: "booking",
                table: "DeliverySite",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tel",
                schema: "booking",
                table: "DeliverySite",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Process_ProcessId",
                schema: "booking",
                table: "Order",
                column: "ProcessId",
                principalSchema: "booking",
                principalTable: "Process",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Order_Process_ProcessId",
                schema: "booking",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Tel",
                schema: "booking",
                table: "InstallationSite");

            migrationBuilder.DropColumn(
                name: "CallbackTime",
                schema: "booking",
                table: "DeliverySite");

            migrationBuilder.DropColumn(
                name: "DeliveryDate",
                schema: "booking",
                table: "DeliverySite");

            migrationBuilder.DropColumn(
                name: "Tel",
                schema: "booking",
                table: "DeliverySite");

            migrationBuilder.AlterColumn<Guid>(
                name: "ProcessId",
                schema: "booking",
                table: "Order",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Process_ProcessId",
                schema: "booking",
                table: "Order",
                column: "ProcessId",
                principalSchema: "booking",
                principalTable: "Process",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
