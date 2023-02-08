/****** Object:  StoredProcedure [am].[sp_accountFilter]    Script Date: 06/02/2023 12:48:22 ******/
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
*******************************************************************************/
ALTER PROCEDURE [am].[sp_accountFilter]
	@needle		varchar(100),
	@status		varchar(2)		= null	,
	@region		varchar(100)	= null	,	
    @start		int				= 0		,
    @pageSize	int				= 10	,
	@all		int				= 0 output
AS
BEGIN
		/*
			declare @i int 
			exec am.sp_accountfilter '99', null, null, 0, 10, @i out
			print @i
		*/
		--;WITH t as 

        select 
			ROW_NUMBER() over(order by a.void) as p ,
			a.void	,
			a.id	,
			h.voidl1,
			h.voidl2
		into #t
		from am.[account] a
		inner join type.AccountStatusType	ast on ast.id = a.statusCode
		inner join type.AccountRegionType	art	on art.id = a.regionId
		inner join am.VAccountHierarchy		h	on h.void = a.void
		left outer join am.account			a2	on a2.void= a.parentId
		left outer join am.account			a1	on a1.void= a2.parentId
		where 
    			1 = 1 
    		and a.void like '%' + isnull(@needle, '') + '%'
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
		order by void;

    SELECT 
		id, void, voidl1, voidl2
	FROM #t 
	WHERE p between @start AND (@start + @pageSize);

	SELECT @all = count(*) from #t;
END
GO


