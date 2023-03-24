use otelo_arvato;

/******************************************************************************************
** Name: gp_e4_transfer_provis
** Desc: Will transfer provis changes to azure db
** Auth:
** Date:
**************************
** Change History
**************************
** PR   Date          Author    Description 
** --   -----------   -------   ------------------------------------
** 1    2023-03-22    sm        v1 
** 2    2022-03-24    sm        rmsid added
******************************************************************************************/

/*
	1 - prepare ssis
	2 - copy azure
	4 - remove non ssis
	8 - split model field
	16 - transfer
	32 - mailing
*/
declare @step	int = 0;

declare @li		int = 0 -- last import
;

select @li = max(import_id) from otelo_arvato..ssis_accounts_additional_structure;

print 'preapre ssis account'
if @step & 1 = 1
begin 
	drop table _w;

	create table _w(void varchar(8) primary key);

	insert into _w
	select distinct sales_force_id 
	from otelo_raw..fn_get_ssis_accounts();
end;

print 'copy from azure'
if @step & 2 = 2
begin 
	drop table _a;

	create table _a
	(
		void		varchar(8) primary key,
		v_src		int, /* 2 - update, 1 - new*/
		a_src		int, /* 2 - update, 1 - new*/
		a_name		nvarchar(255),
		a_city		nvarchar(50),
		a_zip		nvarchar(50),
		a_street	nvarchar(50),
		a_kam		nvarchar(50),
		a_vb		nvarchar(50),
		a_vl		nvarchar(50),
		a_level		int			,
		a_rmsid		nvarchar(50),
		a_sfform	nvarchar(50),
		a_sftype	nvarchar(50),
		a_region	nvarchar(50),
		a_vpkn		nvarchar(50),
		a_fnvoid	nvarchar(50),
		a_unityid	nvarchar(50),
		a_parent	nvarchar(8),
		a_type		int,
		a_status	nvarchar(50),
		a_ctrl		nvarchar(50),
		a_kamctrl	nvarchar(50),

		p_src		int, /* 2 - update, 1 - new*/
		p_bookvfo	bit,
		p_bookote	bit,
		p_bookdsl	bit,
		p_bookcab	bit,
		p_booktiv	bit,
		p_bookcya	bit,
		p_bookbus	bit,
		p_booknba	bit,
		p_bookvvv	bit,

		e_src		int, /* 2 - update, 1 - new*/
		e_cc		nvarchar(10),
		e_ndc		nvarchar(10),
		e_sn		nvarchar(50),
		e_zip		nvarchar(50),
		e_city		nvarchar(50),
		e_street	nvarchar(50),
		e_nr		nvarchar(50)
	);

	insert into _a
	(
		void, v_src,

		a_src, a_name,a_city,a_zip,a_street,
		a_kam,a_vb,a_vl,a_level,a_rmsid,
		a_sfform,a_sftype,a_region,a_vpkn, a_fnvoid,
		a_unityid,a_parent,a_type,a_status,a_ctrl,
		a_kamctrl,

		p_src,p_bookvfo,p_bookote,p_bookdsl,p_bookcab,
		p_booktiv,p_bookcya,p_bookbus,p_booknba,p_bookvvv,

		e_src,e_cc,e_ndc,e_sn,e_zip,
		e_city,e_street,e_nr
	)
	select 
		a.void, 0,

		0, a.name, a.city, a.zip, a.street,
		a.kamname, a.vbname, a.vlname, a.level, a.rmsid,
		a.sfform, a.sftype, a.regionid, a.vpkn, a.fnvoid,
		a.unitysalesid, a.parentid, a.accounttypeid, a.statuscode, a.controllerid,
		a.kamcontrollerid,

		case when ap.id is null then 1 else 0 end , ap.bookvodafone, ap.bookotelo, ap.bookdsl, ap.bookcable,
		ap.booktivano, ap.bookcallya, ap.bookbusiness, ap.nbaallowed, ap.vfvvlhardware,

		case when ae.id is null then 1 else 0 end , ae.cc, ae.ndc, ae.sn, ae.zip,
		ae.city, ae.street, ae.nr
	from [easy4prod].[easy4_prod].am.[account] as a
	left outer join [easy4prod].[easy4_prod].am.[accountproperties] as ap on ap.id = a.void
	left outer join [easy4prod].[easy4_prod].am.[accounteposconfig] as ae on ae.id = a.void
