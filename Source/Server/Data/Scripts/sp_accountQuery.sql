/****** Object:  StoredProcedure [am].[sp_accountFilter]    Script Date: 03/04/2023 19:56:34 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

select 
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
		AND TanAuthExCustomer = 1
	order by a.id

update am.AccountProperties set TanAuthExCustomer  = 1, TanAuthDateSet = DateAdd(d, ROUND(DateDiff(d, '2020-01-01', '2023-12-31') * RAND(CHECKSUM(NEWID())), 0), DATEADD(second,CHECKSUM(NEWID()) % 48000, '2020-01-01')) where id in 
(select top 500 id from am.account order by newid());
update am.AccountProperties set TanAuthExCustomer  = 1 where id = '99999999';

/*****************************************************************************
** Desc: This proz will query accounts according to given ctiteria
** Auth: sm
** Date: 2023-04-03
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-04-03  sm      v1
*******************************************************************************/
ALTER PROCEDURE [am].[sp_accountQuery]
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
END
GO


