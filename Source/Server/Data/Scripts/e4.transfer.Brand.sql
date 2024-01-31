DECLARE @brandId int = 999;

/*	
	[easy4int].[easy4_test]
*/

select s.l_key, s.name, s.brand_id, o.[key]
from [sql1\sql1].[otelo_raw].dbo.epm_act_service s 
left outer join [easy4prod].[easy4_prod].epm.[option] o on o.[key] = s.l_key
where 
		1 = 1 
	and s.brand_id in (1, 100) 
	and s.l_key in (select part from otelo_raw.dbo.fn_split('MAILBOX;MESSAGE;NRDEFJA;SO_SO;YOUAGEVAL', ';'))
;

DELETE o
FROM [easy4int].[easy4_test].epm.[OptionMap] o
INNER JOIN [easy4int].[easy4_test].epm.productHardware ph on ph.id = o.productHardwareId
INNER JOIN [easy4int].[easy4_test].epm.Product p on p.id = ph.productId
where p.brandId = @brandId;

delete from [easy4int].[easy4_test].epm.[optionexclude] where OptionId in (select id from [easy4int].[easy4_test].epm.[option] where brandId = @brandId);
delete from [easy4int].[easy4_test].epm.[ProductHardware] where productId in (select id from [easy4int].[easy4_test].epm.product where brandId  = @brandId);
delete from [easy4int].[easy4_test].epm.[ProductProperty] where productId in (select id from [easy4int].[easy4_test].epm.product where brandId  = @brandId);
delete from [easy4int].[easy4_test].epm.[hardware] where brandId  = @brandId;
delete from [easy4int].[easy4_test].epm.[option] where brandId  = @brandId;
delete from [easy4int].[easy4_test].epm.product where brandId  = @brandId;

insert into [easy4int].[easy4_test].epm.product ([key], name, monthlyFee, activationFee, brandId, creditDebitType, familyId, changed, osfKey) 
select l_key, name, monthly_fee, activation_fee, @brandId, CreditDebit_id, family_id, getdate(), osf_id from [sql2\sql2].[otelo_raw].dbo.epm_act_product with(nolock) where brand_id = @brandId;

insert into [easy4int].[easy4_test].epm.hardware ([key], name, monthlyFee, activationFee, brandId, osfKey) 
select l_key, name, monthly_fee, activation_fee, @brandId, osf_id as OsfKey from [sql2\sql2].[otelo_raw].dbo.epm_Act_sub with(nolock) where brand_id = @brandId;

insert into [easy4int].[easy4_test].epm.[option] ([key], name, monthlyFee, activationFee, brandId, [type], osfKey) 
select l_key, name, monthly_fee, activation_fee, @brandId, type_id, osf_id from [sql2\sql2].[otelo_raw].dbo.epm_act_service with(nolock) where brand_id = @brandId;

insert into [easy4int].[easy4_test].epm.producthardware(productId, hardwareId, activationTypeId, businessCaseId) 
select 
	pt.id,
	st.id,
	s.activationtype_id,
	s.businesscase_id
from [sql2\sql2].[otelo_raw].dbo.epm_act_product_sub s with(nolock)
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_product ps on ps.l_id = s.product_id 
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_sub ss on ss.l_id = s.sub_id
inner join [easy4int].[easy4_test].epm.product pt on pt.[key] = ps.l_key collate database_Default
inner join [easy4int].[easy4_test].epm.Hardware st on st.[key] = ss.l_key collate database_Default
where ps.brand_id = @brandId;