end;

print 'remove non ssis'
if @step & 4 = 4 
begin 
	delete _a
	from _a 
	left outer join _w on _w.void = _a.void
	where _w.void is null;
end;

print 'split model field'
if @step & 8 = 8 
begin 
	drop table _m;
	
	create table _m
	(
		void varchar(8) primary key,

		cc		nvarchar(10),
		ndc		nvarchar(10),
		sn		nvarchar(10),
		zip		nvarchar(10),
		city	nvarchar(50),
		street	nvarchar(50),
		nr		nvarchar(50)
	);

	insert into _m
	(
		void,

		cc, ndc, sn, zip, city, street, nr
	)
	select
		a.internal_id, 
		JSON_VALUE(a.model, '$.tel.cc'),
		JSON_VALUE(a.model, '$.tel.ndc'),
		JSON_VALUE(a.model, '$.tel.sn'),
		JSON_VALUE(a.model, '$.address.zip'),
		JSON_VALUE(a.model, '$.address.city'),
		JSON_VALUE(a.model, '$.address.street'),
		JSON_VALUE(a.model, '$.address.nr')
	from otelo_raw..accounts a 
	inner join _w on _w.void = a.internal_id
	where 
			1 = 1
		and ISJSON(a.model) = 1;
end;

print 'reset locals'
if @step = 0
begin
	update _a set 
		a_src = 0,
		p_src = 0,
		e_src = 0;
end;

print 'append new ones'
insert into _a(void, v_src)
select 
	a.internal_id, 1
from otelo_raw..accounts a 
left outer join _w on _w.void = a.internal_id
left outer join _a on _a.void = a.internal_id
where 
		1 = 1 
	and _a.void is null
	and _w.void is not null
;

print 'check diffs'
print '->apply main data'
update _a set 
	_a.a_src = 2
from _a
inner join		otelo_Raw..accounts									a	on	a.internal_id		= _a.void 
inner join		otelo_temp..ssis_accounts2							aa	on	aa.sales_force_id	= a.internal_id
left outer join	otelo_arvato..ssis_accounts_additional_structure	aaa	on	aaa.SALES_FORCE_ID	= a.internal_id and aaa.import_id = @li
left outer join _m														on	_m.void				= a.internal_id 
where 
		1 = 1 
	and _a.v_src			<> 1 -- new one are not compared
	and 
	(
			_a.a_name		<> a.name
		or	_a.a_city		<> a.City
		or	_a.a_zip		<> a.ZIP
		or	_a.a_street		<> a.Address
		or	_a.a_ctrl		<> aa.CONTROLLER_ID
		or	_a.a_kamctrl	<> aa.KA_CONTROLLER_ID
		or	_a.a_fnvoid		<> a.fnvoid
		or	_a.a_vpkn		<> a.vpkn
		or	_a.a_unityid	<> a.unity_sales_id
		or	_a.a_sfform		<> aa.SF_FORM_ID
		or	_a.a_sftype		<> aa.SF_TYPE_ID
		or	_a.a_region		<> aa.NL_DESC -- nl_desc contains region name
		or	_a.a_rmsid		<> aaa.RMS_ID
	)

print '->apply properties data'
update _a set 
	_a.p_src = 2
