namespace Light.Easy.Migrations.Booking.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class orderCustomers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customer_Process_ProcessId",
                schema: "booking",
                table: "Customer");

            migrationBuilder.DropIndex(
                name: "IX_Customer_ProcessId",
                schema: "booking",
                table: "Customer");

            migrationBuilder.DropColumn(
                name: "DifferentCustomer",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                schema: "booking",
                table: "Process",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AccessOwnerId",
                schema: "booking",
                table: "Order",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MnpCustomerId",
                schema: "booking",
                table: "Order",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Process_CustomerId",
                schema: "booking",
                table: "Process",
                column: "CustomerId",
                unique: true,
                filter: "[CustomerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Order_AccessOwnerId",
                schema: "booking",
                table: "Order",
                column: "AccessOwnerId",
                unique: true,
                filter: "[AccessOwnerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Order_MnpCustomerId",
                schema: "booking",
                table: "Order",
                column: "MnpCustomerId",
                unique: true,
                filter: "[MnpCustomerId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Customer_AccessOwnerId",
                schema: "booking",
                table: "Order",
                column: "AccessOwnerId",
                principalSchema: "booking",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Customer_MnpCustomerId",
                schema: "booking",
                table: "Order",
                column: "MnpCustomerId",
                principalSchema: "booking",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Process_Customer_CustomerId",
                schema: "booking",
                table: "Process",
                column: "CustomerId",
                principalSchema: "booking",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Order_Customer_AccessOwnerId",
                schema: "booking",
                table: "Order");

            migrationBuilder.DropForeignKey(
                name: "FK_Order_Customer_MnpCustomerId",
                schema: "booking",
                table: "Order");

            migrationBuilder.DropForeignKey(
                name: "FK_Process_Customer_CustomerId",
                schema: "booking",
                table: "Process");

            migrationBuilder.DropIndex(
                name: "IX_Process_CustomerId",
                schema: "booking",
                table: "Process");

            migrationBuilder.DropIndex(
                name: "IX_Order_AccessOwnerId",
                schema: "booking",
                table: "Order");

            migrationBuilder.DropIndex(
                name: "IX_Order_MnpCustomerId",
                schema: "booking",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                schema: "booking",
                table: "Process");

            migrationBuilder.DropColumn(
                name: "AccessOwnerId",
                schema: "booking",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "MnpCustomerId",
                schema: "booking",
                table: "Order");

            migrationBuilder.AddColumn<bool>(
                name: "DifferentCustomer",
                schema: "booking",
                table: "OrderConfig",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customer_ProcessId",
                schema: "booking",
                table: "Customer",
                column: "ProcessId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Customer_Process_ProcessId",
                schema: "booking",
                table: "Customer",
                column: "ProcessId",
                principalSchema: "booking",
                principalTable: "Process",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
