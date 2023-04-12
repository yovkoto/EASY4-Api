/****** Object:  StoredProcedure [am].[sp_accountFilter]    Script Date: 10/04/2023 15:24:19 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

/*****************************************************************************
** Desc: This proz will filter accounts according to given ctiteria
** Auth: sm
** Date: 2023-01-17
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-01-17  sm      v1
**  2   2023-02-05  sm      hierarchy added
**  3   2023-02-21  sm      user account filter
**  4   2023-03-27  sm      account.id switched
*******************************************************************************/
ALTER PROCEDURE [am].[sp_accountFilter]
	@user		varchar(100)			,
	@needle		varchar(100)			,
	@status		varchar(2)		= null	,
	@region		varchar(100)	= null	,	
    @start		int				= 0		,
    @pageSize	int				= 10	,
	@all		int				= 0 output
AS
BEGIN
		/*
			declare @i int 
			exec am.sp_accountfilter 'sm--hl', '99', null, null, 0, 10, @i out
			print @i
		*/
		--;WITH t as 

		declare @t table (id varchar(16));

		-- append by admin
		insert into @t(id)
		select a.id
		from am.Account a
		inner join am.UserAccountFilter f on f.AccountFilterTypeId = 4
		inner join am.[User] u on u.id = f.userid
		where 
			1 = 1 
			and f.AccountFilterTypeId = 4
			and u.Username = @user;

		-- append by controllerid
		insert into @t(id)
		select a.id
		from am.Account a
		inner join am.UserAccountFilter f on f.FilterValue = a.ControllerId
		inner join am.[User] u on u.id = f.userid
		left outer join @t t on t.id = a.Id
		where 
			1 = 1 
			and t.id is null
			and f.AccountFilterTypeId = 1
			and u.Username = @user;

		-- append by region
		insert into @t(id)
		select a.id
		from am.Account a
		inner join am.UserAccountFilter f on f.FilterValue = a.RegionId
		inner join am.[User] u on u.id = f.userid
		left outer join @t t on t.id = a.Id
		where 
			1 = 1 
			and t.id is null
			and f.AccountFilterTypeId = 3
			and u.Username = @user;

		-- append by user substitution
		insert into @t(id)
		select a.id
			from am.Account a
			inner join am.UserAccountFilter f on f.FilterValue = a.ControllerId
			inner join am.[User] u on u.id = f.userid
			inner join am.UserSubstitution s on s.TargetId = u.Id 
		where
			1 = 1
			and f.AccountFilterTypeId = 1
			and getdate() >= s.[From] and getdate() <= s.[To]
		
        select 
			ROW_NUMBER() over(order by a.id) as p	,
			a.id									,
			h.voidl1								,
			h.voidl2
		into #t
		from am.[account] a
		inner join @t						t	on t.id		= a.Id
		inner join type.AccountStatusType	ast on ast.id	= a.statusCode
		inner join type.AccountRegionType	art	on art.id	= a.regionId
		inner join am.VAccountHierarchy		h	on h.id		= a.id
		left outer join am.account			a2	on a2.id	= a.parentId
		left outer join am.account			a1	on a1.id	= a2.parentId
		where 
    			1 = 1 
    		and a.id like '%' + isnull(@needle, '') + '%'
    		and 1 =
    		(
    			case 
    				when @status is null or @status = '0'	then 1	-- all
    				when @status = a.statusCode				then 1	-- single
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
		order by a.id;

    SELECT 
		id, voidl1, voidl2
	FROM #t 
	WHERE p between @start AND (@start + @pageSize);

	SELECT @all = count(*) from #t;
END
GO


