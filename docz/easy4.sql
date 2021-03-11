/*
use master;
drop database easy4_raw;
create database easy4_raw;
*/

use easy4_raw;

--CREATE SCHEMA type;
--CREATE SCHEMA log;

drop table dbo.StoreOptionMap;
drop table dbo.StoreOptionExclude;
drop table dbo.storeproducthardware;
drop table dbo.storeproduct;
drop table dbo.storehardware;
drop table dbo.StoreOption;
drop table dbo.storebrand;

drop table [type].[businesscase] ;
drop table [type].[activationtype] ;


create table [type].[businesscase]
(
	id int primary key,
	name varchar(max)
);

insert into [type].[businesscase](id,name) values(1,'bnt');
insert into [type].[businesscase](id,name) values(2,'vvl');
insert into [type].[businesscase](id,name) values(3,'tw');

create table [type].activationtype
(
	id int primary key,
	name varchar(max)
);

insert into [type].activationtype(id,name) values(1,'activation default');
insert into [type].activationtype(id,name) values(2,'portation default');

create table StoreBrand
(
	id int identity(1,1) primary key,
	[key] varchar(31),
	name varchar(max)
);

set identity_insert StoreBrand on; 
insert into StoreBrand(id, [key], name) values(1, 'vf', 'Vodafone');
insert into StoreBrand(id, [key], name) values(2, 'otelo', 'otelo');
insert into StoreBrand(id, [key], name) values(3, 'cable', 'Kabel Deutschland');
insert into StoreBrand(id, [key], name) values(4, 'dsl', 'DSL');
insert into StoreBrand(id, [key], name) values(5, 'unity', 'Unity media');
set identity_insert StoreBrand off; 

create table StoreProduct 
(
	id int identity(1,1) primary key,
	brandId int foreign key references StoreBrand(id),
	[key] varchar(31),
	osfKey varchar(31),
	name varchar(max),
	activationFee int null,
	monthlyFee int null,
);

--select * from StoreProduct;
set identity_insert StoreProduct on; 
insert into StoreProduct(id, brandId, [key], name, activationFee) values(1, 1, 't_1', 'Tariff 1', 1999);
insert into StoreProduct(id, brandId, [key], name, activationFee) values(2, 1, 't_2', 'Tariff 2', 2999);

insert into StoreProduct(id, brandId, [key], name, activationFee) values(3, 2, '123', 'Otelo Allnet Flat', 1999);

insert into StoreProduct(id, brandId, [key], osfKey, name, activationFee) values(4, 3, 'kip100', '6P2:B20', 'Red Internet & Phone 100 Cable', 1999);
set identity_insert StoreProduct off; 


create table StoreHardware 
(
	id int identity(1,1) primary key,
	brandId int foreign key references storebrand(id),
	[key] varchar(31),
	osfKey varchar(31),
	name varchar(max),
	activationFee int null,
	monthlyFee int null
);

--select * from StoreHardware;
set identity_insert StoreHardware  on;
insert into StoreHardware (id, brandId, [key], name) values(1, 1, 'h_1', 'Hardware 1');
insert into StoreHardware (id, brandId, [key], name) values(2, 1, 'h_2', 'Hardware 2');

insert into StoreHardware (id, brandId, [key], name) values(3, 2, 'iphone', 'Otelo IPhone');

insert into StoreHardware (id, brandId, [key], osfKey, name) values(4, 3, 'homebox', 'H3C', 'HomeBox Fritz!Box 6490');
set identity_insert StoreHardware  off;

create table StoreOption 
(
	id int identity(1,1) primary key,
	brandId int foreign key references storebrand(id),
	[key] varchar(31),
	osfKey varchar(31),
	name varchar(max),
	activationFee int null,
	monthlyFee int null
);

set identity_insert StoreOption on;
insert into StoreOption(id, brandId, [key], name) values(1, 1, 's_1', 'Service 1');
insert into StoreOption(id, brandId, [key], name) values(2, 1, 's_2', 'Service 2');
insert into StoreOption(id, brandId, [key], name) values(3, 1, 's_3', 'Service 3');
insert into StoreOption(id, brandId, [key], name) values(4, 1, 's_4', 'Service 4');

insert into StoreOption(id, brandId, [key], name) values(5, 2, 's_4', 'Service 4');

insert into StoreOption(id, brandId, [key], osfKey, name) values(6, 3, 'option-premium-2mon', 'DVX:FUT', 'HD Premium Cable');
insert into StoreOption(id, brandId, [key], osfKey, name) values(7, 3, 'mobile-euro-flat', 'FM2:024', 'Mobile & Euro-Flat');
set identity_insert StoreOption off;

create table StoreProductHardware
(
	id int identity(1,1) primary key,
	productId int foreign key references StoreProduct(id),
	hardwareId int foreign key references StoreHardware(id)
);

--select * from StoreProductHardware;
insert into StoreProductHardware(productId, hardwareId) values(1,1);
insert into StoreProductHardware(productId, hardwareId) values(1,2);
insert into StoreProductHardware(productId, hardwareId) values(2,1);
insert into StoreProductHardware(productId, hardwareId) values(3,3);
insert into StoreProductHardware(productId, hardwareId) values(4,4);

