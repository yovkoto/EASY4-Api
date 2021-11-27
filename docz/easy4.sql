/*
use master;
drop database easy4_raw;
create database easy4_raw;
*/

-- use easy4_test;

--CREATE SCHEMA type;
--CREATE SCHEMA log;
--CREATE SCHEMA epm;
--CREATE SCHEMA booking;

IF NOT EXISTS ( SELECT  *
                FROM    sys.schemas
                WHERE   name = N'type' )
    EXEC('CREATE SCHEMA [type]');
GO
IF NOT EXISTS ( SELECT  *
                FROM    sys.schemas
                WHERE   name = N'log' )
    EXEC('CREATE SCHEMA [log]');
GO
IF NOT EXISTS ( SELECT  *
                FROM    sys.schemas
                WHERE   name = N'epm' )
    EXEC('CREATE SCHEMA [epm]');
GO
IF NOT EXISTS ( SELECT  *
                FROM    sys.schemas
                WHERE   name = N'booking' )
    EXEC('CREATE SCHEMA [booking]');
GO
IF NOT EXISTS ( SELECT  *
                FROM    sys.schemas
                WHERE   name = N'osf' )
    EXEC('CREATE SCHEMA [osf]');
GO


if object_id('log.WebRequest') is not null drop table log.WebRequest;
if object_id('log.Journal') is not null drop table log.Journal;


if object_id('epm.ProductProperty') is not null drop table epm.ProductProperty;
if object_id('epm.PropertyType') is not null drop table epm.PropertyType;
if object_id('epm.OptionMap') is not null drop table epm.OptionMap;
if object_id('epm.OptionExclude') is not null drop table epm.OptionExclude;
if object_id('epm.producthardware') is not null drop table epm.producthardware;
if object_id('epm.product') is not null drop table epm.product;
if object_id('epm.ProductFamily') is not null drop table epm.ProductFamily;
if object_id('epm.hardware') is not null drop table epm.hardware;
if object_id('epm.option') is not null drop table epm.[option];
if object_id('epm.brand') is not null drop table epm.brand;


if object_id('booking.Document') is not null  drop table booking.Document;
if object_id('booking.Payment') is not null  drop table booking.Payment;
if object_id('booking.Mnp') is not null  drop table booking.Mnp;
if object_id('booking.DeliverySite') is not null  drop table booking.DeliverySite;
if object_id('booking.InstallationSite') is not null  drop table booking.InstallationSite;
if object_id('booking.Option') is not null  drop table booking.[Option];
if object_id('booking.Hardware') is not null  drop table booking.Hardware;
if object_id('booking.BookableCondition') is not null  drop table booking.BookableCondition;
if object_id('booking.HardwareContract') is not null  drop table booking.HardwareContract;
if object_id('booking.BookableProduct') is not null  drop table booking.BookableProduct;
if object_id('booking.BookedProduct') is not null  drop table booking.BookedProduct;
if object_id('booking.Contract') is not null  drop table booking.Contract;
if object_id('booking.Product') is not null  drop table booking.Product;
if object_id('booking.Customer') is not null  drop table booking.Customer;
if object_id('booking.Order') is not null  drop table booking.[Order];
if object_id('booking.Process') is not null  drop table booking.Process;

if object_id('osf.ContractSummary') is not null  drop table osf.ContractSummary;


if object_id('type.businesscase') is not null  drop table [type].[businesscase] ;
if object_id('type.activationtype') is not null  drop table [type].activationtype ;
if object_id('type.portationtype') is not null  drop table [type].portationtype;

create table [type].[businesscase]
(
	id int primary key,
	name varchar(max)
);

create table [type].activationtype
(
	id int primary key,
	name varchar(max)
);

create table [type].portationtype
(
	id int primary key,
	name varchar(max)
);


/* epm */
create table epm.Brand
(
	id int identity(1,1) primary key,
	[key] varchar(31),
	name varchar(max)
);

create table epm.ProductFamily
(
	id int identity(1,1) primary key,
	name varchar(255) not null		,
	sort int default(0) not null
);

create table epm.Product 
(
	id int identity(1,1) primary key,
	brandId int foreign key references epm.Brand(id),
	[key] varchar(31)			,
	osfKey varchar(31)			,
	name varchar(max)			,
	activationFee int null		,
	monthlyFee int null			,
	--businessCases int not null	, /* bnt = 1, vvl = 2 etc */ /*notneeded*/
	creditDebitType int not null	,

	familyId int null foreign key references epm.ProductFamily(id)
);

create table epm.Hardware 
(
	id int identity(1,1) primary key,
	brandId int foreign key references epm.Brand(id),
	[key] varchar(31),
	osfKey varchar(31),
	name varchar(max),
	activationFee int null,
	monthlyFee int null
);