insert into [easy4int].[easy4_test].epm.optionmap (productHardwareId, optionId, activationtypeId, businesscaseId, mandatory)
select h.id, ot.id, pss.activationtype_id, pss.businesscase_id, pss.mandatory_id
from [sql2\sql2].[otelo_raw].dbo.epm_act_product_sub_service as pss with(nolock)
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_product_sub x on x.l_id = pss.product_sub_id
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_product ps on ps.l_id = x.product_id 
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_sub ss on ss.l_id = x.sub_id
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_service os on os.l_id = pss.service_id
inner join [easy4int].[easy4_test].epm.product pt on pt.[key] = ps.l_key collate database_Default
inner join [easy4int].[easy4_test].epm.Hardware st on st.[key] = ss.l_key collate database_Default
inner join [easy4int].[easy4_test].epm.[option] ot on ot.[key] = os.l_key collate database_Default
inner join [easy4int].[easy4_test].epm.producthardware as h on h.productId = pt.id and h.hardwareId = st.id
where ps.brand_id = @brandId;

insert into [easy4int].[easy4_test].epm.optionexclude(optionId, excludeId)
select distinct
	os.id, oe.id
from [sql2\sql2].[otelo_raw].dbo.epm_act_service_exclude as e with(nolock)
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_service as ss on ss.l_id = e.service_id
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_service as se on se.l_id = e.exclude_service_id
inner join [easy4int].[easy4_test].epm.[option] as os on os.[key] = ss.l_key
inner join [easy4int].[easy4_test].epm.[option] as oe on oe.[key] = se.l_key
where 
		1 = 1 
	and ss.brand_id = @brandId
	and se.brand_id = @brandId;


/*
	2022-06-17
	sm 
	update hardware options
*/
if 1 = 0 
begin 
	--select * from otelo_raw..epm_act_sub;

	--select * from [easy4prod].[easy4_prod].epm.[hardware];

	update h set 
		h.hardwareoptions = isnull(s.l_key_necessary, 0)
	from [easy4prod].[easy4_prod].epm.[hardware] h 
	inner join otelo_raw..epm_act_sub s on s.[l_key] = h.[key];
end;

/*
	2022-06-17
	sm 
	copy optionrules
*/
if 1 = 0
begin 
	insert into [easy4prod].[easy4_prod].epm.[optionrule](optionid, removesoc, typeid)
	select 
		o.id, r.RemoveSOC, r.type_id
	from otelo_Raw..epm_service_rule r 
	inner join otelo_raw..epm_act_service s on s.l_key = r.service_id
	inner join [easy4prod].[easy4_prod].epm.[option] o on o.[key] = s.l_key;
end;

/*
	2022-06-17
	sm 
	copy service groups
*/
if 1 = 0 
begin 
	select * from [easy4prod].[easy4_prod].epm.[optiongroup];
	select * from [easy4prod].[easy4_prod].epm.[optionoptiongroup];

	delete from [easy4prod].[easy4_prod].epm.[optiongroup];
	delete from [easy4prod].[easy4_prod].epm.[optionoptiongroup];

	declare @p	varchar(100), 
			@b	int			, 
			@s	varchar(100), 
			@h	varchar(100), 
			@t	int			, 
			@sv varchar(100),
			@bc	int, 
			@at	int,
			@id int;

	declare gd cursor local for 
	select  
		g.brand_id, p.l_key, h.l_key, s.l_key, g.type_id, g.businesscase_id, g.activationtype_id, g.services
	from otelo_raw..epm_act_validation_group as g 
	left outer join otelo_raw..epm_act_product p on p.l_id = g.product_id
	left outer join otelo_raw..epm_act_sub h on h.l_id = g.sub_id
	left outer join otelo_raw..epm_act_service s on s.l_id = g.service_id
	
	open gd 
	fetch next from gd into @b, @p, @h, @s, @t, @bc, @at, @sv
	while @@FETCH_STATUS = 0
	begin
		print '---------------------'
		print @p
		print @h
		print @s
		insert into [easy4prod].[easy4_prod].epm.[optiongroup](BrandId, productid, hardwareid, optionid, typeid, businesscaseid, activationtypeid, changed)
		select 
			@b, p.id, h.id, o.id, @t, @bc, @at, getdate()
		from [easy4prod].[easy4_prod].epm.[brand] b 
		left outer join [easy4prod].[easy4_prod].epm.[product] p on p.[key] = @p
		left outer join [easy4prod].[easy4_prod].epm.[hardware] h on h.[key] = @h
		left outer join [easy4prod].[easy4_prod].epm.[option] o on o.[key] = @s
		where 
			1 = 1 
			and b.id = @b
			and (isnull(@p, '') <> '' or isnull(@s, '') <> '');

		if not @sv is null
		begin 
			select @id = max(id) from [easy4prod].[easy4_prod].epm.[optiongroup];

			insert into [easy4prod].[easy4_prod].epm.[optionoptiongroup](OptionGroupId, OptionId)
			select 
				@id, o.Id
			from otelo_Raw..fn_split(@sv, ';') as f 
			inner join otelo_raw..epm_act_service as s on s.l_id = cast(f.part as int)
			inner join [easy4prod].[easy4_prod].epm.[option] as o on o.[key] = s.l_key 

		end ;

		fetch next from gd into @b, @p, @h, @s, @t, @bc, @at, @sv
	end;

	close gd;
	deallocate gd;