create table StoreOptionMap(
	id int identity(1,1) primary key,
	productHardwareId int foreign key references StoreProductHardware(id),

	businesscaseId int		foreign key references [type].[businesscase](id),
	activationtypeId int	foreign key references [type].[activationtype](id),
	
	mandatory bit null,
	available bit null,

	optionId int foreign key references StoreOption(id)
);

insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(1, 1, 1, 1);
insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(1, 1, 1, 2);
insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(1, 1, 1, 3);
insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(1, 1, 1, 4);
insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(1, 2, 1, 1);
insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(2, 2, 2, 1);
insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(3, 1, 2, 3);
insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(3, 1, 2, 4);
insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(4, 1, 1, 5);

insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(5, 1, 1, 6);
insert into StoreOptionMap(productHardwareId, businesscaseId, activationtypeId, optionId) values(5, 1, 1, 7);
create table StoreOptionExclude
(
	optionId int foreign key references StoreOption(id)	,
	excludeId int foreign key references StoreOption(id),
	primary key(optionId, excludeId)
);

insert into StoreOptionExclude(optionId, excludeId) values(1,3);
insert into StoreOptionExclude(optionId, excludeId) values(1,4);


select 
	b.name as brand,
	p.name as product	,
	h.name as hardware	,
	s.name as service	,
	bc.name as business_case,
	ac.name as activation_type
from StoreOptionMap m
inner join StoreProductHardware ph on ph.id = m.productHardwareId
inner join StoreOption s on s.id = m.optionId
inner join storeProduct p on p.id = ph.productId
inner join StoreBrand b on b.id = p.brandId
inner join storeHardware h on h.id = ph.hardwareId
inner join type.businesscase bc on bc.id = m.businesscaseId
inner join type.activationtype ac on ac.id = m.activationtypeId;

create table [log].[WebRequest]
(
	id int identity(1,1) primary key,
	changed datetime,

	operationId uniqueidentifier,
	username varchar(31),

    url varchar(255),
    container varchar(15),
	started datetime,
	ended datetime,

    method varchar(15),

    requestHeaders varchar(1024),
    responseHeaders varchar(1024),

	httpCode int,
    detailCode int,
    
	request varchar(max),
	response varchar(max)
);

alter table [easy4_Raw].[log].[WebRequest] add detailCode int;
alter table [easy4_Raw].[log].[WebRequest] add method varchar(15);
alter table [easy4_Raw].[log].[WebRequest] add container varchar(15);

alter table [easy4_Raw].[log].[WebRequest] add requestHeaders varchar(1024);
alter table [easy4_Raw].[log].[WebRequest] add responseHeaders varchar(1024);

select * from [easy4_Raw].dbo.[StoreBrand];

select top 10 * from otelo_portaldataneu..sys_log_middleware_daily where brand = 'kabel' and url like '%contract%' order by l_id desc;
select request from otelo_portaldataneu..sys_log_middleware_daily where l_id = 188368;

select top 10 * from [easy4_Raw].[log].[WebRequest] where id > 179 and httpCode <> 200 order by id desc;
select top 10 * from [easy4_Raw].[log].[WebRequest] where id in (187, 191) order by id desc;
select top 10 * from [easy4_Raw].[log].[WebRequest] where id > 45 and id < 49 order by id desc;
{"status":400,"title":"Error while evaluating expression: ${BpNewCustomerRegistrationService.applyPromotions(execution)}. Cause: de.vodafone.magma.bp.common.interceptor.BpExceptionInterceptorException: de.vodafone.magma.domainmodel.common.error.MagmaProcessException: Promotion not configured: ID853-15_2GB_Go_FH_BNT","type":"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html","detail":"ProcessEngineException","context":{"magma_transaction_id":"MA_8e9iEvLO","transaction_id":"4f03a866-b7f5-4ad6-a66d-eb01a398d77c"}}
select top 100 * from otelo_portaldataneu..sys_log_middleware_daily order by l_id desc;

select top 100 * from otelo_portaldataneu..sys_log_middleware_daily where code <> 200 and isnull(brand, 'otelo') = 'otelo' order by l_changed desc;

{"client_id":"otelo","client_secret":"87BZfmQ4YBvNKBvN","grant_type":"password","username":"491740334045","password":"wxo12345","retailer_name":"lightds","void":"99999999"}
[header-X-Transaction-ID=d1be0d77-0966-4c81-9978-93e2f8bff6fa]
{"status":400,"title":"Error while evaluating expression: ${BpNewCustomerRegistrationService.applyPromotions(execution)}. Cause: de.vodafone.magma.bp.common.interceptor.BpExceptionInterceptorException: de.vodafone.magma.domainmodel.common.error.MagmaProcessException: Promotion not configured: ID853-15_2GB_Go_FH_BNT","type":"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html","detail":"ProcessEngineException","context":{"magma_transaction_id":"MA_iYQmopS0","transaction_id":"null"}}