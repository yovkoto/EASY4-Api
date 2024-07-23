using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Light.Easy.Migrations.Am.Migrations
{
    /// <inheritdoc />
    public partial class Add_Procedure_MessageFilter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"/****** Object:  StoredProcedure [am].[sp_messageFilter]    Script Date: 7/22/2024 3:09:27 PM ******/
    SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*****************************************************************************
** Desc: This procedure will filter messages according to given ctiteria
** Auth: ya
** Date: 2024-07-22
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-01-16  sm      v1
**  2   2023-01-23  sm      dynamic sort
**  3   2023-01-25  sm      pagination fixed 10/11
**  3   2023-01-26  sm      fix ordering
**  4   2023-03-28  sm      fitler with user
**  5   2023-07-22  ya      filtering logic acquired and adopted from am.sp_userFilter
*******************************************************************************/
CREATE PROCEDURE [am].[sp_messageFilter]
	@typeId		int				,
	@sort		varchar(max)	,
    @start		int = 0			,
    @pageSize	int = 10		,
	@all		int = 0 output
AS
BEGIN
		
		DECLARE @sql	varchar(max)

		DECLARE @t table (position int, id uniqueidentifier);

        SET @sql = 'select 
			ROW_NUMBER() over(order by getdate()) as position,
			m.id		
		from am.[Message] m
		where 
    			1 = 1 
			' + (case when isnull(@typeId, 0) > 0 then ' AND m.Typeid = ' + convert(varchar, @typeId) else '' end ) + '
			' + (case when isnull(@sort, '') <> '' then ' order by ' + @sort else '' end);

	
	INSERT @t exec(@sql);

	DELETE  FROM @t WHERE position < 0;

	SELECT @all = count(*) from @t;


    SELECT
		id -- MessageId
	FROM @t 
	WHERE position between @start AND (@start + (@pageSize - (case when @start = 0 then 0 else 1 end) ));
END
");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("if object_id('am.sp_userFilter') > 0 DROP PROC [am].[sp_messageFilter]");
        }
    }
}