end;


/*
	2022-06-17
	sm 
	copy service groups
*/
if 1 = 0 
begin 
	select * from [easy4prod].[easy4_prod].epm.[optionaction];

	delete from [easy4prod].[easy4_prod].epm.[optionaction];

	insert into [easy4prod].[easy4_prod].epm.[optionaction](optionid, targetid, actionid, changed)
	select 
		t1.id, t2.id, a.action_id, a.l_changed
	from otelo_Raw..epm_act_service_action as a 
	inner join otelo_raw..epm_act_service as s1 on s1.l_id = a.service_id
	inner join otelo_raw..epm_act_service as s2 on s2.l_id = a.target_id
	inner join [easy4prod].[easy4_prod].epm.[option] as t1 on t1.[key] = s1.l_key
	inner join [easy4prod].[easy4_prod].epm.[option] as t2 on t2.[key] = s2.l_key;
end;


/*
	2022-06-18
	sm 
	update retail channel
*/
if 1 = 0 
begin 
	update o set 
		o.retailchannelid = isnull(s.retailchannel_id, 0)
	from [easy4prod].[easy4_prod].epm.[option] o 
	inner join otelo_raw..epm_act_service s on s.l_key = o.[key]

	select * from otelo_raw..epm_act_service;
end;


/*
	2022-06-19
	sm 
	update sort focus, act type and customer type
*/
if 1 = 0 
begin 
	update o set 
		o.sortfocus = s.sort_focus,
		o.customerTypeId = s.customertype_id,
		o.ActivationTypeId = s.activationtype_id
	from [easy4prod].[easy4_prod].epm.[product] o 
	inner join otelo_raw..epm_act_product s on s.l_key = o.[key]

	select * from otelo_raw..epm_act_product;
end 

select * from otelo_Raw..epm_act_product