from _a
inner join		otelo_Raw..accounts									a	on	a.internal_id		= _a.void 
inner join		otelo_temp..ssis_accounts2							aa	on	aa.sales_force_id	= a.internal_id
--left outer join	otelo_arvato..ssis_accounts_additional_structure	aaa	on	aaa.SALES_FORCE_ID	= a.internal_id and aaa.import_id = @li
left outer join _m														on	_m.void				= a.internal_id 
where 
		1 = 1 
	and _a.v_src			<> 1 -- new one are not compared
	and 
	(
			_a.p_bookvfo	<> a.book_vf
		or	_a.p_bookote	<> a.book_otelo
		or	_a.p_bookdsl	<> a.book_dsl
		or	_a.p_bookcab	<> a.book_kabel
		or	_a.p_bookcya	<> a.book_callya
		or	_a.p_bookvvv	<> a.vvl_vf_hardware
		or	_a.p_booknba	<> a.nba_allowed
		or	_a.p_bookbus	<> a.book_business_soho_customers
	)

print '->apply epos data'
update _a set 
	_a.e_src = 2
from _a
inner join		otelo_Raw..accounts									a	on	a.internal_id		= _a.void 
inner join		otelo_temp..ssis_accounts2							aa	on	aa.sales_force_id	= a.internal_id
--left outer join	otelo_arvato..ssis_accounts_additional_structure	aaa	on	aaa.SALES_FORCE_ID	= a.internal_id and aaa.import_id = @li
left outer join _m														on	_m.void				= a.internal_id 
where 
		1 = 1 
	and _a.v_src			<> 1 -- new one are not compared
	--and _a.void				= '10001020'
	and 
	(
				isnull(_a.e_ndc, '')	<> isnull(_m.ndc, '')
			or	isnull(_a.e_cc, '')		<> isnull(_m.cc, '')
			or	isnull(_a.e_sn, '')		<> isnull(_m.sn, '')
			or	isnull(_a.e_zip, '')	<> isnull(_m.zip, '')
			or	isnull(_a.e_city, '')	<> isnull(_m.city, '')
			or	isnull(_a.e_street, '')	<> isnull(_m.street, '')
			or	isnull(_a.e_nr, '')		<> isnull(_m.nr, '')
	);

print 'remove bullshit'
update _a set 
	e_src = 0
from _a 
left outer join _m on _m.void = _a.void
where 
		1 = 1 
	and _a.e_src = 1
	and _a.e_cc is null 
	and _m.cc is null 
	and _a.e_zip is null 
	and _m.zip is null ;

