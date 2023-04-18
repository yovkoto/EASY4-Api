/*
update [easy4prod].[easy4_prod].am.[user] set password = 'sha1:1000:zU2WfxtREPtoF2NWSHHPVEdWdokR/uO1:YiAi/ioHLPXNlF0YrC9o2H1JEzF6TCsn' where username = '99999999-004';
*/

select * from otelo_Raw..product;
select * from otelo_Raw..order_product where l_id = 6140;
select * from otelo_Raw..order_product_details where product_id <> 40 order by l_changed desc;

select * from [easy4prod].[easy4_prod].shop.[order];
select * from [easy4prod].[easy4_prod].shop.[product];
select * from [easy4prod].[easy4_prod].shop.[orderproduct];
select * from [easy4prod].[easy4_prod].[type].[OrderStatusType];

update [easy4prod].[easy4_prod].shop.[product] set bookable = 1, available = 1;

/*
insert into [easy4prod].[easy4_prod].shop.[product](id, name, categoryid, creditdebitid, price) values(40, 'otelo Postpaid Triple Sim PU21', 0 ,0, 0);
*/

if 1 = 0
begin 
	if 1 = 0 
	begin 
		delete from [easy4prod].[easy4_prod].shop.[orderproduct];
		delete from [easy4prod].[easy4_prod].shop.[product];
		delete from [easy4prod].[easy4_prod].shop.[order];

		alter table [easy4prod].[easy4_prod].shop.[order] add e3_id int ;
	end;

	--insert into [easy4prod].[easy4_prod].shop.[product](id, name, categoryid, creditdebitid, price)
	select 
		l_id, name, 0, 0, 0,
		'insert into [easy4prod].[easy4_prod].shop.[product](id, name, categoryid, creditdebitid, price) values(' + convert(varchar, l_id) + ', ''' + name + ''', 0 ,0, 0);'
	from otelo_Raw..product p
	where l_id = 40;

	insert into [easy4prod].[easy4_prod].shop.[order]
	(
		CreatedBy, Changed, Created, StatusId, City, Nr, Street, zip, Void, VoidDelivery, Name, Text, e3_id
	)
	select 
		created_by_internal_id, l_changed, order_Date, order_status, delivery_city, '', delivery_street, delivery_zip, created_by_internal_id, delivery_internal_id, delivery_receiver, notes, convert(varchar, l_id)
	from otelo_raw..order_product 
	where l_changed >= '2022-01-01'

	insert into [easy4prod].[easy4_prod].shop.[orderproduct](orderid, amount, price, productid, totalprice)
	select o.id, d.amount, d.price, d.product_id, 0
	from otelo_raw..order_product_details d 
	inner join [easy4prod].[easy4_prod].shop.[order] o on o.e3_id = d.order_id
	where 
			1 = 1 
		and product_id = 40
	;
end;

select * 
from otelo_raw..order_product_details
order by l_id desc;

select 
	*
from otelo_raw..order_product op
inner join otelo_raw..order_product_details d on d.order_id = op.l_id 
inner join otelo_raw..product p on p.l_id = d.product_id
