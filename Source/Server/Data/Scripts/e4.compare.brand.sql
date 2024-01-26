/*
	preapre
*/

use otelo_dev;

/*
	1 - recreate
*/
declare @step int;
set @step = 1	/*recreate*/
	+ 2			/*correct types*/
	+ 4			/*add missing*/
	+ 8			/*missing*/
	+16			/*dev*/
	+0;
	
declare @t table
(
	changed datetime default getdate(),
	type varchar(100),
	text varchar(max),
	local int,
	remote int
);

if @step & 1 = 1
begin 
	print 'recreate'
	
	if not object_id('az_product') is null
		drop table az_product;

	select * into az_product from [EASY4PROD].[easy4_prod].epm.Product;
	alter table az_product add id1 int primary key  identity(1,1);
	alter table az_product drop column id;
	exec sp_rename 'az_product.id1', 'id'

	if not object_id('az_hardware') is null
		drop table az_hardware;

	select * into az_hardware from [EASY4PROD].[easy4_prod].epm.Hardware;
	alter table az_hardware add id1 int primary key  identity(1,1);
	alter table az_hardware drop column id;
	exec sp_rename 'az_hardware.id1', 'id'

	if not object_id('az_option') is null
		drop table az_option;

	select * into az_option from [EASY4PROD].[easy4_prod].epm.[option];
	alter table az_option add id1 int primary key  identity(1,1);
	alter table az_option drop column id;
	exec sp_rename 'az_option.id1', 'id'

	if not object_id('az_optionexclude') is null
		drop table az_optionexclude;

	select *
	into az_optionexclude
	from [EASY4PROD].[easy4_prod].epm.[optionexclude];

	if not object_id('az_productfamily') is null
		drop table az_productfamily;

	create table az_productfamily(id int primary key identity(1,1), name varchar(255), sort int, vvlhardware int);
	
	set identity_insert az_productfamily on;
	insert into az_productfamily(id, name, sort , vvlhardware ) 
	select 
		id, name, sort, vvlhardware
	from [EASY4PROD].[easy4_prod].epm.ProductFamily;

	set identity_insert az_productfamily off;


	if not object_id('az_producthardware') is null
		drop table az_producthardware;

	select *
	into az_producthardware
	from [EASY4PROD].[easy4_prod].epm.producthardware;
	delete from az_producthardware;
	
	alter table az_producthardware add id1 int primary key  identity(1,1);
	alter table az_producthardware drop column id;
	exec sp_rename 'az_producthardware.id1', 'id'

	if not object_id('az_optionmap') is null
		drop table az_optionmap;

	select *
	into az_optionmap
	from [EASY4PROD].[easy4_prod].epm.optionmap;
	delete from az_optionmap;
	alter table az_optionmap add id1 int primary key  identity(1,1);
	alter table az_optionmap drop column id;
	exec sp_rename 'az_optionmap.id1', 'id'
	
end;


if @step & 16 = 16 
begin 
	print 'dev'
	alter table az_producthardware drop column businessCases;
	alter table az_producthardware drop column activationType;
end 

if @step & 2 = 2
begin 
	print 'correct types'

	insert into az_productfamily(name) values('dummy 1');
	insert into az_productfamily(name) values('dummy 2');
	insert into az_productfamily(name) values('dummy 3');

	update t set 
		vvlHardware = s.vvl_vfhardware,
		sort		= s.sort,
		name		= s.name
	from az_productfamily t 
	inner join otelo_raw..epm_act_productfamily s on s.l_id = t.id;
end;

