/****** Object:  StoredProcedure [am].[sp_accountFilter]    Script Date: 06/02/2023 12:48:22 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

/*****************************************************************************
** Desc: This proz will filter orders according to given ctiteria
** Auth: sm
** Date: 2023-02-08
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-02-08  sm      v1
*******************************************************************************/
CREATE PROCEDURE [shop].[sp_orderFilter]
	@needle		varchar(100),
	@status		varchar(2)		= null	,
    @start		int				= 0		,
    @pageSize	int				= 10	,
	@all		int				= 0 output
AS
BEGIN
		/*
			declare @i int 
			exec shop.sp_orderFilter '99', null, 0, 10, @i out
			print @i
		*/
		--;WITH t as 

        select 
			ROW_NUMBER() over(order by a.void) as p ,
			a.void	,
			o.id	
		into #t
		from shop.[Order] o 
		inner join am.[account] a on a.Void = o.Void
		where 
    			1 = 1 
    		and a.void like '%' + isnull(@needle, '') + '%'
    		and 1 =
    		(
    			case 
    				when @status is null or @status = '0'	then 1	-- all
    				when @status = o.StatusId				then 1	-- single
    				else 0									-- reject
    			end
    		)
		order by o.Created desc;

    SELECT 
		id, void 
	FROM #t 
	WHERE p between @start AND (@start + @pageSize);

	SELECT @all = count(*) from #t;
END
GO


