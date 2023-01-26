/****** Object:  StoredProcedure [am].[sp_userFilter]    Script Date: 26/01/2023 10:18:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


/*****************************************************************************
** Desc: This proz will filter users according to given ctiteria
** Auth: sm
** Date: 2023-01-16
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-01-16  sm      v1
**  2   2023-01-23  sm      dynamic sort
**  3   2023-01-25  sm      pagination fixed 10/11
**  3   2023-01-26  sm      fix ordering
*******************************************************************************/
ALTER PROCEDURE [am].[sp_userFilter]
	@needle		varchar(100),
	@status		int			,
	@type		int			,
	@sort		varchar(max),
    @start		int = 0		,
    @pageSize	int = 10	,
	@all		int = 0 output
AS
BEGIN
		DECLARE @sql varchar(max);
		/*
			debug

			declare @i int 
			exec am.sp_userFilter null, 0, 0, 'firstname desc', 0, 10, @i out 
			print @i
		*/
		--;WITH t as 
		declare @t table (p int, id uniqueidentifier, username varchar(255), statuscode varchar(5));
		--select -1 as p, newid() as id, '' as username, '' as statuscode into #t;

		--select * from #t;

        set @sql = 'select 
			ROW_NUMBER() over(order by getdate()) as p ,
			u.id		,
			u.username	,
			a.StatusCode
		from am.[user] u
		inner join type.UserStatusType			ust on ust.id = u.statusid
		inner join type.UserPositionType		upt	on upt.id = u.positionid
		left outer join am.account				a	on a.void = u.void
		left outer join am.[user]				man on man.id = u.ManagerId
		where 
    			1 = 1 
    		' + (case when isnull(@needle, '') <> '' then ' AND	u.username like ''%' + @needle + '%'' ' else '' end) + '
    		' + (case when isnull(@status, 0) > 0 then ' AND u.statusid = ' + convert(varchar, @status) else '' end ) + '
			' + (case when isnull(@type, 0) > 0 then ' AND u.typeid = ' + convert(varchar, @type) else '' end ) + '
			' + (case when isnull(@sort, '') <> '' then ' order by ' + @sort else '' end);

	--print '[' + convert(varchar, @start) + '][' + convert(varchar, @pageSize) + ']' 
	--print @sql

	insert @t exec(@sql);

	delete from @t where p < 0;

	SELECT @all = count(*) from @t;

    SELECT 
		id, username, statusCode
	FROM @t 
	WHERE p between @start AND (@start + (@pageSize - (case when @start = 0 then 0 else 1 end) ));
END
GO


select 
	row_number() over(order by getdate()) as p,
	username
from am.[user]