if @step & 4 = 4
begin 
	print 'add missing'

	print 'product'
	insert into az_product(brandId,[key],name,activationFee,monthlyFee, osfKey,familyId,businessCases,creditDebitType,changed, ActiveStatus,categoryId,ActivationTypeId,AgeValidation,CustomerTypeId, Sort,SortFocus)
	select 
		s.brand_id, s.l_key, s.name, s.activation_fee, s.monthly_fee,
		s.osf_id, s.family_id, s.businesscase_id, s.CreditDebit_id, getdate(),
		1, s.cat_id, s.activationtype_id, s.age_validation, s.customertype_id,
		s.sort, s.sort_focus
	from otelo_raw..epm_act_product s
	left outer join az_product t on t.[key] = s.l_key
	where t.id is null;

	print 'hardware'
	insert into az_hardware(brandId,[key],name,activationFee,monthlyFee, osfKey,ActiveStatus,Sort,HardwareOptions)
	select 
		s.brand_id, s.l_key, s.name, s.activation_fee, s.monthly_fee,
		s.osf_id, 1, s.sort, isnull(s.l_key_necessary, 0)
	from otelo_raw..epm_act_sub s
	left outer join az_hardware t on t.[key] = s.l_key
	where t.id is null;

	print 'option'
	insert into az_option(brandId,[key],name,activationFee,monthlyFee, osfKey,context,type,ActiveStatus,FamilyId, AgeValidation,Sort,RetailChannelId)
	select 
		s.brand_id, s.l_key, s.name, s.activation_fee, s.monthly_fee,
		s.osf_id, null, s.type_id, 1, s.family_id, 
		s.age_validation, s.sort, s.retailchannel_id
	from otelo_raw..epm_act_service s
	left outer join az_option t on t.[key] = s.l_key
	where t.id is null;

	print 'optionexclude'
	insert into az_optionexclude(optionid, excludeid)
	select distinct
		os.id, oe.id
	from otelo_raw..epm_act_service_exclude as e with(nolock)
	inner join otelo_raw..epm_act_service as ss on ss.l_id = e.service_id
	inner join otelo_raw..epm_act_service as se on se.l_id = e.exclude_service_id
	inner join az_option as os on os.[key] = ss.l_key
	inner join az_option as oe on oe.[key] = se.l_key
	where 
			1 = 1 
		and ss.brand_id = @brandId
		and se.brand_id = @brandId;

	select * from otelo_raw..epm_act_service_exclude;

	print 'producthardware'
	insert into az_producthardware(productId, hardwareId, activationTypeId, businessCaseId) 
	select 
		pt.id,
		st.id,
		s.activationtype_id,
		s.businesscase_id
	from otelo_raw..epm_act_product_sub s with(nolock)
	inner join otelo_raw..epm_act_product ps on ps.l_id = s.product_id 
	inner join otelo_raw..epm_act_sub ss on ss.l_id = s.sub_id
	inner join az_product pt on pt.[key] = ps.l_key collate database_Default and pt.brandid = ps.brand_id
	inner join az_hardware st on st.[key] = ss.l_key collate database_Default and st.brandid = ps.brand_id;
	select * from az_producthardware
	truncate table az_producthardware

	print 'ph option'
	insert into az_optionmap (productHardwareId, optionId, activationtypeId, businesscaseId, mandatory)
	select h.id, ot.id, pss.activationtype_id, pss.businesscase_id, pss.mandatory_id
	select count(*)
	from otelo_raw..epm_act_product_sub_service as pss with(nolock)
	inner join otelo_raw..epm_act_product_sub	 x on x.l_id = pss.product_sub_id
	inner join otelo_raw..epm_act_product		ps on ps.l_id = x.product_id 
	inner join otelo_raw..epm_act_sub			ss on ss.l_id = x.sub_id 
	inner join otelo_raw..epm_act_service		os on os.l_id = pss.service_id
	inner join az_product						pt on pt.[key] = ps.l_key collate database_Default and pt.brandid = ps.brand_id
	inner join az_Hardware						st on st.[key] = ss.l_key collate database_Default and st.brandid = ps.brand_id
	inner join az_option						ot on ot.[key] = os.l_key collate database_Default  and ot.brandid = ps.brand_id
	inner join az_producthardware				 h on h.productId = pt.id and h.hardwareId = st.id
	where ps.brand_id < 100;

	select * from az_product where not [key] in (select l_key from otelo_raw..epm_act_product);
	select * from otelo_raw..epm_act_product where name in ('Red Internet & Phone 50 Cable');
	select count(*) from az_product;
	select count(*) from otelo_Raw..epm_Act_product;

	select * from otelo_raw..epm_act_product_sub_service as pss
	inner join otelo_raw..epm_act_product_sub ps on ps.l_id = pss.product_sub_id;

	select distinct brand_id from otelo_raw..epm_act_sub

	select * from otelo_Raw..epm_Act_brand;
	select * from otelo_Raw..epm_act_product_sub_service;
	select * from otelo_Raw..epm_act_service where l_key = 'SO_SO';
	select count(*), l_key
	from otelo_Raw..epm_act_service 
	group by l_key
	order by count(*) desc;
end

if @step & 8 = 8
begin 
	print 'updates'

	print 'p.family'
	update t set 
		t.familyid = s.family_id
	from az_product t 
	inner join otelo_raw..epm_act_product s on s.l_key = t.[key]
	where t.familyid <> s.family_id;
end



/*
select * from az_product;
select * from az_hardware;
select * from az_option;
select * from az_productfamily;
select * from az_producthardware;

select * from otelo_Raw..epm_act_service;
select * from otelo_raw..epm_act_product_sub;
sp_help az_option;

*/
/*
	direct changes
*/
/*

set identity_insert epm.productFamily on;
insert into epm.productFamily(id, name) values(0, 'undefined')
set identity_insert epm.productFamily off;


alter table epm.productfamily add vvlHardware int not null default(0);

*/

/*
	EntitiyFramework
	ProductFamily + vvlHardware column
*/

/*
	removal
	alter table az_option frop column service_type_id;
	alter table az_producthardware drop coulmn businessCases;
	alter table az_producthardware drop coulmn activationType;

	addition
	alter table az_producthardware add CombineKeys int;
*/


/*
select * from [EASY4PROD].[easy4_prod].epm.Product;

select * from otelo_Raw..epm_act_product;

select * from otelo_raw..epm_act_product_category;

select * from otelo_raw..epm_act_productfamily;
select * from [EASY4PROD].[easy4_prod].epm.ProductFamily;
select * from [EASY4PROD].[easy4_prod].epm.Product;
select * from [EASY4PROD].[easy4_prod].epm.ProductHardware;


select 
	count(*),
	f.id,
	f.name
from [EASY4PROD].[easy4_prod].epm.product as p
left outer join [EASY4PROD].[easy4_prod].epm.ProductFamily f on f.id = p.familyid
group by f.id, f.name;

select * from otelo_Raw..epm_act_sub;
select * from [EASY4PROD].[easy4_prod].epm.hardware;
*/