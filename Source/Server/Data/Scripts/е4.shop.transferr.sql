/*
update [easy4int].[easy4_test].am.[user] set password = 'sha1:1000:zU2WfxtREPtoF2NWSHHPVEdWdokR/uO1:YiAi/ioHLPXNlF0YrC9o2H1JEzF6TCsn' where username = '99999999-004';
*/

select * from otelo_Raw..product;
select * from otelo_Raw..order_product where l_id = 6140;
select * from otelo_Raw..order_product_details where product_id <> 40 order by l_changed desc;

select * from [easy4int].[easy4_test].shop.[order];
select * from [easy4int].[easy4_test].shop.[product];
select * from [easy4int].[easy4_test].shop.[orderproduct];

if 1 = 0
begin 
	if 1 = 0 
	begin 
		delete from [easy4int].[easy4_test].shop.[orderproduct];
		delete from [easy4int].[easy4_test].shop.[product];
		delete from [easy4int].[easy4_test].shop.[order];
	end;

	insert into [easy4int].[easy4_test].shop.[product]
	(
		id, name
	)
	select 
		l_id, name
	from otelo_Raw..product p

	insert into [easy4int].[easy4_test].shop.[order]
	(
		id, 
	)
	select 
	from otelo_raw..

end;