print 'start transfer'
if @step & 16 = 16 
begin
	print '-> new accounts'
	insert into [easy4prod].[easy4_prod].am.[account]
	(
		created			,
		changed			,
		void			,
		name			,
		street			,
		zip				,
		city			,
		nr				,

		level			,
		rmsid			,
		fnvoid			,
		vpkn			,
		unitysalesid	,
		sfform			,
		sftype			,

		kamcontrollerid	,
		controllerid	,
		kamname			,
		vbname			,
		vlname			,
		regionid		
	)
	select 
		getdate()			,
		getdate()			,
		a.internal_id		,
		a.name				,
		a.Address			,
		a.zip				,
		a.city				,
		null				,
	
		a.group12			,
		aaa.RMS_ID			,
		a.fnvoid			,
		a.vpkn				,
		a.unity_sales_id	,
		b.SF_FORM_ID		,
		b.SF_TYPE_ID		,
	
		aa.KA_CONTROLLER_ID	,
		aa.CONTROLLER_ID	,
		a.KAMName			,
		a.VBName			,
		a.VLName			,
		aa.NL_DESC
	from _a 
	inner join otelo_raw..accounts			a	on	a.internal_id		=	_a.void
	inner join otelo_temp..ssis_accounts2	aa	on	aa.SALES_FORCE_ID	=	_a.void
	inner join otelo_raw..v_account_booking	b	on	b.internal_id		=	_a.void
	left outer join	otelo_arvato..ssis_accounts_additional_structure	aaa	on	aaa.SALES_FORCE_ID	= a.internal_id and aaa.import_id = @li
	where 
			1 = 1
		and _a.v_src = 1;

	print '-> new props'
	insert into [easy4prod].[easy4_prod].am.[accountproperties]
	(
		id,
		created,
		creator,
		bookvodafone,
		bookotelo,
		bookcable,
		bookdsl,
		booktivano,
		bookunity,
		bookcallya,
		bookbusiness,
		nbaallowed,
		vfvvlhardware,
		fraudcounter,
		buvlimit,
		freetextcmallowed,
		tanauthexcustomer
	)
	select 
		a.internal_id								,
		getdate()									,
		'provis'									,
		isnull(a.book_vf,0)							,
		isnull(a.book_otelo,0)						,
		isnull(a.book_kabel,0)						,
		isnull(a.book_dsl,0)						,
		isnull(a.book_tivano,0)						,
		isnull(a.book_unity,0)						,
		isnull(a.book_callya,0)						,
		isnull(a.book_business_soho_customers,0)	,
		isnull(a.nba_allowed,0)						,
		isnull(a.vvl_vf_hardware,0)					,
		a.fraud_counter								,
		a.buv_limit									,
		a.FreeText_CM_allowed						,
		a.tan_auth_exCustomer
	from _a 
	inner join otelo_raw..accounts			a	on	a.internal_id		=	_a.void
	inner join otelo_temp..ssis_accounts2	aa	on	aa.SALES_FORCE_ID	=	_a.void
	inner join otelo_raw..v_account_booking	b	on	b.internal_id		=	_a.void
	where 
			1 = 1
		and 
		(
				_a.v_src = 1 -- account is new
			or	_a.p_src = 1 -- account has no props in azure
		)

	print '-> new epos'
	insert into [easy4prod].[easy4_prod].am.[accounteposconfig]
	(
		id			,
		cc			, 
		ndc			,
		sn			,
		zip			,
		city		,
		street		, 
		nr
	)
	select 
		_a.void		,
		_m.cc		,
		_m.ndc		,
		_m.sn		,
		_m.zip		,
		_m.city		,
		_m.street	,
		_m.nr
	from _a 
	inner join _m on _m.void = _a.void
	where 
			1 = 1
		and 
		(
				_a.v_src = 1 -- account is new
			or	_a.e_src = 1 -- account has no epos in azure
		);

	print '-> main changed'
	update t set 
		t.changed			= getdate()				,
		t.name				= a.name				,
		t.street			= a.address				,
		t.zip				= a.zip					,
		t.city				= a.city				,
							
		t.level				= a.group12				,
		t.rmsid				= aaa.rms_id			,
		t.fnvoid			= a.fnvoid				,
		t.vpkn				= a.vokn				,
		t.unitysalesid		= a.unity_sales_id		,
		t.sfform			= b.SF_FORM_ID			,
		t.sftype			= b.SF_TYPE_ID			,
							
		t.kamcontrollerid	= aa.KA_CONTROLLER_ID	,
		t.controllerid		= aa.CONTROLLER_ID		,
		t.kamname			= a.KAMName				,
		t.vbname			= a.VBName				,
		t.vlname			= a.VLName				,
		t.regionid			= aa.NL_DESC
	from [easy4prod].[easy4_prod].am.[account] t 
	inner join _a															on	_a.void				=	t.void
	inner join otelo_raw..accounts										a	on	a.internal_id		=	_a.void
	inner join otelo_temp..ssis_accounts2								aa	on	aa.SALES_FORCE_ID	=	_a.void
	inner join otelo_raw..v_account_booking								b	on	b.internal_id		=	_a.void
	left outer join	otelo_arvato..ssis_accounts_additional_structure	aaa	on	aaa.SALES_FORCE_ID	= a.internal_id and aaa.import_id = @li
	where 
			1 = 1
		and _a.a_src = 2;

	print '-> epos changed'
	update t set 
		t.cc			= _m.cc		, 
		t.ndc			= _m.ndc	,
		t.sn			= _m.sn		,
		t.zip			= _m.zip	,
		t.city			= _m.city	,
		t.street		= _m.street	, 
		t.nr			= _m.nr
	from [easy4prod].[easy4_prod].am.[accounteposconfig] t 
	inner join _a on	_a.void = t.id
	inner join _m on	_m.void = _a.void
	where 
			1 = 1
		and _a.e_src = 2;

	print '-> props changed'
	update t set 
		t.changed			= getdate()							,
		t.bookvodafone		= a.book_vf							,
		t.bookotelo			= a.book_otelo						,
		t.bookcable			= a.book_kabel						,
		t.bookdsl			= a.book_dsl						,
		t.booktivano		= a.book_tivano						,
		t.bookunity			= a.book_unity						,
		t.bookcallya		= a.book_callya						,
		t.bookbusiness		= a.book_business_soho_customers	,
		t.nbaallowed		= a.nba_allowed						,
		t.vfvvlhardware		= a.vvl_vf_hardware					,
		t.fraudcounter		= a.fraud_counter					,
		t.buvlimit			= a.buv_limit						,
		t.freetextcmallowed	= a.FreeText_CM_allowed				,
		t.tanauthexcustomer	= a.tan_auth_exCustomer	
	from [easy4prod].[easy4_prod].am.[accountproperties] t 
	inner join _a								on  _a.void				=	t.id
	inner join otelo_raw..accounts			a	on	a.internal_id		=	_a.void
	inner join otelo_temp..ssis_accounts2	aa	on	aa.SALES_FORCE_ID	=	_a.void
	inner join otelo_raw..v_account_booking	b	on	b.internal_id		=	_a.void
	where 
			1 = 1
		and _a.p_src = 2;
