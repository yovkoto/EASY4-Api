/*
	preapre
*/

use otelo_dev;

/*
	1 - recreate

	[EASY4PROD ].[easy4_prod].epm.Product;

	[EASY4INT ].[easy4_test].epm.Product;

	!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
	-- azure backup
	create schema bak;
	select * from bak.epm_product;
	
	if not object_id('bak.epm_product') is null drop table bak.epm_product;
	if not object_id('bak.epm_hardware') is null drop table bak.epm_hardware;
	if not object_id('bak.epm_option') is null drop table bak.epm_option;
	if not object_id('bak.epm_optionexclude') is null drop table bak.epm_optionexclude;
	if not object_id('bak.epm_ProductFamily') is null drop table bak.epm_ProductFamily;
	if not object_id('bak.epm_Producthardware') is null drop table bak.epm_Producthardware;
	if not object_id('bak.epm_optionmap') is null drop table bak.epm_optionmap;

	select * into bak.epm_product			from epm.product;
	select * into bak.epm_hardware			from epm.hardware;
	select * into bak.epm_option			from epm.[option];
	select * into bak.epm_optionexclude		from epm.optionexclude;
	select * into bak.epm_ProductFamily		from epm.ProductFamily;
	select * into bak.OptionFamily			from epm.OptionFamily;
	select * into bak.epm_Producthardware	from epm.Producthardware;
	select * into bak.epm_optionmap			from epm.optionmap;
	!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

*/

