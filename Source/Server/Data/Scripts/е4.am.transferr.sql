select * from otelo_temp..ssis_accounts2;
--sha1:1000:nlJxe1sjd9Qdzc7voAVk5Y8Mo7wDW5jo:OEfQ/ybGbczDd01DozcnV8cW0yyLDuBi
update [easy4int].[easy4_test].am.[user] set password = 'sha1:1000:zU2WfxtREPtoF2NWSHHPVEdWdokR/uO1:YiAi/ioHLPXNlF0YrC9o2H1JEzF6TCsn' where username = '99999999-004';
select * from [easy4int].[easy4_test].am.account;
select * from [easy4int].[easy4_test].am.[user] where username = '99999999-004';
select * from [easy4int].[easy4_test].am.[role];
select * from [easy4int].[easy4_test].am.[membership];
select * from [easy4int].[easy4_test].am.VodafoneController;

delete from  [easy4int].[easy4_test].am.account;

select top 100 * from otelo_Raw..accounts;

select distinct NL_DESC from otelo_Raw..accounts;
select * from [easy4int].[easy4_test].[type].[AccountRegionType];
select * from [easy4int].[easy4_test].[am].[AccountProperties];
select * from [easy4int].[easy4_test].[am].[Account] where VoId = '99999999';
update [easy4int].[easy4_test].[am].[AccountProperties] set Id = 99999999 where Id = 10019999;

select top 100 * from log.journal where code like 'ebe%' order by created desc;

select * from [easy4int].[easy4_test].[am].[AccountProperties] where id = '99999999';

insert into [easy4int].[easy4_test].am.account
(
	StatusCode, Name, StatusId, zip, city, 
	street, nr, nre, changed, created, 
	fnvoid, latitude, longitude, parentid, rmsid, 
	void, vpkn, level, unitysalesid, regionid, 
	sfform, sftype,
	controllerid, kamcontrollerid, kamname, vlname, vbname
)
select 
	case when a.status_code = 1 then 'AK' when a.status_code = 2 then 'OZ' when a.status_code = 3 then 'MZ' else 'ERR' end,
	a.name,
	1, --a.Status,
	a.ZIP,
	a.City, 

	a.Address,
	'',
	'',
	getdate(),
	getdate(),

	a.fnvoid,
	a.latitude,
	a.longitude,
	case 
		when aa.SALES_FORCE_LEVEL = 1 then null
		when aa.SALES_FORCE_LEVEL = 2 then aa.SALES_FORCE_LEVEL_1
		when aa.SALES_FORCE_LEVEL = 3 then aa.SALES_FORCE_LEVEL_2
	end as void_parent,
	s.rms_id,

	aa.SALES_FORCE_ID as void,
	a.vpkn,
	aa.SALES_FORCE_LEVEL,
	a.unity_sales_id,
	trim(isnull(a.nl_desc, '')), -- a.region_id,
	
	aa.SF_FORM_ID,
	aa.SF_TYPE_ID,

	a.Controller_id, a.KA_Controller_id, a.KAMName, a.VLName, a.VBName
from otelo_Raw..accounts a 
inner join otelo_temp..ssis_accounts2 aa on aa.SALES_FORCE_ID = a.internal_id
inner join otelo_temp..ssis_accounts_additional_structure s on s.SALES_FORCE_ID = a.internal_id;

insert into [easy4int].[easy4_test].am.AccountProperties
(
	void, created,

	bookvodafone, bookotelo, bookcable, bookdsl, booktivano, 
	bookcallya, bookbusiness, bookmanualdate, nbaallowed, vfvvlhardware
)
select 
	a.internal_id, getdate(),
	
	isnull(a.book_vf,0), isnull(a.book_otelo,0), isnull(a.book_kabel,0), isnull(a.book_dsl,0), isnull(a.book_tivano,0), 
	isnull(a.book_callya,0), isnull(a.book_business_soho_customers,0), null, isnull(a.nba_allowed,0), isnull(a.vvl_vf_hardware,0)
from otelo_Raw..accounts a 
inner join otelo_temp..ssis_accounts2 aa on aa.SALES_FORCE_ID = a.internal_id
inner join otelo_temp..ssis_accounts_additional_structure s on s.SALES_FORCE_ID = a.internal_id;

insert into [easy4int].[easy4_test].am.[user]
(
	Id, username, password, email, mobile,
	statusid, typeid, controllerid, changed, created,
	issuperuser, lastlogindate,positionid,
	void
)
select 
	u.id, u.username, u.password, u.email, u.mobile,
	u.user_status_id, u.user_type_id, u.controller_id, null, '2022-01-01',
	0, u.last_login_date, u.position_id,
	case 
		when len(u.username) > 8 then SUBSTRING(u.username, 1, 8)
		else null
	end
from otelo_sso..[user] u
where 
1 = 1 
and u.last_login_Date > '2022-01-01'
and not email like 'Gelö%'

insert into [easy4int].[easy4_test].am.[role]
(
	Id, Name, Description, IsSelectable, IsVisible, Label
)
select 
	Id, Name, [Description], Is_Selectable, Is_Visible, ui_Label 
from otelo_sso..role;

insert into [easy4int].[easy4_test].am.[membership]
(
	userid, roleid
)
select 
	u.id, m.role_id
from otelo_sso..[user] u 
inner join otelo_sso..[user_membership] m on m.user_id = u.id
where 
	u.username collate database_default  in (select username from [easy4int].[easy4_test].am.[user]);