end;

print 'mailing'
if @step & 32 = 32 
begin
	declare @msg	varchar(MAX)	,
			@html1	varchar(MAX)	,
			@html	varchar(MAX)	,
			@emails	varchar(MAX)	,
			@sql	varchar(MAX)	,
			@email  varchar(255)	,
			@s1		nvarchar(255)	,
			@i		int				,
			@c		int				,
			@color	varchar(255)	,
			@apiurl	varchar(255)	,
			@c0		varchar(10)	= '#2F4F4F', -- gray
			@c1		varchar(10)	= '#DDA0DD', -- green
			@c2		varchar(10) = '#ADD8E6', -- blue
			@c3		varchar(10) = '#FA8072', -- red
			@id		int;		

	select @emails = prop_value from otelo_Raw..sys_properties where prop_name = 'mail-admin'
	select @apiurl = prop_value from otelo_Raw..sys_properties where prop_name = 'api-mailer';

	declare @tab table(txt nvarchar(max));

	insert into @tab(txt)
	select 
		'<tr>
			<td>' + t.t + '</td>
			<td style="background:' + (case when t.c > 20 then @c3 when t.c > 5 then @c2 else @c1 end) + '">' + convert(varchar, t.c) + '</td>
		</tr>'
	from
	(
				select 'New accounts'			as t, count(*) as c from _a where _a.v_src = 1
		union	select 'Changed accounts'		as t, count(*) as c from _a where _a.a_src = 2
		union	select 'New epos config'		as t, count(*) as c from _a where _a.v_src = 1 or _a.e_src = 1
		union	select 'Changed epos config'	as t, count(*) as c from _a where _a.e_src = 2
		union	select 'New props'				as t, count(*) as c from _a where _a.v_src = 1 or _a.p_src = 1
		union	select 'Changed props'			as t, count(*) as c from _a where _a.p_src = 2
	) as t;

	select 
		@html1 = STRING_AGG(t.txt, '')
	from @tab t;

	set @html1 = '	<tr style="background: '+@c0+';color: white"><td colspan="2" >Provis import</td></tr>
					<tr style="background: '+@c0+';color: white">
						<td>Task</td>
						<td>Affected items</td>
					</tr>' + 
					@html1;

	/*create html*/
	set @msg='<style>
				body {font-family:Arial; font-size:11px; color:#666666; }
				a.lblack:link , a.lblack:visited {color:#000000;}
				a.lblack:hover    { color: #333399; }
				a.lblue:link , a.lblack:visited {color:#0000FF;}
				a.lblue:hover     { color: #666666; }
				table             {}
				td {font-size:12px;}
				li {padding:2px;}
				.smallt {font-size:10px; }
			</style>
			<div style="font-size:12px;font-family:Arial;color:#333333;">
					<table width="100%">
						' + isnull(@html1, '{NULL}') + '
					</table>
			</div>'

	--set @emails = 'stefan.michev@lightds.de'

	declare gdm cursor local for
	select part from otelo_Raw.dbo.fn_split(@emails , ';')
           
	open gdm 
          
	fetch next from gdm into @email
          
	while @@fetch_status = 0
	begin
		print 'Sending mail to: ' + @email + ' via ' + @apiurl
		print Len(@msg)
		print @msg
          
		set @html = '{ "Target":"' + @email + '", "Subject": "PROVIS import", "Type": "RawWide", "Properties": {"Link": "https://www.vf-easy.de", "raw": "' + STRING_ESCAPE(@msg, 'json') + '"}}'      
		exec otelo_raw..sp_http @apiurl, 'POST', @html
			  
		fetch next from gdm into @email
	end   
end;

/*
select top 5 
	_a.void, _a.e_src,
	_a.p_bookbus,
	_a.p_bookvfo,
	_a.p_bookcab,
	_a.p_bookcya,
	_a.p_bookdsl,
	_a.p_booknba,
	_a.p_bookote,

	a.book_business_soho_customers,
	a.book_vf,
	a.book_kabel,
	a.book_callya,
	a.book_dsl,
	a.nba_allowed,
	a.book_otelo
	--_a.e_cc, _a.e_ndc, _a.e_sn, _a.e_city, _a.e_zip, _a.e_street, _a.e_nr ,
	--_m.cc, _m.ndc, _m.sn, _m.city, _m.zip, _m.street, _m.nr
from _a 
inner join		otelo_Raw..accounts									a	on	a.internal_id		= _a.void 
where 
		1 = 1 
	and _a.p_src > 0;

select 
	void, v_src, a_src, p_src, e_src
from _a
where 
		1 = 1 
	and 
	(
			_a.v_src <> 0
		or	_a.a_src <> 0
		or	_a.p_src <> 0
		or	_a.e_src <> 0
	);


select * from otelo_raw..accounts;
select * from _a where void = '99999999';
select * from [easy4prod].[easy4_prod].am.[account] where void = '99999999';
select * from [easy4prod].[easy4_prod].am.[accounteposconfig] where id = '99999999';
select * from [easy4prod].[easy4_prod].am.[accountproperties] where id = '99999999';
update [easy4prod].[easy4_prod].am.[accounteposconfig] set ndc = '171' where id = '10019999';
update [easy4prod].[easy4_prod].am.[accountproperties] set bookotelo = 0 where id = '99999999';
*/

exec otelo_sso..gp_add_user_to_role '99999999-021', 'XTND_ShopManager'

select top 100 *
from otelo_portaldataneu..sys_log_middleware_daily
where brand = 'kabel' 
and username = '99999999-021'
order by l_changed desc;


select * from otelo_Raw..activation_draft order by l_changed desc

alter table otelo_raw..activation_draft add employee nvarchar(100);
alter table otelo_raw..activation_draft add username nvarchar(20);

update d set 
	d.employee = u.firstname + ' ' + u.surname,
	d.username = u.username
from otelo_raw..activation_draft d 
inner join otelo_raw..client c on c.sys_id = d.l_changed_by
inner join otelo_sso..[user] u on u.username = c.clUserName collate database_default 

alter table otelo_raw..activation_draft add constraint 
create index idx_activation_Draft_process on otelo_raw..activation_draft(process_id);