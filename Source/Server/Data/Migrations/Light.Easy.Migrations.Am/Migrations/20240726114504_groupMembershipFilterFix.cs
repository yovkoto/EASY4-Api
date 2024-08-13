using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Light.Easy.Migrations.Am.Migrations
{
    /// <inheritdoc />
    public partial class groupMembershipFilterFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"/****** Object:  StoredProcedure [am].[sp_groupMembershipFilter]    Script Date: 7/26/2024 2:34:58 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*****************************************************************************
** Desc: This proc will filter groupMemberships according to given ctiteria
** Auth: td
** Date: 2024-07-26
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2024-07-26  td      v1
*******************************************************************************/
ALTER PROCEDURE [am].[sp_groupMembershipFilter]
	@needle		varchar(100)	,
	@groupId	int				,
	@sort		varchar(max)	,
    @start		int = 0			,
    @pageSize	int = 10		,
	@all		int = 0 output
AS
BEGIN
	DECLARE @sql	varchar(max)

	DECLARE @t table (position int, id int);

        SET @sql = 'select 
			ROW_NUMBER() over(order by getdate()) as position,
			gm.id		
		from am.[GroupMembership] gm
		where 
    			1 = 1 
			' + (case when isnull(@needle, '') <> '' then ' AND	gm.Void like ''%' + @needle + '%'' ' else '' end) + '
			' + (case when isnull(@groupId, 0) > 0 then ' AND gm.GroupId = ' + convert(varchar, @groupId) else '' end ) + '
			' + (case when isnull(@sort, '') <> '' then ' order by ' + @sort else '' end);

	
	INSERT @t exec(@sql);

	DELETE  FROM @t WHERE position < 0;

	SELECT @all = count(*) from @t;

    SELECT 
		id
	FROM @t 
	WHERE position between @start AND (@start + (@pageSize - (case when @start = 0 then 0 else 1 end) ));
END

");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("if object_id('am.sp_groupMembershipFilter') > 0 DROP PROC [am].[sp_groupMembershipFilter]");
        }
    }
}