raiserror('dont run further', 20, -1) with log;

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

	select * into az_product from [EASY4INT].[easy4_test].epm.Product;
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
	from [EASY4INT].[easy4_test].epm.ProductFamily;
	set identity_insert az_productfamily off;

	if not object_id('az_producthardware') is null
		drop table az_producthardware;

	select *
	into az_producthardware
	from [EASY4INT].[easy4_test].epm.Producthardware;

	alter table az_producthardware add id1 int primary key  identity(1,1);
	alter table az_producthardware drop column id;
	exec sp_rename 'az_producthardware.id1', 'id'

	if not object_id('az_optionmap') is null
		drop table az_optionmap;

	select *
	into az_optionmap
	from [EASY4PROD].[easy4_prod].epm.optionmap;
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
	inner join az_option as os on os.[key] = ss.l_key and os.brandid = ss.brand_id
	inner join az_option as oe on oe.[key] = se.l_key and oe.brandid = se.brand_id
	left outer join 
	(
		select optionId, excludeId from az_optionexclude
	) as src on src.optionId = os.id and src.excludeid = oe.id
	where 
				1 = 1
			and src.optionid is null;
	
	/*
	select * from az_option where id = 254;
	select * from az_optionexclude where optionid = 254;
	select * from otelo_raw..epm_act_service_exclude where service_id = 7;
	select * from otelo_Raw..epm_act_service where l_key = 'PAMUSIC';
	*/

	print 'producthardware'
	insert into az_producthardware(productId, hardwareId, activationTypeId, businessCaseId, CombineKeys) 
	select 
		pt.id,
		st.id,
		s.activationtype_id,
		s.businesscase_id,
		isnull(s.combine_prod_sub_keys, 0)
	from otelo_raw..epm_act_product_sub s with(nolock)
	inner join otelo_raw..epm_act_product ps on ps.l_id = s.product_id 
	inner join otelo_raw..epm_act_sub ss on ss.l_id = s.sub_id
	inner join az_product pt on pt.[key] = ps.l_key collate database_Default and pt.brandid = ps.brand_id
	inner join az_hardware st on st.[key] = ss.l_key collate database_Default and st.brandid = ps.brand_id
	left outer join
	(
		select productId, hardwareId, activationTypeId, businessCaseId from az_producthardware
	) as src on src.productId = pt.id and src.hardwareId = st.id and src.activationTypeId = s.activationtype_id and src.businessCaseId = s.businesscase_id
	where 
			1 = 1 
		and src.productid is null;

	/*
		select * from az_producthardware;
		select * from otelo_raw..epm_act_product_sub;
	*/

	print 'ph option'
	insert into az_optionmap (productHardwareId, optionId, activationtypeId, businesscaseId, mandatory)
	select distinct 
		h.id, ot.id, pss.activationtype_id, pss.businesscase_id, pss.mandatory_id
	--select count(*)
	from otelo_raw..epm_act_product_sub_service as pss with(nolock)
	inner join otelo_raw..epm_act_product_sub	 x on x.l_id = pss.product_sub_id
	inner join otelo_raw..epm_act_product		ps on ps.l_id = x.product_id 
	inner join otelo_raw..epm_act_sub			ss on ss.l_id = x.sub_id 
	inner join otelo_raw..epm_act_service		os on os.l_id = pss.service_id
	inner join az_product						pt on pt.[key] = ps.l_key collate database_Default and pt.brandid = ps.brand_id
	inner join az_Hardware						st on st.[key] = ss.l_key collate database_Default and st.brandid = ps.brand_id
	inner join az_option						ot on ot.[key] = os.l_key collate database_Default  and ot.brandid = ps.brand_id
	inner join az_producthardware				 h on h.productId = pt.id and h.hardwareId = st.id
	left outer join 
	(
		select productHardwareId, optionId, activationtypeId, businesscaseId, mandatory from az_optionmap
	) as src on src.productHardwareId = h.id and src.optionid = ot.id and src.activationtypeid = pss.activationtype_id and src.businesscaseid = pss.businesscase_id and src.mandatory = pss.mandatory_id
	where 
			1 = 1 
		and ps.brand_id < 100
		and src.productHardwareId is null;

	/*
		select * from az_optionmap;
		select * from otelo_raw..epm_act_product_sub_service;

		select * from otelo_raw..epm_Act_product where name = 'GigaZuhause Basic 100 DSL';
		select * from otelo_raw..epm_Act_sub where name = 'EasyBox 805 (Kaufgerät)';
		select * from otelo_raw..epm_Act_service where name = 'Mobile & Euro-Flat';

		select 
		from otelo_raw..epm_act_product_sub_service 
		where 

		select  
			count(*), pss.product_sub_id, bs.name, ps.name, ps.l_id, ss.name, ss.l_id, os.name, os.l_id, pss.businesscase_id, pss.activationtype_id, pss.mandatory_id
		from otelo_raw..epm_act_product_sub_service as pss with(nolock)
		inner join otelo_raw..epm_act_product_sub	 x on x.l_id = pss.product_sub_id
		inner join otelo_raw..epm_act_product		ps on ps.l_id = x.product_id 
		inner join otelo_raw..epm_act_brand			bs on bs.l_id = ps.brand_id
		inner join otelo_raw..epm_act_sub			ss on ss.l_id = x.sub_id 
		inner join otelo_raw..epm_act_service		os on os.l_id = pss.service_id
		group by 
			pss.product_sub_id, bs.name, ps.name, ps.l_id, ss.name, ss.l_id, os.name, os.l_id, pss.businesscase_id, pss.activationtype_id, pss.mandatory_id
		having 
			count(*) > 1
		order by 
			count(*) desc;

		select * from otelo_raw..epm_act_product_sub_service where product_sub_id = 157 and service_id = 535;

		select distinct 
			count(*), ps.brandid, ps.name, ss.name, os.name, pss.businesscaseid, pss.activationtypeid, pss.mandatory
		from az_optionmap as pss with(nolock)
		inner join az_producthardware	 x on x.id  = pss.producthardwareid
		inner join az_product			ps on ps.id = x.productid 
		inner join az_hardware			ss on ss.id = x.hardwareid 
		inner join az_option			os on os.id = pss.optionid
		group by 
			ps.brandid, ps.name, ss.name, os.name, pss.businesscaseid, pss.activationtypeid, pss.mandatory
		having 
			count(*) > 1
		order by 
			count(*) desc;
	*/		
