using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Light.Easy.Migrations.Scim.Migrations
{
    public partial class AddMembershipAccessRightAccountTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) ensure the schema
            migrationBuilder.EnsureSchema(name: "scim");

            // 2) create Account
            migrationBuilder.CreateTable(
                name: "Account",
                schema: "scim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                                        .Annotation("SqlServer:Identity", "1, 1"),
                    U_ID = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EXTERNAL_ID = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    USER_ID = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    LAST_NAME = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    FIRST_NAME = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    MIDDLE_NAME = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    JOB_TITLE = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    USER_TYPE = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    STATUS = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    LOCKED = table.Column<bool>(type: "bit", nullable: true),
                    PASSWORD = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    EMAIL = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PHONENUMBER = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    MANAGER = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PARTNER_MANAGER = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    OU_SHORT = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    OU_LONG = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    DIVISION = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    ORGANIZATION = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    DEPARTMENT = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Changed = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Account", x => x.Id);
                    table.UniqueConstraint("AK_Account_U_ID", x => x.U_ID);
                    table.UniqueConstraint("AK_Account_EXTERNAL_ID", x => x.EXTERNAL_ID);
                });

            // 3) create AccessRight
            migrationBuilder.CreateTable(
                name: "AccessRight",
                schema: "scim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                                        .Annotation("SqlServer:Identity", "1, 1"),
                    AR_ID = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    AccessRightName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Changed = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessRight", x => x.Id);
                    table.UniqueConstraint("AK_AccessRight_AR_ID", x => x.AR_ID);
                    table.UniqueConstraint("AK_AccessRight_Name", x => x.AccessRightName);
                });

            // 4) create Membership
            migrationBuilder.CreateTable(
                name: "Membership",
                schema: "scim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                                    .Annotation("SqlServer:Identity", "1, 1"),
                    M_U_ID = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    M_AR_ID = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    AccessRightId = table.Column<int>(type: "int", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Changed = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Membership", x => x.Id);

                    table.ForeignKey(
                        name: "FK_Membership_Account_Id_Int",
                        column: x => x.AccountId,
                        principalSchema: "scim",
                        principalTable: "Account",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    table.ForeignKey(
                        name: "FK_Membership_AccessRight_Id_Int",
                        column: x => x.AccessRightId,
                        principalSchema: "scim",
                        principalTable: "AccessRight",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    table.ForeignKey(
                        name: "FK_Membership_Account_U_ID",
                        column: x => x.M_U_ID,
                        principalSchema: "scim",
                        principalTable: "Account",
                        principalColumn: "U_ID",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_Membership_AccessRight_AR_ID",
                        column: x => x.M_AR_ID,
                        principalSchema: "scim",
                        principalTable: "AccessRight",
                        principalColumn: "AR_ID",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Membership", schema: "scim");
            migrationBuilder.DropTable(name: "AccessRight", schema: "scim");
            migrationBuilder.DropTable(name: "Account", schema: "scim");
        }
    }
}
