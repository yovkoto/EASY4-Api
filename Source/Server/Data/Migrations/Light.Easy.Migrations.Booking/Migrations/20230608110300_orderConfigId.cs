namespace Light.Easy.Migrations.Booking.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    public partial class orderConfigId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.DropTable(
            //    name: "Mnp",
            //    schema: "booking");

            migrationBuilder.DropPrimaryKey(
                table: "OrderConfig",
                name: "PK_OrderConfig",
                schema: "booking");

            migrationBuilder.DropColumn(
                table: "OrderConfig",
                name: "Id",
                schema: "booking");

            migrationBuilder.DropColumn(
                name: "Created",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.RenameColumn(
                name: "Code",
                schema: "booking",
                table: "OrderConfig",
                newName: "Surname");

            migrationBuilder.RenameColumn(
                name: "Changed",
                schema: "booking",
                table: "OrderConfig",
                newName: "PortingDate");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                schema: "booking",
                table: "OrderConfig",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "newid()");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderConfig",
                schema: "booking",
                table: "OrderConfig",
                column: "Id");

            migrationBuilder.AddColumn<string>(
                name: "ActivationCode",
                schema: "booking",
                table: "OrderConfig",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Birthday",
                schema: "booking",
                table: "OrderConfig",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "BusinessCustomer",
                schema: "booking",
                table: "OrderConfig",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancellationDate",
                schema: "booking",
                table: "OrderConfig",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ContractEndDate",
                schema: "booking",
                table: "OrderConfig",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomerId",
                schema: "booking",
                table: "OrderConfig",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DifferentCustomer",
                schema: "booking",
                table: "OrderConfig",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Firstname",
                schema: "booking",
                table: "OrderConfig",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Network",
                schema: "booking",
                table: "OrderConfig",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PortingConsent",
                schema: "booking",
                table: "OrderConfig",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PortingNumber",
                schema: "booking",
                table: "OrderConfig",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                schema: "booking",
                table: "OrderConfig",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SalutationId",
                schema: "booking",
                table: "OrderConfig",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TypeId",
                schema: "booking",
                table: "OrderConfig",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PortationNumberTypeId",
                schema: "booking",
                table: "Order",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PortationTypeId",
                schema: "booking",
                table: "Order",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                table: "OrderConfig",
                name: "PK_OrderConfig",
                schema: "booking");

            migrationBuilder.DropColumn(
                table: "OrderConfig",
                name: "Id",
                schema: "booking");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "booking",
                table: "OrderConfig",
                type: "uniqueidentifier",
                nullable: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderConfig",
                schema: "booking",
                table: "OrderConfig",
                column: "Id");

            migrationBuilder.DropColumn(
                name: "ActivationCode",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "Birthday",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "BusinessCustomer",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "CancellationDate",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "ContractEndDate",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "DifferentCustomer",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "Firstname",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "Network",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "PortingConsent",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "PortingNumber",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "Provider",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "SalutationId",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "TypeId",
                schema: "booking",
                table: "OrderConfig");

            migrationBuilder.DropColumn(
                name: "PortationNumberTypeId",
                schema: "booking",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "PortationTypeId",
                schema: "booking",
                table: "Order");

            migrationBuilder.RenameColumn(
                name: "Surname",
                schema: "booking",
                table: "OrderConfig",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "PortingDate",
                schema: "booking",
                table: "OrderConfig",
                newName: "Changed");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                schema: "booking",
                table: "OrderConfig",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                schema: "booking",
                table: "OrderConfig",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "Mnp",
                schema: "booking",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Birthday = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DifferentCustomer = table.Column<bool>(type: "bit", nullable: false),
                    Firstname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Network = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SalutationId = table.Column<int>(type: "int", nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mnp", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mnp_Order_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "booking",
                        principalTable: "Order",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Mnp_OrderId",
                schema: "booking",
                table: "Mnp",
                column: "OrderId",
                unique: true);
        }
    }
}
