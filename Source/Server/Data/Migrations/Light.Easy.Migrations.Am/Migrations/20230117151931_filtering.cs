using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Light.Easy.Migrations.Am.Migrations
{
    public partial class filtering : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatusId",
                schema: "am",
                table: "Account");

            migrationBuilder.CreateTable(
                name: "AccountStatusType",
                schema: "type",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(2)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountStatusType", x => x.Id);
                });

            migrationBuilder.InsertData(table: "AccountStatusType", columns: new[] { "Id", "Name" }, values: new object[] { "AK", "Aktiv" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountStatusType", columns: new[] { "Id", "Name" }, values: new object[] { "OZ", "Ohne Zahlung" }, schema: "type");
            migrationBuilder.InsertData(table: "AccountStatusType", columns: new[] { "Id", "Name" }, values: new object[] { "MZ", "Mit Zahllung" }, schema: "type");

            migrationBuilder.CreateIndex(
                name: "IX_Account_StatusCode",
                schema: "am",
                table: "Account",
                column: "StatusCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Account_AccountStatusType_StatusCode",
                schema: "am",
                table: "Account",
                column: "StatusCode",
                principalSchema: "type",
                principalTable: "AccountStatusType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql(@"/*****************************************************************************
** Desc: This proz will filter users according to given ctiteria
** Auth: sm
** Date: 2023-01-16
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-01-16  sm      v1
*******************************************************************************/
CREATE PROCEDURE [am].[sp_userFilter]
	@needle		varchar(100),
	@status		int			,
	@type		int			,
    @start		int = 0		,
    @pageSize	int = 10	,
	@all		int = 0 output
AS
BEGIN
		--;WITH t as 

        select 
			ROW_NUMBER() over(order by u.username) as p ,
			u.id		,
			u.username	

		into #t
		from am.[user] u
		inner join type.UserStatusType		ust on ust.id = u.statusid
		inner join type.UserPositionType	upt	on upt.id = u.positionid
		left outer join am.account			a	on a.void = u.void
		left outer join am.[user]			man on man.id = u.ManagerId
		where 
    			1 = 1 
    		and u.username like '%' + isnull(@needle, '') + '%'
    		and 1 =
    		(
    			case 
    				when @status = 0			then 1 -- All in uu
    				when @status = u.statusid	then 1 -- Special status 
    				else 0							   -- otherwise reject
    			end
    		)
    		and 1 =
    		(
    			case 
    				when @type = 0				then 1 -- All in uu
    				when @type = u.typeId		then 1 -- Special status 
    				else 0							   -- otherwise reject
    			end
    		)
		order by username;

    SELECT 
		id	, username
	FROM #t 
	WHERE p between @start AND (@start + @pageSize);

	SELECT @all = count(*) from #t;
END");

            migrationBuilder.Sql(@"/*****************************************************************************
** Desc: This proz will filter accounts according to given ctiteria
** Auth: sm
** Date: 2023-01-17
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-01-17  sm      v1
*******************************************************************************/
CREATE PROCEDURE [am].[sp_accountFilter]
	@needle		varchar(100),
	@status		varchar(2)		= null	,
	@region		varchar(100)	= null	,	
    @start		int				= 0		,
    @pageSize	int				= 10	,
	@all		int				= 0 output
AS
BEGIN
		--;WITH t as 

        select 
			ROW_NUMBER() over(order by a.void) as p ,
			a.void,
			a.id
		into #t
		from am.[account] a
		inner join type.AccountStatusType	ast on ast.id = a.statusCode
		inner join type.AccountRegionType	art	on art.id = a.regionId
		left outer join am.account			a2	on a2.void = a.parentId
		left outer join am.account			a1	on a1.void = a2.parentId
		where 
    			1 = 1 
    		and a.void like '%' + isnull(@needle, '') + '%'
    		and 1 =
    		(
    			case 
    				when @status is null			then 1	-- all
    				when @status = a.statusCode		then 1	-- single
    				else 0									-- reject
    			end
    		)
    		and 1 =
    		(
    			case 
    				when @region is null			then 1	-- all
    				when @region = a.regionId		then 1	-- single
    				else 0									-- reject
    			end
    		)
		order by void;

    SELECT 
		id, void
	FROM #t 
	WHERE p between @start AND (@start + @pageSize);

	SELECT @all = count(*) from #t;
END");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Account_AccountStatusType_StatusCode",
                schema: "am",
                table: "Account");

            migrationBuilder.DropTable(
                name: "AccountStatusType",
                schema: "type");

            migrationBuilder.DropIndex(
                name: "IX_Account_StatusCode",
                schema: "am",
                table: "Account");

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                schema: "am",
                table: "Account",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("if object_id('am.sp_userFilter') > 0 DROP PROC [am].[sp_userFilter]");

            migrationBuilder.Sql("if object_id('am.sp_accountFilter') > 0 DROP PROC [am].[sp_accountFilter]");
        }
    }
}
