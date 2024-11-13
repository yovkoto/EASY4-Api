using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Light.Easy.Migrations.Am.Migrations
{
    /// <inheritdoc />
    public partial class Edit_Proc_amsp_accountQuery_Include_Needle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"/*****************************************************************************
** Desc: This proz will query accounts according to given ctiteria
** Auth: sm
** Date: 2023-04-03
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-04-03  sm      v1
**  2   2024-11-13  ya      v2
*******************************************************************************/
ALTER PROCEDURE [am].[sp_accountQuery]
	@user       VARCHAR(100),
    @needle     VARCHAR(100) = '',
    @sort       VARCHAR(100),
    @query      VARCHAR(MAX),
    @start      INT = 0,
    @pageSize   INT = 10,
    @all        INT = 0 OUTPUT
AS
BEGIN
    DECLARE @sql        VARCHAR(MAX),
            @uid        UNIQUEIDENTIFIER,
            @ut         INT,
            @up         INT,
            @fv         VARCHAR(100),
            @i          INT;

    -- Default @query if it is NULL
    IF @query IS NULL
        SET @query = '1 = 1';
    -- Retrieve user details
    SELECT 
        @uid = id,
        @ut = typeId,
        @up = positionId
    FROM am.[user] u
    WHERE username = @user;

    -- Create a temporary table to store query results
    DECLARE @t TABLE (p INT, id VARCHAR(16), voidl1 VARCHAR(16), voidl2 VARCHAR(16));

    -- Construct the SQL query
    SET @sql = '
        SELECT 
            ROW_NUMBER() OVER(ORDER BY a.id) AS p,
            a.id,
            h.voidl1,
            h.voidl2
        FROM am.[account] a
        INNER JOIN am.AccountProperties pp ON pp.id = a.id
        INNER JOIN type.AccountStatusType ast ON ast.id = a.statusCode
        INNER JOIN type.AccountRegionType art ON art.id = a.regionId
        INNER JOIN am.VAccountHierarchy h ON h.id = a.id
        LEFT OUTER JOIN am.account a2 ON a2.id = a.parentId
        LEFT OUTER JOIN am.account a1 ON a1.id = a2.parentId
        WHERE 1 = 1
		' + CASE WHEN @needle is null OR @needle = '' 
				THEN ''
				ELSE 'AND (
					a.id LIKE ''%' + ISNULL(@needle, '') + '%''
					OR a.name LIKE ''%' + ISNULL(@needle, '') + '%''
					OR a.street LIKE ''%' + ISNULL(@needle, '') + '% ''
					OR a.city LIKE ''%' + ISNULL(@needle, '') + '%''
					OR a.zip LIKE ''%' + ISNULL(@needle, '') + '%''
					OR h.voidl1 LIKE ''%' + ISNULL(@needle, '') + '%''
					OR h.voidl2 LIKE ''%' + ISNULL(@needle, '') + '%''
				)'
			END

		+ CASE WHEN @query is null OR @query = '' 
				THEN ''
				ELSE 'AND '  + @query 
			END +
        'ORDER BY a.id';
		print @sql

	insert @t exec(@sql);

    SELECT 
		id, voidl1, voidl2
	FROM @t 
	WHERE p between @start AND (@start + @pageSize);

	SELECT @all = count(*) from @t;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER PROCEDURE [am].[sp_accountQuery]
	@user		varchar(100)			,
	@sort		varchar(100)			,
	@query		varchar(max)			,
    @start		int				= 0		,
    @pageSize	int				= 10	,
	@all		int				= 0 output
AS
BEGIN
		/*
			declare @i int 
			exec am.sp_accountQuery 'sm', null, 'TanAuthExCustomer = 1', 0, 111110, @i out
			print @i
		*/
		--;WITH t as 

	DECLARE @sql	varchar(max)		,
			@uid	uniqueidentifier	,
			@ut		int					, -- user type
			@up		int					, -- position
			@fv		varchar(100)		, -- filter value
			@i		int			;

	select 
		@uid= id			,
		@ut	= typeId		,
		@up	= positionId	
	from am.[user] u 
	where username = @user;

	declare @t table (p int, id varchar(16), voidl1 varchar(16), voidl2 varchar(16));

    set @sql = 'select 
		ROW_NUMBER() over(order by a.id) as p	,
		a.id									,
		h.voidl1								,
		h.voidl2
	from am.[account] a
	inner join am.AccountProperties		pp	on pp.id	= a.id 
	inner join type.AccountStatusType	ast on ast.id	= a.statusCode
	inner join type.AccountRegionType	art	on art.id	= a.regionId
	inner join am.VAccountHierarchy		h	on h.id		= a.id
	left outer join am.account			a2	on a2.id	= a.parentId
	left outer join am.account			a1	on a1.id	= a2.parentId
	where 
    		1 = 1 
		AND ' + @query + '
	order by a.id';

	print @sql

	insert @t exec(@sql);

    SELECT 
		id, voidl1, voidl2
	FROM @t 
	WHERE p between @start AND (@start + @pageSize);

	SELECT @all = count(*) from @t;
END");
        }
    }
}