end





raiserror('dont run further', 20, -1) with log;




/*
	real deal
*/

set @step = 1	/*recreate*/
	+ 2			/*correct types*/
	+ 4			/*add missing*/
	+ 8			/*missing*/
	+16			/*dev*/
	+0;


if @step & 2 = 2
begin 
	print 'correct types'
	select * from [easy4prod].[easy4_prod].epm.ProductFamily;
	select * from epm.ProductFamily;
	select * from otelo_Raw..epm_act_productfamily;
	insert into [easy4prod].[easy4_prod].epm.ProductFamily(name) values('dummy 1');
	insert into [easy4prod].[easy4_prod].epm.ProductFamily(name) values('dummy 2');
	insert into [easy4prod].[easy4_prod].epm.ProductFamily(name) values('dummy 3');

	update t set 
		t.vvlHardware	= d.vvl_vfhardware,
		t.sort			= d.sort,
		t.name			= d.name
	from [easy4prod].[easy4_prod].epm.ProductFamily t
	inner join
	(
		select 
			sa.id,
			s.sort,
			s.name,
			s.vvl_vfhardware
		from otelo_raw..epm_act_productfamily s
		inner join 
		(
			select row_number() over (order by l_id) as p, l_id as id from otelo_raw..epm_act_productfamily
		) as ss on ss.id = s.l_id 
		inner join 
		(
			select row_number() over (order by id) as p, id from az_productfamily
		) as sa on sa.p = ss.p
	) as d on d.id = t.id;


	set identity_insert epm.ProductFamily on;
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(0, 0, 'undefined', 0);
	update epm.product set familyid = 0;
	delete from epm.ProductFamily where id > 0;
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(1, '100', 'Smart Tarife', 1);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(2, '300', 'Young Tarife', 1);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(3, '200', 'Red Tarife', 1);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(4, '400', 'EASY Tarife', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(5, '500', 'FamilyCard Tarife', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(6, '600', 'GigaZuhause DSL (Internet & Phone)', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(7, '700', 'Smartphone Tarife', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(8, '800', 'Young Tarife', 1);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(9, '900', 'Daten Tarife', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(10, '1000', 'Internet und Phone', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(11, '1100', 'Kabelunabhängige Dienste', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(12, '1200', 'TV', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(13, '1300', 'DataGo Tarife', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(14, '1400', 'otelo Prepaid', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(15, '1500', 'WLANBox Tarife', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(18, '1800', 'GigaCube Tarife', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(19, '1900', 'Unitmedia Festnetz', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(20, '2000', 'Zuhause Tarife', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(21, '2100', 'IOT Tarife', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(22, '2200', 'Vodafone Prepaid', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(23, '2300', 'OneNumber', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(24, '201', 'GigaMobil Tarife', 1);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(25, '301', 'GigaMobil Young Tarife', 1);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(26, '2200', 'Vodafone Prepaid eSIM', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(27, '1010', 'GigaZuhause Basic DSL (Internet only)', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(28, '100', 'Red Business', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(29, '200', 'Smart Business', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(30, '1000', 'Tivano Glasfaser Bitstream', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(31, '300', 'Red Business Data', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(32, '299', 'Red Business +', 0);
	insert into epm.ProductFamily(id, sort, name, vvlhardware) values(33, '1001', 'Glasfaser Bitstream (DTAG)', 0);
	set identity_insert epm.ProductFamily off;

	select * from [easy4prod].[easy4_prod].epm.OptionFamily;
	select * from otelo_Raw..epm_act_servicefamily;

	insert into [easy4prod].[easy4_prod].epm.ProductCategory(sort, name) values(0, 'something unknown');

	select * from [easy4prod].[easy4_prod].epm.ProductCategory;
	select distinct cat_id from otelo_raw..epm_act_product;
	select * from otelo_raw..epm_act_product_category;
	select * from otelo_raw..epm_act_product where cat_id = 5;
	--select 'insert into epm.ProductFamily(id, sort, name, vvlhardware) values(' + convert(varchar, l_id) + ', ''' + convert(varchar, sort) + ''', ''' + name + ''', ' + convert(varchar, vvl_vfhardware) + ');' from otelo_raw..epm_act_productfamily;
	select 'insert into epm.OptionFamily(id, sort, name, brandId) values(' + convert(varchar, l_id) + ', ''' + convert(varchar, sort) + ''', ''' + name + ''', ''' + isnull(brand_key, '') +''' );' from otelo_raw..epm_act_servicefamily;

	select * from epm.OptionFamily;
	select distinct family_id from otelo_raw..epm_act_service order by family_id;
	select * from otelo_raw..epm_act_servicefamily;

	set identity_insert epm.OptionFamily on;
	insert into epm.OptionFamily (id, sort, name) values(0,0,'undefined');
	update epm.[option] set familyid = 0;
	delete from epm.OptionFamily where id > 0;

	insert into epm.OptionFamily(id, sort, name, brandId) values(1, '200', 'Promotion', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(2, '400', 'Vodafone Pass inkludiert', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(3, '600', 'Datenoptionen', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(4, '100', 'Vorteile Voice Allgemein', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(5, '500', 'Bundle Tarifoption', 'dsl' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(6, '600', 'Sprachtarifoption Mobil', 'dsl' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(7, '700', 'Sprachtarifoption allgemein', 'dsl' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(8, '800', 'Sprachtarifoption Sperre', 'dsl' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(9, '900', 'Tarifoptionen', 'otelo' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(10, '1000', 'Übergreifende Optionen', 'kabel' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(11, '1100', 'Kabelabhängige Optionen', 'kabel' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(12, '1200', 'TV Optionen', 'kabel' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(13, '1300', 'Kabelunabhängige Optionen', 'kabel' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(14, '1000', 'Hidden Pflichtdienste', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(15, '900', 'Automatische Promotions', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(20, '300', 'Konvergenz', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(21, '800', 'Roaming', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(22, '700', 'Soho/Young-Vorteile', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(23, '500', 'Vodafone Pass kostenpflichtig', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(25, '800', 'Tariftipp Rabatt', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(26, '900', 'Winback Rabatt', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(27, '1000', 'Tariftipp Marker', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(28, '100', 'Unity Festnetz', 'unity' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(29, '1400', 'Anrufsperre', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(30, '1500', 'Prepaidtarifoptionen', 'otelo' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(31, '1600', 'InstalledBase Mobilfunk SOCs', 'vf' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(32, '1700', 'DSL Packageoption', 'dsl' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(35, '100', 'Glasfaser Optionen', 'tivano' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(36, '101', 'Inklusivoptionen', 'tivano' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(37, '102', 'Promotion', 'tivano' );
	insert into epm.OptionFamily(id, sort, name, brandId) values(38, '103', 'Zusatzoptionen', 'tivano' );

	set identity_insert epm.OptionFamily off;

	alter table epm.OptionFamily add BrandId varchar(15);


	--!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
	drop index epm.[Option].uidx_option_key;
	create index IX_Option_Key on epm.[Option]([Key]);
end;


if @step & 8 = 8
begin 
	print 'updates'

	print 'p.family'
	update t set 
		t.familyid = s.family_id
	from [easy4prod].[easy4_prod].epm.Product t 
	inner join otelo_raw..epm_act_product s on s.l_key = t.[key] and s.brand_id = t.brandid
	where t.familyid <> s.family_id;

	update t set 
		t.categoryId = s.cat_id
	from [easy4prod].[easy4_prod].epm.Product t 
	inner join otelo_raw..epm_act_product s on s.l_key = t.[key] and s.brand_id = t.brandid
	where t.categoryId <> s.cat_id;

	update t set 
		t.familyid = s.family_id
	from [easy4prod].[easy4_prod].epm.[Option] t 
	inner join otelo_raw..epm_act_service s on s.l_key = t.[key] and s.brand_id = t.brandid
	where t.familyid <> s.family_id;
end


if @step & 4 = 4
begin 
	print 'add missing'

	print 'product'
	insert into [easy4prod].[easy4_prod].epm.Product(brandId, [key],name,activationFee,monthlyFee, osfKey,familyId,businessCases,creditDebitType,changed, ActiveStatus,categoryId,ActivationTypeId,AgeValidation,CustomerTypeId, Sort,SortFocus)
	select 
		s.brand_id, s.l_key, s.name, s.activation_fee, s.monthly_fee,
		s.osf_id, pft.id, s.businesscase_id, s.CreditDebit_id, getdate(),
		1, s.cat_id , s.activationtype_id, s.age_validation, s.customertype_id,
		s.sort, s.sort_focus
	from otelo_raw..epm_act_product s
	inner join otelo_raw..epm_act_productfamily pfs on pfs.l_id = s.family_id
	inner join [easy4prod].[easy4_prod].epm.ProductFamily pft on pft.name = pfs.name and pft.sort = pfs.sort
	left outer join [easy4prod].[easy4_prod].epm.Product t on t.[key] = s.l_key
	where 
			1 = 1 
		and t.id is null
		and s.brand_id < 100;
	
	print 'hardware'
	insert into [easy4prod].[easy4_prod].epm.Hardware(brandId,[key],name,activationFee,monthlyFee, osfKey,ActiveStatus,Sort,HardwareOptions)
	select 
		s.brand_id, s.l_key, s.name, s.activation_fee, s.monthly_fee,
		s.osf_id, 1, s.sort, isnull(s.l_key_necessary, 0)
	from otelo_raw..epm_act_sub s
	left outer join [easy4prod].[easy4_prod].epm.Hardware t on t.[key] = s.l_key
	where t.id is null;
	
	select count(*), l_key from otelo_raw..epm_act_service group by l_key having count(*) > 1;
	select * from otelo_Raw..epm_act_service where l_key = 'MAILBOX';

	print 'option'
	insert into [easy4prod].[easy4_prod].epm.[Option](brandId,[key],name,activationFee,monthlyFee, osfKey,context,type,ActiveStatus,FamilyId, AgeValidation,Sort,RetailChannelId)
	select 
		s.brand_id, s.l_key, s.name, s.activation_fee, s.monthly_fee,
		s.osf_id, null, s.type_id, 1, s.family_id, 
		s.age_validation, s.sort, s.retailchannel_id
	from otelo_raw..epm_act_service s
	left outer join [easy4prod].[easy4_prod].epm.[Option] t on t.[key] = s.l_key and t.brandid = s.brand_id
	where 
			1 = 1 
		and t.id is null
		and s.brand_id < 100
	;

	select * from [easy4prod].[easy4_prod].epm.[Option] order by id desc;

	print 'optionexclude'
	insert into [easy4prod].[easy4_prod].epm.optionexclude(optionid, excludeid)
	select distinct
		os.id, oe.id
	from otelo_raw..epm_act_service_exclude as e with(nolock)
	inner join otelo_raw..epm_act_service as ss on ss.l_id = e.service_id
	inner join otelo_raw..epm_act_service as se on se.l_id = e.exclude_service_id
	inner join [easy4prod].[easy4_prod].epm.[Option] as os on os.[key] = ss.l_key and os.brandid = ss.brand_id
	inner join [easy4prod].[easy4_prod].epm.[Option] as oe on oe.[key] = se.l_key and oe.brandid = se.brand_id
	left outer join 
	(
		select optionId, excludeId from [easy4prod].[easy4_prod].epm.optionexclude
	) as src on src.optionId = os.id and src.excludeid = oe.id
	where 
				1 = 1
			and src.optionid is null;
	
	/*
	select * from az_option where id = 254;
	select * from az_optionexclude where optionid = 254;
	select * from otelo_raw..epm_act_service_exclude where service_id = 7;
	select * from otelo_Raw..epm_act_service where l_key = 'PAMUSIC';

	select * from [type].[businessCase]
	select distinct businessCaseId from [epm].[producthardware] where not businessCaseId in (select id from [type].[businessCase]);
	select distinct businessCaseId from [epm].[optionmap] where not businessCaseId in (select id from [type].[businessCase]);

	insert into [type].[businessCase](id, name) values(129, 'bnt + cdChange');
	insert into [type].[businessCase](id, name) values(67 , 'bnt + vvl + bookService');
	*/

	print 'producthardware'
	insert into [easy4prod].[easy4_prod].epm.producthardware(productId, hardwareId, activationTypeId, businessCaseId, CombineKeys) 
	select 
		pt.id,
		st.id,
		s.activationtype_id,
		s.businesscase_id,
		isnull(s.combine_prod_sub_keys, 0)
	from otelo_raw..epm_act_product_sub s with(nolock)
	inner join otelo_raw..epm_act_product ps on ps.l_id = s.product_id 
	inner join otelo_raw..epm_act_sub ss on ss.l_id = s.sub_id
	inner join [easy4prod].[easy4_prod].epm.[Product] pt on pt.[key] = ps.l_key collate database_Default and pt.brandid = ps.brand_id
	inner join [easy4prod].[easy4_prod].epm.[Hardware] st on st.[key] = ss.l_key collate database_Default and st.brandid = ps.brand_id
	left outer join
	(
		select productId, hardwareId, activationTypeId, businessCaseId from [easy4prod].[easy4_prod].epm.producthardware
	) as src on src.productId = pt.id and src.hardwareId = st.id and src.activationTypeId = s.activationtype_id and src.businessCaseId = s.businesscase_id
	where 
			1 = 1 
		and src.productid is null
		and ps.brand_id < 100;

	/*
		select * from az_producthardware;
		select * from otelo_raw..epm_act_product_sub;
	*/

	print 'ph option'
	insert into [easy4prod].[easy4_prod].epm.optionmap (productHardwareId, optionId, activationtypeId, businesscaseId, mandatory)
	select distinct 
		h.id, ot.id, pss.activationtype_id, pss.businesscase_id, pss.mandatory_id
	--select count(*)
	from otelo_raw..epm_act_product_sub_service as pss with(nolock)
	inner join otelo_raw..epm_act_product_sub	 x on x.l_id = pss.product_sub_id
	inner join otelo_raw..epm_act_product		ps on ps.l_id = x.product_id 
	inner join otelo_raw..epm_act_sub			ss on ss.l_id = x.sub_id 
	inner join otelo_raw..epm_act_service		os on os.l_id = pss.service_id
	inner join [easy4prod].[easy4_prod].epm.[Product]						pt on pt.[key] = ps.l_key collate database_Default and pt.brandid = ps.brand_id
	inner join [easy4prod].[easy4_prod].epm.[Hardware]						st on st.[key] = ss.l_key collate database_Default and st.brandid = ps.brand_id
	inner join [easy4prod].[easy4_prod].epm.[Option]						ot on ot.[key] = os.l_key collate database_Default  and ot.brandid = ps.brand_id
	inner join [easy4prod].[easy4_prod].epm.[ProductHardware]				 h on h.productId = pt.id and h.hardwareId = st.id
	left outer join 
	(
		select productHardwareId, optionId, activationtypeId, businesscaseId, mandatory from [easy4prod].[easy4_prod].epm.optionmap
	) as src on src.productHardwareId = h.id and src.optionid = ot.id and src.activationtypeid = pss.activationtype_id and src.businesscaseid = pss.businesscase_id and src.mandatory = pss.mandatory_id
	where 
			1 = 1 
		and ps.brand_id < 100
		and src.productHardwareId is null;
end


create UNIQUE NONCLUSTERED index udx_option_key_brnd on epm.[option]([key], [brandid]);
alter table epm.optionmap add constraint fk_optionmap_businessCase foreign key(businesscaseId) references [type].[BusinessCase];
alter table epm.producthardware add constraint fk_producthardware_businessCase foreign key(businesscaseId) references [type].[BusinessCase];


select t.* from [easy4prod].[easy4_prod].epm.product	t left outer join otelo_Raw..epm_act_product	s on s.l_key = t.[key]	where s.l_key is null;
select t.* from [easy4prod].[easy4_prod].epm.hardware	t left outer join otelo_Raw..epm_act_service	s on s.l_key = t.[key]	where s.l_key is null;
select t.* from [easy4prod].[easy4_prod].epm.[option]	t left outer join otelo_Raw..epm_act_service	s on s.l_key = t.[key]	where s.l_key is null;


select * from [easy4int].[easy4_test].am.[accountproperties] where id = '99999999';

update [easy4int].[easy4_test].am.[accountproperties]  set FraudCounter = 2 where id = '99999999';

alter table epm.[producthardware] alter column CombineKeys int not null default(0);

select 
	count(*),
	[key]
from epm.[option]
group by [key]
having count(*) > 1

select * from epm.[option] where [key] in ('MAILBOX','MESSAGE','NRDEFJA','SO_SO');

update epm.[option] set [key] = [key] + '!vfb' where [key] in ('MAILBOX','MESSAGE','NRDEFJA','SO_SO') and brandid = 7;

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
	select * from epm.[option];
	select * from epm.[producthardware];
	removal
	alter table epm.[option] drop column service_type_id;
	alter table epm.[producthardware] drop constraint [DF__ProductHa__busin__3D2915A8];
	alter table epm.[producthardware] drop constraint [DF__ProductHa__activ__3E1D39E1];
	alter table epm.[producthardware] drop column businessCases;
	alter table epm.[producthardware] drop column activationType;
	alter table epm.[producthardware] alter column CombineKeys int not null default(0);
	--addition
	alter table epm.ProductHardware add CombineKeys int not null default (0);
	alter table epm.ProductFamily add VvlHardware int not null default (0);
*/

select * from [easy4prod].[easy4_prod].osf.[ImportVVL]
insert into [easy4prod].[easy4_prod].osf.[ImportVVL](cellcode, tariffoption, rabattsoc, soctwo, tipptext, mtid, created, isactive)
select 
	cellcode, tariffoption, rabattsoc, soctwo, tipptext, mtid, created, isactive
from [easy4int].[easy4_test].osf.[ImportVVL] where isactive = 1;



/*
select * from [EASY4INT].[easy4_test].epm.Product;

select * from otelo_Raw..epm_act_product;

select * from otelo_raw..epm_act_product_category;

select * from otelo_raw..epm_act_productfamily;
select * from [EASY4INT].[easy4_test].epm.ProductFamily;
select * from [EASY4INT].[easy4_test].epm.Product;
select * from [EASY4INT].[easy4_test].epm.ProductHardware;

select count(*), [l_key] from otelo_Raw..epm_Act_product group by [l_key] having count(*) > 1;
select * from otelo_Raw..epm_Act_product where l_key like '%2S'
select 
	count(*),
	f.id,
	f.name
from [EASY4INT].[easy4_test].epm.Product as p
left outer join [EASY4INT].[easy4_test].epm.ProductFamily f on f.id = p.familyid
group by f.id, f.name;

select * from otelo_Raw..epm_act_sub;
select * from [EASY4PROD].[easy4_prod].epm.hardware;
*/