create table epm.[Option] 
(
	id int identity(1,1) primary key,
	brandId int foreign key references epm.Brand(id),
	[type] int not null, /*1 option, 2 promotion*/
	[key] varchar(31),
	osfKey varchar(31),
	name varchar(max),
	activationFee int null,
	monthlyFee int null
);

create table epm.ProductHardware
(
	id int identity(1,1) primary key,
	productId int foreign key references epm.Product(id)	,
	hardwareId int foreign key references epm.Hardware(id)	,

	businessCaseId int not null	, /* bnt = 1, vvl = 2 etc */
	activationTypeId int not null
);

create table epm.OptionMap (
	id int identity(1,1) primary key,
	productHardwareId int foreign key references epm.ProductHardware(id),

	businessCaseId int		foreign key references [type].[businesscase](id),
	activationTypeId int	foreign key references [type].[activationtype](id),
	
	mandatory bit null,
	available bit null,

	optionId int foreign key references epm.[Option](id)
);

create table epm.OptionExclude
(
	optionId int foreign key references epm.[option](id)	,
	excludeId int foreign key references epm.[option](id),
	primary key(optionId, excludeId)
);

create table epm.PropertyType
(
	id int identity(1,1) primary key,

	parentId int null,

	name varchar(63)
);

create table epm.ProductProperty
(
	id int identity(1,1) primary key,

	value varchar(max),

	propertyId int not null foreign key references epm.PropertyType(id),
	productId int not null foreign key references epm.Product(id)
);

