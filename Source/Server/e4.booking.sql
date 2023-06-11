create proc [booking].[sp_removeProcess] 
	@id uniqueidentifier
as 
begin 
	delete from booking.[option] where productid in (select id from booking.product where orderid in (select id from booking.[order] where processid = @id));
	delete from booking.document where orderid in (select id from booking.[order] where processid = @id);
	delete from booking.product where orderid in (select id from booking.[order] where processid = @id);
	delete from booking.OrderConfig where orderid in (select id from booking.[order] where processid = @id);
	delete from booking.mnp where orderid in (select id from booking.[order] where processid = @id);
	delete from booking.[customer] where processid = @id;
	delete from booking.[order] where processid = @id;
	delete from booking.process where id = @id;
end;
GO

