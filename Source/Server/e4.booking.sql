-- ==========================================================================================
-- Author:      sm
-- Create date: 2023-o6-01
-- Description: Will remove whole process incl ortders etc.
-- ==========================================================================================
-- Change History
-- ==========================================================================================
-- PR   Date	    Author  Description	
-- --   --------   -------   ------------------------------------
-- 1    2023-06-01  sm      v1
-- 2    2023-06-28  sm      logic for model field, vpkn etc.
-- 3    2023-06-28  sm      evn + payment added, ident + consent
-- ==========================================================================================
ALTER proc [booking].[sp_removeProcess] 
	@id uniqueidentifier
as 
begin 
	delete from booking.[option] where productid in (select id from booking.product where orderid in (select id from booking.[order] where processid = @id));
	delete from booking.document where orderid in (select id from booking.[order] where processid = @id);
	delete from booking.payment where CustomerId in (select id from booking.[customer] where processid = @id);
	delete from booking.evn where CustomerId in (select id from booking.[customer] where processid = @id);
	delete from booking.identification where CustomerId in (select id from booking.[customer] where processid = @id);
	delete from booking.consent where CustomerId in (select id from booking.[customer] where processid = @id);
	delete from booking.[contract] where orderid in (select id from booking.[order] where processid = @id);
	delete from booking.product where orderid in (select id from booking.[order] where processid = @id);
	delete from booking.OrderConfig where orderid in (select id from booking.[order] where processid = @id);
	delete from booking.mnp where orderid in (select id from booking.[order] where processid = @id);
	delete from booking.[customer] where processid = @id;
	delete from booking.[order] where processid = @id;
	delete from booking.process where id = @id;
end;
GO