select p.model, 
case when json_value(p.model, '$.product_ui.ui_tooltip') is null then null when isjson(json_value(p.model, '$.product_ui.ui_tooltip')) = 1 then json_value(json_value(p.model, '$.product_ui.ui_tooltip'), '$.body') else null end as x,
p.l_key , b.name , json_value(p.model, '$.product_ui.ui_extra') as 'product.ui.extra', json_value(p.model, '$.product_ui.ui_blister') as 'product.ui.blister', json_value(p.model, '$.product_ui.ui_tooltip.type') as 'product.ui.tooltip.type', json_value(p.model, '$.product_ui.ui_tooltip.style') as 'product.ui.tooltip.style', json_value(p.model, '$.product_ui.ui_tooltip.body') as 'product.ui.tooltip.body', json_value(p.model, '$.product.i_product_offeringCode') as i_product_offeringCode, json_value(p.model, '$.product.i_productOfferingName') as i_productOfferingName, json_value(p.model, '$.product.i_priceName') as i_priceName, json_value(p.model, '$.product.i_priceType') as i_priceType, json_value(p.model, '$.product.v_productOfferingCode') as v_productOfferingCode, json_value(p.model, '$.product.v_productOfferingName') as v_productOfferingName, json_value(p.model, '$.product.v_priceName') as v_priceName, json_value(p.model, '$.product.v_priceType') as v_priceType, json_value(p.model, '$.product.productOfferingName') as productOfferingName, json_value(p.model, '$.product.minimum_contract_duration') as minimum_contract_duration, json_value(p.model, '$.availability.category') as 'product.ui.availability.category', json_value(p.model, '$.availability.description') as 'product.ui.availability.description'  
from otelo_raw..epm_act_product as p inner join otelo_raw..epm_act_brand b on b.l_id = p.brand_id  where ISJSON(p.model) = 1;


alter table epm.[product] add SortFocus int null;

select * from [easy4prod].[easy4_prod].epm.[hardwareproperty]
select * from [easy4prod].[easy4_prod].epm.[optionproperty] where propertyid = 21;
select * from [easy4prod].[easy4_prod].epm.[productproperty] where propertyid = 21;

delete from [easy4prod].[easy4_prod].epm.[productproperty] ;
delete from [easy4prod].[easy4_prod].epm.[hardwareproperty] ;
delete from [easy4prod].[easy4_prod].epm.[optionproperty] ;
delete from [easy4prod].[easy4_prod].epm.[propertytype] ;

select * from [easy4prod].[easy4_prod].epm.[propertytype];
select * from [easy4prod].[easy4_prod].epm.[brand];
select * from [easy4prod].[easy4_prod].epm.[product];
select * from [easy4prod].[easy4_prod].epm.[option];

alter table epm.[option] add RetailChannelId int not null default(0);


insert into [easy4prod].[easy4_prod].dbo.__EFMigrationsHistory(migrationid, productversion) values('20220619150224_productSortFocus','5.0.1');

select * 
from [easy4int].[easy4_test].dbo.__EFMigrationsHistory


alter table epm.product add constraint fk_product_family foreign key (familyid) references epm.productfamily;


set identity_insert epm.PropertyType off
insert into epm.PropertyType(id, parentid, name, type) values(1, NULL, 'Root', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(2, 1, 'Product', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(3, 2, 'Ordering', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(4, 3, 'i_product_offeringCode', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(5, 3, 'i_productOfferingName', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(6, 3, 'i_priceName', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(7, 3, 'i_priceType', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(8, 3, 'v_productOfferingCode', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(9, 3, 'v_productOfferingName', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(10, 3, 'v_priceName', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(11, 3, 'v_priceType', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(12, 3, 'productOfferingName', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(13, 3, 'minimum_contract_duration', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(14, 2, 'UI', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(15, 14, 'extra', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(16, 14, 'name', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(17, 14, 'blister', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(18, 14, 'tooltip', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(19, 18, 'type', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(20, 18, 'style', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(21, 18, 'body', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(22, 14, 'availability', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(23, 22, 'category', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(24, 22, 'description', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(25, 1, 'Option', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(26, 25, 'UI', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(27, 26, 'extra', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(28, 26, 'tooltip', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(29, 28, 'body', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(30, 26, 'name', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(31, 1, 'Hardware', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(32, 31, 'UI', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(33, 32, 'extra', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(34, 32, 'tooltip', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(35, 34, 'body', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(36, 32, 'name', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(37, 31, 'XML', 'Object');
insert into epm.PropertyType(id, parentid, name, type) values(38, 37, 'type', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(39, 37, 'subentionsIndicator', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(40, 37, 'serviceCode', 'String');
insert into epm.PropertyType(id, parentid, name, type) values(41, 37, 'rented', 'Boolean');
