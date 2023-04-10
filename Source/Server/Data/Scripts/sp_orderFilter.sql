/****** Object:  StoredProcedure [shop].[sp_orderFilter]    Script Date: 10/04/2023 15:03:40 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

declare @a int;
exec [shop].[sp_orderFilter] 'smbo', null, null, 1, 10, @a out 
print @a;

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
ALTER PROCEDURE [shop].[sp_orderFilter]
	@user		varchar(100)			,
	@needle		varchar(100)			,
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
			ROW_NUMBER() over(order by a.id) as p ,
			a.id	as void	,
			o.id			
		into #t
		from shop.[Order] o 
		inner join am.[account]			a	on	a.id = o.Void
		
		where 
    			1 = 1 
    		and a.id like '%' + isnull(@needle, '') + '%'
    		and 1 =
    		(
    			case 
    				when @status is null or @status = '0'	then 1	-- all
    				when @status = o.StatusId				then 1	-- single
    				else 0									-- reject
    			end
    		)
		order by o.Created desc;

	declare @end int = @start + @pageSize

	if @start > 0
		set @end = @end - 1

    SELECT 
		t.id, t.void , cast(sum(isnull(op.amount, 0)) as int) as productsCount
	FROM #t as t 
	inner join shop.OrderProduct	op	on	op.orderid = t.id
	WHERE p between @start AND (@end)
	GROUP BY t.id, t.void;

	SELECT @all = count(*) from #t;
END
GO