/*osf*/
CREATE TABLE [osf].[ContractSummary](
	[ProcessId] [varchar](30) NULL,
	[ArchivedContractSummaryId] [varchar](30) NULL,
	[Created] [datetime2](7) NOT NULL,
	[ContractSummaryId] [varchar](30) NOT NULL,
	[FileName] [varchar](260) NULL,
	[VoId] [varchar](8) NULL,
 CONSTRAINT [PK_ContractSummary] PRIMARY KEY CLUSTERED 
(
	[ContractSummaryId] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];


ALTER TABLE [osf].[ContractSummary] ADD  DEFAULT (getdate()) FOR [Created];


ALTER TABLE [osf].[ContractSummary] ADD  DEFAULT ('') FOR [ContractSummaryId];


/*booking*/
create table booking.Process(
	id uniqueidentifier primary key default newid(),
	created datetime not null,
	changed datetime default null,

	parentId uniqueidentifier	,

	operationId uniqueidentifier,

	businessCase int not null foreign key references [type].BusinessCase(id),

	creator varchar(31) not null,
);

create table booking.[Order](
	id uniqueidentifier primary key default newid(),
	created datetime not null,
	changed datetime default null,

	brandId varchar(15),

	activationDate	datetime	null,
	portationDate	datetime	null,

	activationCode	varchar(15),
	msisdn			varchar(31),
	imei			varchar(31),

	activationTypeId int foreign key references [type].[activationtype](id),

	remoteCustomerId		varchar(31),
	remoteContractId		varchar(31),

	processId uniqueidentifier foreign key references booking.[Process](id)
);

create table booking.Customer(
	id int identity(1,1) primary key,
	created datetime default getdate(),
	
	customerId varchar(31),

	salutationId int,
	birthday datetime null,
	firstname varchar(31),
	surname   varchar(31),

	email varchar(100),
	password varchar(100),

	emailStatus varchar(31),

	zip		varchar(15),
	city	varchar(100),
	street  varchar(100),
	nr		varchar(15),
	nre		varchar(15),

	processId uniqueidentifier foreign key references booking.[Process](id),
);

create table booking.Contract (
	id int identity(1,1) primary key,
	
	contractId varchar(31),
	msisdn     varchar(31),
	created	datetime null,

	contractStartDate datetime null,

	remoteCustomerId varchar(31),
	remoteProcessId varchar(63),
	bookingDate datetime null,

	orderId uniqueidentifier null foreign key references booking.[Order](id),
	customerId int foreign key references booking.Customer(id),
);

CREATE TABLE booking.ContractCancellation(
	[id] [int] NOT NULL identity(1,1),
	[remoteContractId] varchar(31),
	[contractId] [int] NOT NULL foreign key references booking.contract(id),
	
	[model] [nvarchar](max) NULL
);

create table booking.Mnp (
	id int identity(1,1) primary key,
	
	firstname varchar(31),
	surname   varchar(31),
	birthday datetime null,
	salutationId int not null,

	differentCustomer bit,
	typeId int,
	portationDate datetime null,

	network varchar(31),
	provider varchar(31),

	orderId uniqueidentifier foreign key references booking.[Order](id),
);

create table booking.[Product] (
	id int identity(1,1) primary key,
	
	productId varchar(31),
	hardwareId	varchar(31) null,

	catId varchar(31),

	orderId uniqueidentifier foreign key references booking.[Order](id),
);

create table booking.BookableProduct (
	id int identity(1,1) primary key,
	
	productId varchar(31),
	hardwareId	varchar(31) null,
	
	context varchar(31),
	isCurrent bit,
	requiresContractRenewal bit,

	businessCasesId int default 0,

	contractId int foreign key references booking.Contract(id),
);

create table booking.BookableCondition (
	id int identity(1,1) primary key,
	
	requiresContractRenewal bit,
	includesHardware bit,

	productId int foreign key references booking.BookableProduct(id),
);

create table booking.Hardware (
	id int identity(1,1) primary key,
	
	hardwareId	varchar(31) null,

	productId int foreign key references booking.BookableProduct(id),
);

create table booking.BookedProduct (
	id int identity(1,1) primary key,
	
	productId varchar(31),
	hardwareId	varchar(31) null,

	tariffChangePossible bit,
	changeTariffFlag bit,
	renewContractFlag bit,

	contractId int foreign key references booking.Contract(id),
);

create table booking.HardwareContract (
	id int identity(1,1) primary key,
	
	name varchar(100),
	imei varchar(31),
	statusKey varchar(15),
	terminationDate datetime null,

	basicFee int null,

	productId int foreign key references booking.BookedProduct(id),
);

create table booking.[Option] (
	id int identity(1,1) primary key,
	
	optionId varchar(31),

	promotionType		int,
	promotionContext	varchar(31),

	bookingDate			datetime null,

	productId			int null foreign key references booking.[Product](id),
	bookableProductId	int null foreign key references booking.BookableProduct(id),
	bookedProductId		int null foreign key references booking.BookedProduct(id),
);

create table booking.DeliverySite (
	id int identity(1,1) primary key,

	zip		varchar(15),
	city	varchar(100),
	street  varchar(100),
	nr		varchar(15),
	nre		varchar(15),

	orderId uniqueidentifier foreign key references booking.[Order](id),
);

create table booking.InstallationSite (
	id int identity(1,1) primary key,

	zip		varchar(15),
	city	varchar(100),
	street  varchar(100),
	nr		varchar(15),
	nre		varchar(15),

	orderId uniqueidentifier foreign key references booking.[Order](id),
);

create table booking.Payment (
	id int identity(1,1) primary key,
	
	typeId int,
	iban    varchar(31),
	owner    varchar(31),

	customerId int foreign key references booking.Customer(id),
);

create table booking.Document (
	id uniqueidentifier primary key	,

	created datetime default getdate()	,

	name varchar(255)	,
	type int not null	,

	contentType varchar(63),

	username varchar(63),

	contractId	int null foreign key references booking.contract(id),
	orderId		uniqueidentifier null foreign key references booking.[Order](id)
);

create table epm.OsfPropertyMap 
(
	id int primary key identity(1,1),

	created datetime default getdate()	,
	changed datetime default getdate()	,

	targetId varchar(63),

	targetTypeId int	not null,

	sourceId varchar(63),

	sourceTypeId int not null	,

	csType int
);


select * from epm.OsfPropertyMap;
select * from epm.[option];

/*log*/
create table [log].[WebRequest]
(
	id int identity(1,1) primary key,
	changed datetime,

	operationId uniqueidentifier,
	parentId uniqueidentifier null,
	username varchar(31),

    url varchar(255),
    container varchar(15),
	started datetime,
	ended datetime,

    method varchar(15),

    requestHeaders varchar(1024),
    responseHeaders varchar(1024),

	httpCode int,
    detailCode varchar(31),
    
	request varchar(max),
	response varchar(max)
);

create table [log].[Journal]
(
	id int identity(1,1) primary key,
	created datetime default getdate(),

	operationId uniqueidentifier,
	username varchar(31),

	container varchar(31),

	[status] int,
	[type] int,

	text varchar(max)
);

easy4-srv-prod.database.windows.net
easy4prodadm
!!As2345prod

/*transfer*/
-- [easy4azure].[easy4_test]
-- select * from [easy4azure].[easy4_test].epm.[OptionMap]
-- select * from [easy4prod].[easy4_prod].epm.[OptionMap]
-- select * from [sql2\sql2].[otelo_raw].dbo.[epm_Act_product]
-- alter table [easy4azure].[easy4_test].epm.product add monthlyFee int null;
-- select * from [easy4azure].[easy4_test].epm.ProductFamily

DECLARE @brandId int = 1; -- 2 is otelo !!!

DELETE o
FROM [easy4prod].[easy4_prod].epm.[OptionMap] o
INNER JOIN [easy4prod].[easy4_prod].epm.productHardware ph on ph.id = o.productHardwareId
INNER JOIN [easy4prod].[easy4_prod].epm.Product p on p.id = ph.productId
where p.brandId = @brandId;

delete from [easy4prod].[easy4_prod].epm.optionexclude where OptionId in (select id from [easy4prod].[easy4_prod].epm.[option] where brandId = @brandId);
delete from [easy4prod].[easy4_prod].epm.[ProductHardware] where productId in (select id from [easy4prod].[easy4_prod].epm.product where brandId  = @brandId);
delete from [easy4prod].[easy4_prod].epm.[ProductProperty] where productId in (select id from [easy4prod].[easy4_prod].epm.product where brandId  = @brandId);
delete from [easy4prod].[easy4_prod].epm.[hardware] where brandId  = @brandId;
delete from [easy4prod].[easy4_prod].epm.[option] where brandId  = @brandId;
delete from [easy4prod].[easy4_prod].epm.product where brandId  = @brandId;

insert into [easy4prod].[easy4_prod].epm.product ([key], name, monthlyFee, activationFee, brandId, creditDebitType, familyId, changed, osfKey) 
select l_key, name, monthly_fee, activation_fee, @brandId, CreditDebit_id, family_id, getdate(), osf_id from [otelo_raw].dbo.epm_act_product with(nolock) where brand_id = @brandId;

insert into [easy4prod].[easy4_prod].epm.hardware ([key], name, monthlyFee, activationFee, brandId, osfKey) 
select l_key, name, monthly_fee, activation_fee, @brandId, osf_id as OsfKey from [otelo_raw].dbo.epm_Act_sub with(nolock) where brand_id = @brandId;

insert into [easy4prod].[easy4_prod].epm.[option] ([key], name, monthlyFee, activationFee, brandId, [type], osfKey) 
select l_key, name, monthly_fee, activation_fee, @brandId, type_id, osf_id from [otelo_raw].dbo.epm_act_service with(nolock) where brand_id = @brandId;

insert into [easy4prod].[easy4_prod].epm.producthardware(productId, hardwareId, activationTypeId, businessCaseId) 
select 
	pt.id,
	st.id,
	s.activationtype_id,
	s.businesscase_id
from [otelo_raw].dbo.epm_act_product_sub s with(nolock)
inner join [otelo_raw].dbo.epm_act_product ps on ps.l_id = s.product_id 
inner join [otelo_raw].dbo.epm_act_sub ss on ss.l_id = s.sub_id
inner join [easy4prod].[easy4_prod].epm.product pt on pt.[key] = ps.l_key collate database_Default
inner join [easy4prod].[easy4_prod].epm.Hardware st on st.[key] = ss.l_key collate database_Default
where ps.brand_id = @brandId;

insert into [easy4prod].[easy4_prod].epm.optionmap (productHardwareId, optionId, activationtypeId, businesscaseId, mandatory)
--select h.id, ot.id, pss.activationtype_id, pss.businesscase_id, pss.mandatory_id
select h.id, ot.id, pss.activationtype_id, pss.businesscase_id, pss.mandatory_id
from [otelo_raw].dbo.epm_act_product_sub_service as pss with(nolock)
inner join [otelo_raw].dbo.epm_act_product_sub x on x.l_id = pss.product_sub_id
inner join [otelo_raw].dbo.epm_act_product ps on ps.l_id = x.product_id 
inner join [otelo_raw].dbo.epm_act_sub ss on ss.l_id = x.sub_id
inner join [otelo_raw].dbo.epm_act_service os on os.l_id = pss.service_id
inner join [easy4prod].[easy4_prod].epm.product pt on pt.[key] = ps.l_key collate database_Default
inner join [easy4prod].[easy4_prod].epm.Hardware st on st.[key] = ss.l_key collate database_Default
inner join [easy4prod].[easy4_prod].epm.[option] ot on ot.[key] = os.l_key collate database_Default
inner join [easy4prod].[easy4_prod].epm.producthardware as h on h.productId = pt.id and h.hardwareId = st.id
where ps.brand_id = @brandId;

insert into [easy4prod].[easy4_prod].epm.optionexclude(optionId, excludeId)
select distinct
	os.id, oe.id
from [otelo_raw].dbo.epm_act_service_exclude as e with(nolock)
inner join [otelo_raw].dbo.epm_act_service as ss on ss.l_id = e.service_id
inner join [otelo_raw].dbo.epm_act_service as se on se.l_id = e.exclude_service_id
inner join [easy4prod].[easy4_prod].epm.[option] as os on os.[key] = ss.l_key
inner join [easy4prod].[easy4_prod].epm.[option] as oe on oe.[key] = se.l_key
where 
		1 = 1 
	and ss.brand_id = @brandId
	and se.brand_id = @brandId;



select p.name, s.name, ss.name, p.businesscase_id, p.activationtype_id, pss.*
from otelo_raw..epm_act_product_sub_service as pss
inner join otelo_raw..epm_act_product_sub as ps on ps.l_id = pss.product_sub_id
inner join otelo_raw..epm_act_product as p on p.l_id = ps.product_id
inner join otelo_raw..epm_act_sub as s on s.l_id = ps.sub_id
inner join otelo_raw..epm_act_service as ss on ss.l_id = pss.service_id
where 
		1 = 1 
	and p.brand_id = @brandId;


select * from [easy4_raw].epm.[option];
select * from easy4_raw.epm.osfpropertymap;

/*
	targettype 
		1 - product
		2 - option

	sourcetype 
		1 - promotion
		2 - option

	csType
		1 - normal
		2 - fee
		3 - bandwith
*/


/* end tranferr */

update easy4_raw.epm.osfpropertymap set sourcetypeid = 1 where id = 3;

update easy4_raw.epm.product set osfkey = 'R708.2000000019-24' where [key] = 'PK_INTP_DSL100_1016';
update easy4_raw.epm.hardware set osfkey = '20090148_sub' where [key] = '20090148';
update easy4_raw.epm.[option] set osfkey = 'V1200TO' where [key] = 'V1200';
update easy4_raw.epm.[option] set osfkey = 'V1206TO' where [key] = 'V1206';
update easy4_raw.epm.[option] set osfkey = 'I1413I1410' where [key] = 'xxx';

select newid();
select a.tan, p.* 
from otelo_sso..process_tan_authentication as a
inner join otelo_raw..activation_process p on p.l_id = a.processid
inner join otelo_sso..[user] u on u.id = a.id;

select top 10 * from otelo_sso..[user];
update otelo_sso..[user] set tan_authentication_excustomer = 1 where username = '99999999-004';

select * from easy4_raw.epm.osfpropertymap;
select * from easy4_raw.epm.[hardware]
select * from easy4_raw.epm.[option]
update easy4_raw.epm.product set brandid = 4 where id in (85,86,87,88,89,90,91,92);
update easy4_raw.epm.[option] set brandid = 4 where id >= 584;
update easy4_raw.epm.[hardware] set brandid = 4 where id >= 40;


/* customer procvess */
declare @id uniqueidentifier = '31cb443e-68b1-4ea0-1570-08d8f144820c';
select p.created, c.firstname, pr.name, o.optionId
from booking.process p
inner join booking.customer c on c.processId = p.id
inner join booking.Contract cc on cc.customerId = c.id
inner join booking.BookedProduct as bp on bp.contractId = cc.id
left join booking.[Option] o on o.bookedProductId = bp.id
inner join epm.product as pr on pr.[key] = bp.productId
where p.id = @id;

select p.created, c.firstname, pr.name, bp.businessCasesId, bp.hardwareId, o.optionId, o.promotionContext, o.promotionType
from booking.process p
inner join booking.customer c on c.processId = p.id
inner join booking.Contract cc on cc.customerId = c.id
inner join booking.BookableProduct as bp on bp.contractId = cc.id
left join booking.[Option] o on o.bookableProductId = bp.id
inner join epm.product as pr on pr.[key] = bp.productId
where p.id = @id;

select * from booking.[option] order by id desc;
select * from booking.bookedproduct

/*demo data*/
set identity_insert epm.PropertyType on;
insert into epm.PropertyType(id, parentId, name) values(700, null, 'Products');
insert into epm.PropertyType(id, parentId, name) values(701, 700, 'UI');
insert into epm.PropertyType(id, parentId, name) values(702, 701, 'Blister');
insert into epm.PropertyType(id, parentId, name) values(703, 701, 'Tooltipp');

insert into epm.PropertyType(id, parentId, name) values(1, null, 'Brands');
insert into epm.PropertyType(id, parentId, name) values(100, 1, 'vf');
insert into epm.PropertyType(id, parentId, name) values(101, 100, 'Products');

insert into epm.PropertyType(id, parentId, name) values(200, 1, 'otelo');
insert into epm.PropertyType(id, parentId, name) values(201, 200, 'Products');

insert into epm.PropertyType(id, parentId, name) values(300, 1, 'cable');
insert into epm.PropertyType(id, parentId, name) values(301, 300, 'Products');

insert into epm.PropertyType(id, parentId, name) values(400, 1, 'dsl');
insert into epm.PropertyType(id, parentId, name) values(401, 400, 'Products');
insert into epm.PropertyType(id, parentId, name) values(402, 400, 'Ordering');
insert into epm.PropertyType(id, parentId, name) values(403, 402, 'i_product_offeringCode');
insert into epm.PropertyType(id, parentId, name) values(404, 402, 'i_productOfferingName');
insert into epm.PropertyType(id, parentId, name) values(405, 402, 'i_priceName');
insert into epm.PropertyType(id, parentId, name) values(406, 402, 'i_priceType');
insert into epm.PropertyType(id, parentId, name) values(407, 402, 'v_productOfferingCode');
insert into epm.PropertyType(id, parentId, name) values(408, 402, 'v_productOfferingName');
insert into epm.PropertyType(id, parentId, name) values(409, 402, 'v_priceName');
insert into epm.PropertyType(id, parentId, name) values(410, 402, 'v_priceType');
insert into epm.PropertyType(id, parentId, name) values(411, 402, 'productOfferingName');
insert into epm.PropertyType(id, parentId, name) values(412, 402, 'minimum_contract_duration');

insert into epm.PropertyType(id, parentId, name) values(500, 1, 'unity');
insert into epm.PropertyType(id, parentId, name) values(501, 500, 'Products');
set identity_insert epm.PropertyType off;


insert into epm.productproperty(productid, propertyid, value) values(5, 702, 'some blister');
insert into epm.productproperty(productid, propertyid, value) values(5, 703, '<div>some tooltip</div>');
insert into epm.productproperty(productid, propertyid, value) values(5, 403, 'internetFlat');
insert into epm.productproperty(productid, propertyid, value) values(5, 404, 'internetFlat');
insert into epm.productproperty(productid, propertyid, value) values(5, 405, 'IP071');
insert into epm.productproperty(productid, propertyid, value) values(5, 406, 'I1203');
insert into epm.productproperty(productid, propertyid, value) values(5, 407, 'voice');
insert into epm.productproperty(productid, propertyid, value) values(5, 408, 'Festnetz-Flat');
insert into epm.productproperty(productid, propertyid, value) values(5, 409, 'VP071');
insert into epm.productproperty(productid, propertyid, value) values(5, 410, 'VI203');
insert into epm.productproperty(productid, propertyid, value) values(5, 411, 'Red Internet & Phone 100 DSL');
insert into epm.productproperty(productid, propertyid, value) values(5, 412, '24m');



insert into [type].[businesscase](id,name) values(1,'bnt');
insert into [type].[businesscase](id,name) values(2,'vvl');
insert into [type].[businesscase](id,name) values(3,'tw');

insert into [type].activationtype(id,name) values(1,'activation default');
insert into [type].activationtype(id,name) values(2,'portation default');

insert into [type].portationtype(id,name) values(1,'asap');
insert into [type].portationtype(id,name) values(2,'contract end');
insert into [type].portationtype(id,name) values(3,'custom');
insert into [type].portationtype(id,name) values(4,'date');


set identity_insert epm.Brand on; 
insert into epm.Brand(id, [key], name) values(1, 'vf', 'Vodafone');
insert into epm.Brand(id, [key], name) values(2, 'otelo', 'otelo');
insert into epm.Brand(id, [key], name) values(3, 'cable', 'Kabel Deutschland');
insert into epm.Brand(id, [key], name) values(4, 'dsl', 'DSL');
insert into epm.Brand(id, [key], name) values(5, 'unity', 'Unity media');
set identity_insert epm.Brand off; 

o
set identity_insert epm.Product on; 
insert into epm.Product(id, brandId, [key], name, activationFee, creditDebitType, businessCases) values(1, 1, 't_1', 'Tariff 1', 1999, 1, 3);
insert into epm.Product(id, brandId, [key], name, activationFee, creditDebitType, businessCases) values(2, 1, 't_2', 'Tariff 2', 2999, 1, 3);
insert into epm.Product(id, brandId, [key], name, activationFee, creditDebitType, businessCases) values(3, 2, '123', 'Otelo Allnet Flat', 1999, 1, 3);
insert into epm.Product(id, brandId, [key], osfKey, name, activationFee, creditDebitType, businessCases) values(4, 3, 'kip100', '6P2:B20', 'Red Internet & Phone 100 Cable', 1999, 1, 3);
insert into epm.Product(id, brandId, [key], name, activationFee, creditDebitType, businessCases) values(5, 4, 'PK_INTP_DSL50_1016', 'DSL 50 mbit/s', 2999, 1, 3);
set identity_insert epm.Product off; 


set identity_insert epm.Hardware   on;
insert into epm.Hardware  (id, brandId, [key], name) values(1, 1, 'h_1', 'Hardware 1');
insert into epm.Hardware  (id, brandId, [key], name) values(2, 1, 'h_2', 'Hardware 2');
insert into epm.Hardware  (id, brandId, [key], name) values(3, 2, 'iphone', 'Otelo IPhone');
insert into epm.Hardware  (id, brandId, [key], osfKey, name) values(4, 3, 'homebox', 'H3C', 'HomeBox Fritz!Box 6490');
set identity_insert epm.Hardware   off;


set identity_insert epm.[Option]  on;
insert into epm.[Option] (id, brandId, [key], type, name) values(1, 1, 's_1', 1, 'Service 1');
insert into epm.[Option] (id, brandId, [key], type, name) values(2, 1, 's_2', 1, 'Service 2');
insert into epm.[Option] (id, brandId, [key], type, name) values(3, 1, 's_3', 1, 'Service 3');
insert into epm.[Option] (id, brandId, [key], type, name) values(4, 1, 's_4', 1, 'Service 4');
insert into epm.[Option] (id, brandId, [key], type, name) values(5, 2, 's_4', 1, 'Service 4');
insert into epm.[Option] (id, brandId, [key], type, osfKey, name) values(6, 3, 'option-premium-2mon', 1, 'DVX:FUT', 'HD Premium Cable');
insert into epm.[Option] (id, brandId, [key], type, osfKey, name) values(7, 3, 'mobile-euro-flat'	, 1, 'FM2:024', 'Mobile & Euro-Flat');
set identity_insert epm.[Option]  off;

--DBCC CHECKIDENT ('epm.ProductHardware', RESEED, 1)
set identity_insert epm.ProductHardware  on;
insert into epm.ProductHardware(id, productId, hardwareId, businesscaseId, activationtypeId) values(1,1,1,1,1);
insert into epm.ProductHardware(id, productId, hardwareId, businesscaseId, activationtypeId) values(2,1,2,1,1);
insert into epm.ProductHardware(id, productId, hardwareId, businesscaseId, activationtypeId) values(3,2,1,1,1);
insert into epm.ProductHardware(id, productId, hardwareId, businesscaseId, activationtypeId) values(4,3,3,1,1);
insert into epm.ProductHardware(id, productId, hardwareId, businesscaseId, activationtypeId) values(5,4,4,1,1);
set identity_insert epm.ProductHardware  off;

insert into epm.OptionMap(productHardwareId,  optionId) values(1,1);
insert into epm.OptionMap(productHardwareId,  optionId) values(1,2);
insert into epm.OptionMap(productHardwareId,  optionId) values(1,3);
insert into epm.OptionMap(productHardwareId,  optionId) values(1,4);
insert into epm.OptionMap(productHardwareId,  optionId) values(1,1);
insert into epm.OptionMap(productHardwareId,  optionId) values(2,1);
insert into epm.OptionMap(productHardwareId,  optionId) values(3,3);
insert into epm.OptionMap(productHardwareId,  optionId) values(3,4);
insert into epm.OptionMap(productHardwareId,  optionId) values(4,5);
insert into epm.OptionMap(productHardwareId,  optionId) values(5,6);
insert into epm.OptionMap(productHardwareId,  optionId) values(5,7);


insert into epm.OptionExclude(optionId, excludeId) values(1,3);
insert into epm.OptionExclude(optionId, excludeId) values(1,4);


--raiserror('no more', 20, -1) with log;




/*check*/
select * from booking.Process order by created desc;
select * from otelo_raw..all_structures where sttype_id = 123;

/* new ordering */
select o.id, p.created, p.creator, c.id, c.firstname, o.msisdn, pa.iban, bp.productId, op.optionId
from booking.Process p
inner join booking.[order] as o on o.processid = p.id
inner join booking.Customer c on c.processId = p.id
inner join booking.Document d on d.orderId = o.id
left outer join booking.Product bp on bp.orderId = o.id 
left outer join booking.[Option] op on op.productId = bp.id
left outer join booking.payment as pa on pa.customerid = c.id
where p.id = '61f968e3-97c8-4c1a-8efd-2cc178b295c9';


select p.created, p.creator, c.firstname, bp.productId, bc.*, h.*
from booking.Process p
inner join booking.Customer c on c.processId = p.id
inner join booking.Contract cc on cc.customerId = c.id 
inner join booking.BookableProduct bp on bp.contractId = cc.id 
left outer join booking.BookableCondition bc on bc.productId = bp.id
left join booking.Hardware h on h.productId = bp.id 
where p.id = '14C41F89-A73B-4D01-DF80-08D8EBBAB71D';



select 
	b.name as brand,
	p.name as product	,
	h.name as hardware	,
	s.name as service	,
	bc.name as business_case,
	ac.name as activation_type
from epm.OptionMap m
inner join epm.ProductHardware ph on ph.id = m.productHardwareId
inner join epm.[Option] s on s.id = m.optionId
inner join epm.Product p on p.id = ph.productId
inner join epm.Brand b on b.id = p.brandId
inner join epm.Hardware h on h.id = ph.hardwareId
inner join type.businesscase bc on bc.id = m.businesscaseId
inner join type.activationtype ac on ac.id = m.activationtypeId;

select * from epm.OptionMap;
select * from epm.ProductHardware;


alter table [log].[WebRequest] add detailCode int;
alter table [log].[WebRequest] add method varchar(15);
alter table [log].[WebRequest] add container varchar(15);

alter table [log].[WebRequest] add requestHeaders varchar(1024);

-- select top 10 * from otelo_portaldataneu..sys_log_middleware_daily where brand = 'kabel' and url like '%contract%' order by l_id desc;
-- select request from otelo_portaldataneu..sys_log_middleware_daily where l_id = 188368;

select * from booking.document;
select * from epm.product where brandid = 2;
select newid();

select top 10 * from booking.process order by created desc;
select top 10 * from booking.[order] order by created desc;
select top 10 * from booking.[contract] order by created desc;
select top 10 * from booking.[contract] where customerid = 70;
select top 10 * from booking.customer order by id desc;
select top 10 * from booking.customer where id = 18;
select top 10 * from booking.[order] where processid = '1DF052E3-4166-48C7-B51C-A9E3DE395085' order by created desc;


delete from [log].[WebRequest] where username is null;

select top 20  * from [log].[Journal];
select top 100 * from [log].[WebRequest] where url like '%tariff/initiate%' order by id desc;
select top 10  * from [log].[WebRequest] where id > 1051 and url like '%auth%' order by id desc;
select top 20  * from [log].[WebRequest] where 1 = 1 and id > 270 order by id desc;
select top 20 * from [log].[WebRequest] where 1 = 1 and url like '%initiate%' order by id desc;
select top 10 * from otelo_portaldataneu..sys_log_middleware_daily order by l_changed desc;
select top 150 * from [log].[Journal] where 1 = 1 order by id desc;
select top 10 * from [log].[WebRequest] where operationId = '8A537B3D-9F6A-4999-9745-ABFB45B4F4B7' order by id desc;
select top 10 * from [log].[WebRequest] where id > 179 and httpCode <> 200 order by id desc;
select top 10 * from [log].[WebRequest] where id in (187, 191) order by id desc;
select top 10 * from [log].[WebRequest] where id > 45 and id < 49 order by id desc;
select * from otelo_Raw..epm_act_product where brand_id = 1;

select top 20  * 
from [log].[WebRequest] w
where 
		1 = 1 
	--and id > 3150
	and url like '%initiate%'
	and request like '%hardware[_]class%'
	--and response like '%HW%'
	--and httpCode = 200
order by id desc
;

select * from v_account_hierarchy

select * from booking.BookedProduct order by id desc;
select * from booking.HardwareContract;

select top 100 * from booking.Contract;


{    \"address\": {      \"street\": \"Bartenslebenring\",      \"house_number\": \"11\",      \"zip\": \"38448\",      \"city\": \"Wolfsburg\"    },    \"tariff_identifier\": 102787913,    \"retailer_id\": \"Vorführkarten Fachhändler\",    \"market\": \"PUC\",    \"type\": \"DELIVERY\",    \"gender\": \"MALE\",    \"first_name\": \"Jon\",    \"last_name\": \"Bon Jovi\",    \"state\": 0  }
	https://devproxy-int-otelo.tradelight.net/api/brands/otelo/customers/491740334122/booked-products/tariff/initiate?channel=POS







alter table log.WebRequest alter column detailCode varchar(31);

"{\"changed\":\"2021-04-30T09:16:10.985Z\",\"started\":\"2021-04-30T09:16:10.985Z\",\"ended\":\"2021-04-30T09:16:10.985Z\",\"parentId\":\"3fa85f64-5717-4562-b3fc-2c963f66afa6\",\"container\":\"string\",\"username\":\"string\",\"request\":\"string\",\"response\":\"string\",\"requestHeaders\":\"string\",\"responseHeaders\":\"string\",\"httpCode\":0,\"method\":\"string\",\"detailCode\":\"string\",\"url\":\"string\"}"