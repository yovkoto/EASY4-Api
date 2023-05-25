/*
update [easy4prod].[easy4_prod].am.[user] set password = 'sha1:1000:zU2WfxtREPtoF2NWSHHPVEdWdokR/uO1:YiAi/ioHLPXNlF0YrC9o2H1JEzF6TCsn' where username = '99999999-004';

delete from [easy4prod].[easy4_prod].am.AccountEposConfig

select * from [easy4prod].[easy4_prod].am.role
insert into [easy4prod].[easy4_prod].am.[role]
select * from [easy4prod].[easy4_prod].am.[role]

select r.name, u.*
from am.[user] u
inner join am.membership m on m.userid = u.id
inner join am.role r on r.id = m.roleid 
where 
	r.name like '%temo%'

create schema temp;

select * into temp.[user] from am.[user];
select * into temp.[role] from am.[role];
select * into temp.[membership] from am.[membership];
*/

if 1 = 0
begin 
	if 1 = 0 
	begin 
		delete from  [easy4prod].[easy4_prod].am.membership;
		delete from  [easy4prod].[easy4_prod].am.[role];
		delete from  [easy4prod].[easy4_prod].am.[UserSubstitution];
		delete from  [easy4prod].[easy4_prod].am.[user];
		delete from  [easy4prod].[easy4_prod].am.AccountProperties;
		delete from  [easy4prod].[easy4_prod].am.AccountEposConfig;
		delete from  [easy4prod].[easy4_prod].am.account;
	end;

	--select * from [easy4prod].[easy4_prod].am.account;
	--select * from [easy4prod].[easy4_prod].type.accounttype
	--select * from [easy4prod].[easy4_prod].type.accounttype
	--insert into [easy4prod].[easy4_prod].type.accounttype(name) values('b')
	--select distinct dealer_type from otelo_Raw..accounts;

	insert into [easy4prod].[easy4_prod].am.account
	(
		RegistrationDate, Id, AccountTypeId,
		StatusCode, Name, zip, city, 
		street, nr, nre, changed, created, 
		fnvoid, latitude, longitude, parentid, rmsid, 
		vpkn, level, unitysalesid, regionid, 
		sfform, sftype,
		controllerid, kamcontrollerid, kamname, vlname, vbname
	)
	select 
		a.account_since, a.internal_id, isnull(a.dealer_type, 0),

		case when a.status_code = 1 then 'AK' when a.status_code = 2 then 'OZ' when a.status_code = 3 then 'MZ' else 'ERR' end,
		a.name,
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

		a.vpkn,
		aa.SALES_FORCE_LEVEL,
		a.unity_sales_id,
		trim(isnull(a.nl_desc, '')), -- a.region_id,
	
		aa.SF_FORM_ID,
		aa.SF_TYPE_ID,

		a.Controller_id, a.KA_Controller_id, a.KAMName, a.VLName, a.VBName
	from otelo_Raw..accounts a 
	inner join otelo_temp..ssis_accounts2 aa on aa.SALES_FORCE_ID = a.internal_id
	left join otelo_temp..ssis_accounts_additional_structure s on s.SALES_FORCE_ID = a.internal_id
	;

	insert into [easy4prod].[easy4_prod].am.AccountProperties
	(
		id, created, bookManualDate, fraudCounter,

		bookvodafone, bookotelo, bookcable, bookdsl, booktivano, 
		bookcallya, bookbusiness, bookmanualdate, nbaallowed, vfvvlhardware,
		DigitalSignAllowed
	)
	select 
		a.internal_id, getdate(), booking_manual_date, fraud_counter,
		isnull(a.book_vf,0), isnull(a.book_otelo,0), isnull(a.book_kabel,0), isnull(a.book_dsl,0), isnull(a.book_tivano,0), 
		isnull(a.book_callya,0), isnull(a.book_business_soho_customers,0), null, isnull(a.nba_allowed,0), isnull(a.vvl_vf_hardware,0),
		isnull(a.ds_allowed,0)
	from otelo_Raw..accounts a 
	where	
			1 = 1
		and a.internal_id in (select id from [easy4prod].[easy4_prod].am.account)
	;
	
	/*
		fix mtan validation
	*/
	update p set 
		p.TanAuthDateSet	=	a.tan_auth_date_set,
		p.TanAuthExCustomer =	a.tan_auth_exCustomer
	from [easy4prod].[easy4_prod].am.AccountProperties p
	inner join otelo_Raw..accounts a on a.internal_id = p.id
	where not a.tan_auth_date_set is null 

	insert into [easy4prod].[easy4_prod].am.AccountEposConfig(id, cc, ndc, sn, zip, city, street, nr, nre)
	select 
		internal_id, 
		JSON_VALUE(a.model, '$.tel.cc')	,
		JSON_VALUE(a.model, '$.tel.ndc'),
		JSON_VALUE(a.model, '$.tel.sn')	,
		JSON_VALUE(a.model, '$.address.zip')	,
		JSON_VALUE(a.model, '$.address.city')	,
		JSON_VALUE(a.model, '$.address.street')	,
		JSON_VALUE(a.model, '$.address.nr')		,
		null
	from otelo_Raw..accounts a 
	where isnull(a.model, '') != '' and not a.model like '%"zip":null%'
	and a.internal_id in (select id from [easy4prod].[easy4_prod].am.Account)
	; 
	
	--delete from [easy4prod].[easy4_prod].am.[user];
	insert into [easy4prod].[easy4_prod].am.[user]
	(
		birthdate,
		Id, username, password, email, mobile,
		statusid, typeid, controllerid, changed, created,
		issuperuser, lastlogindate, positionid,
		void,
		firstname, surname, salutationId
	)
	select 
		u.birthday,
		u.id, u.username, u.password, u.email, u.mobile,
		u.user_status_id, u.user_type_id, u.controller_id, null, '2022-01-01',
		0, u.last_login_date, u.position_id,
		case 
			when len(u.username) > 8 then SUBSTRING(u.username, 1, 8)
			else null
		end,
		firstname, surname,
		case when isnull(u.salutation_id, 1) = 2 then 2 else 1 end
	from otelo_sso..[user] u
	where 
		1 = 1 
		and u.last_login_Date > '2022-01-01'
		and not email like 'Gelö%'
	;


	/*
		update sal
	*/
	update uu set 
		uu.salutationid = (case when isnull(u.salutation_id, 1) = 2 then 2 else 1 end)
	from [easy4prod].[easy4_prod].am.[user] uu
	inner join otelo_sso..[user] u on u.username = uu.username collate database_default 
	where not u.email like 'Gelö%'


	select * from [easy4prod].[easy4_prod].am.[role];
	select * from [easy4int].[easy4_test].am.[role];

	insert into [easy4prod].[easy4_prod].am.[role]
	(
		Id, Name, Description, IsSelectable, IsVisible, Label, RoleRights
	)
	select Id, Name, [Description], IsSelectable, IsVisible, Label, RoleRights  from [easy4int].[easy4_test].am.[role]
	--select Id, Name, [Description], Is_Selectable, Is_Visible, ui_Label  from otelo_sso..role
	;

	insert into [easy4prod].[easy4_prod].am.[membership]
	(
		userid, roleid
	)
	select distinct
		u.id, m.role_id
	from otelo_sso..[user] u 
	inner join otelo_sso..[user_membership] m on m.user_id = u.id
	where 
			1 = 1
		and u.username collate database_default  in (select username from [easy4prod].[easy4_prod].am.[user])
		and m.role_id in (select id from [easy4prod].[easy4_prod].am.[role])
	;

end;

select * from am.usertan order 

/*
	update position names if necessarry
*/
if 1 = 0 
begin 
	update pp set 
		pp.name = p.name 
	--select p.name, pp.name
	from otelo_sso..position p 
	inner join [easy4prod].[easy4_prod].[type].[UserPositionType] pp on pp.id = p.l_id ;
end;

/*
	check user filter
*/
select 
	u.username		,
	ft.name			,
	ft.id			,
	f.filtervalue
from am.[user] u
inner join am.useraccountfilter f on f.userid = u.id
inner join type.[accountfiltertype] ft on ft.id = f.AccountFilterTypeId
where 
	1 = 1 
	and u.username = 'fklh'
;


declare @i int 
exec am.sp_accountfilter 'fklh', null, null, null, 0, 100000, @i out
print @i

declare @i int 
exec am.sp_userFilter 'fklh', null,  null, null, null, 0, 10, @i out
print @i


/*****************************************************************************
** Desc: This proz will filter users according to given ctiteria
** Auth: sm
** Date: 2023-01-16
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-01-16  sm      v1
**  2   2023-01-23  sm      dynamic sort
**  3   2023-01-25  sm      pagination fixed 10/11
**  3   2023-01-26  sm      fix ordering
**  4   2023-03-28  sm      fitler with user
*******************************************************************************/
CREATE PROCEDURE [am].[sp_userFilter]
	@user		varchar(100)	,
	@needle		varchar(100)	,
	@status		int				,
	@type		int				,
	@sort		varchar(max)	,
    @start		int = 0			,
    @pageSize	int = 10		,
	@all		int = 0 output
AS
BEGIN
		/*
		declare		@user		varchar(100) = 'mpl',
					@needle		varchar(100) = null,
					@status		int			 = null,
					@type		int			 = null,
					@sort		varchar(max) = '',
					@start		int = 0		,
					@pageSize	int = 100000	,
					@all		int = 0		;
		*/

		DECLARE @sql	varchar(max)		,
				@uid	uniqueidentifier	,
				@ut		int					, -- user type
				@up		int					, -- position
				@fv		varchar(100)		, -- filter value
				@i		int			;

		select 
			@uid= id			,
			@ut	= typeId		,
			@up	= positionId	
		from am.[user] u 
		where username = @user;

		declare @t table (p int, id uniqueidentifier, void varchar(16), typeid int, username varchar(255), statuscode varchar(5));
		declare @f table (id varchar(16), void1 varchar(16), void2 varchar(16));

		print 'f'
		insert into @f
		exec am.sp_accountfilter @user, null, null, null, 0, 100000, @i out;

        set @sql = 'select 
			ROW_NUMBER() over(order by getdate()) as p ,
			u.id		,
			u.void		,
			u.typeid	,
			u.username	,
			a.StatusCode
		from am.[user] u
		inner join type.UserStatusType			ust on ust.id = u.statusid
		inner join type.UserPositionType		upt	on upt.id = u.positionid
		left outer join am.account				a	on a.id	  = u.void
		left outer join am.[user]				man on man.id = u.ManagerId
		where 
    			1 = 1 
    		' + (case when isnull(@needle, '') <> '' then ' AND	u.username like ''%' + @needle + '%'' ' else '' end) + '
    		' + (case when isnull(@status, 0) > 0 then ' AND u.statusid = ' + convert(varchar, @status) else '' end ) + '
			' + (case when isnull(@type, 0) > 0 then ' AND u.typeid = ' + convert(varchar, @type) else '' end ) + '
			' + (case when isnull(@sort, '') <> '' then ' order by ' + @sort else '' end);

	if @ut = 1 -- delaer 
		begin 
			print 'dealer do nothing'
		end
	else
		begin 	
			insert @t exec(@sql);

			if @ut = 2 -- vf
				begin
					delete t
					from @t t
					left outer join @f f on f.id = t.void 
					left outer join 
					(
						select 
							u.username 
						from am.useraccountfilter f
						inner join am.[user] u on u.id = f.userid
						where filtervalue in (select filtervalue from am.useraccountfilter where accountfiltertypeid = 3 and userid = @uid )
					) as af on af.username = t.username
					where 
							1 = 1 
						and ( f.id is null and af.username is null)

					-- restore index after deletinon
					update t set 
						t.p = tt.p
					from @t t 
					inner join 
					(
						select 
							username,
							row_number() over (order by p asc) as p
						from @t
					) as tt on tt.username = t.username;
				end
		end
		
	delete from @t where p < 0;

	SELECT @all = count(*) from @t;

    SELECT 
		id, username, statusCode, typeid
	FROM @t 
	WHERE p between @start AND (@start + (@pageSize - (case when @start = 0 then 0 else 1 end) ));
END
GO


/*****************************************************************************
** Desc: This proz will assig nthe given roles ';' to the user
** Auth: sm
** Date: 2023-01-16
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-04-14  sm      v1
*******************************************************************************/
create proc am.sp_addUserToRole 
	@user	varchar(max),
	@roles  varchar(max)
as 
begin 
	insert into am.membership(userid, roleid)
	select 
		u.id,
		r.id
	from dbo.fn_split(@roles, ';') as f
	inner join am.[role] r on r.name = f.part
	inner join am.[user] u on u.username = @user
	where 
			1 = 1 
		and not r.id in (select roleid from am.membership where userid = u.id);
end;
GO

/*****************************************************************************
** Desc: This proz will remove the given roles ';' from user
** Auth: sm
** Date: 2023-01-16
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-04-14  sm      v1
*******************************************************************************/
create proc am.sp_removeUserFromRole 
	@user	varchar(max),
	@roles  varchar(max)
as 
begin 

	delete m
	from am.membership m
	inner join am.[role] r on r.id = m.roleid
	inner join am.[user] u on u.id = m.userid
	inner join dbo.fn_split(@roles, ';') as f on f.part = r.name 
	where 
			1 = 1 
		and u.username = @user;
end;
go

CREATE FUNCTION [dbo].[fn_split]
(
    @sString nvarchar(MAX),
    @cDelimiter nchar(1)
)
RETURNS @tParts TABLE ( part nvarchar(2048) )
AS
BEGIN
    if @sString is null return
    declare     @iStart int,
                @iPos int
    if substring( @sString, 1, 1 ) = @cDelimiter 
    begin
        set     @iStart = 2
        insert into @tParts
        values( null )
    end
    else 
        set     @iStart = 1
    while 1=1
    begin
        set     @iPos = charindex( @cDelimiter, @sString, @iStart )
        if @iPos = 0
                set     @iPos = len( @sString )+1
        if @iPos - @iStart > 0                  
                insert into @tParts
                values  ( substring( @sString, @iStart, @iPos-@iStart ))
        else
                insert into @tParts
                values( null )
        set     @iStart = @iPos+1
        if @iStart > len( @sString ) 
                break
    end
    RETURN

END
GO

/*****************************************************************************
** Desc: This proz will query accounts according to given ctiteria
** Auth: sm
** Date: 2023-04-03
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-04-03  sm      v1
*******************************************************************************/
CREATE PROCEDURE [am].[sp_accountQuery]
	@user		varchar(100)			,
	@sort		varchar(100)			,
	@query		varchar(max)			,
    @start		int				= 0		,
    @pageSize	int				= 10	,
	@all		int				= 0 output
AS
BEGIN
		/*
			declare @i int 
			exec am.sp_accountQuery 'sm', null, 'TanAuthExCustomer = 1', 0, 111110, @i out
			print @i
		*/
		--;WITH t as 

	DECLARE @sql	varchar(max)		,
			@uid	uniqueidentifier	,
			@ut		int					, -- user type
			@up		int					, -- position
			@fv		varchar(100)		, -- filter value
			@i		int			;

	select 
		@uid= id			,
		@ut	= typeId		,
		@up	= positionId	
	from am.[user] u 
	where username = @user;

	declare @t table (p int, id varchar(16), voidl1 varchar(16), voidl2 varchar(16));

    set @sql = 'select 
		ROW_NUMBER() over(order by a.id) as p	,
		a.id									,
		h.voidl1								,
		h.voidl2
	from am.[account] a
	inner join am.AccountProperties		pp	on pp.id	= a.id 
	inner join type.AccountStatusType	ast on ast.id	= a.statusCode
	inner join type.AccountRegionType	art	on art.id	= a.regionId
	inner join am.VAccountHierarchy		h	on h.id		= a.id
	left outer join am.account			a2	on a2.id	= a.parentId
	left outer join am.account			a1	on a1.id	= a2.parentId
	where 
    		1 = 1 
		AND ' + @query + '
	order by a.id';

	print @sql

	insert @t exec(@sql);

    SELECT 
		id, voidl1, voidl2
	FROM @t 
	WHERE p between @start AND (@start + @pageSize);

	SELECT @all = count(*) from @t;
END
GO


if 1 = 0 
begin
	drop table am.accountproperties;
	drop table am.accounteposconfig;
	drop table am.AccessToken;
	drop table am.AccessIp;
	drop table am.account;

	drop view am.VAccountHierarchy;
	drop view am.VAccountBooking;

	drop proc [am].[sp_accountFilter];
	drop proc [am].[sp_userFilter];
	drop proc [am].[sp_orderFilter];
end
go

/*****************************************************************************
** Desc: Will return the structure level-void for the given account
** Auth: sm
** Date: 2023-05-09
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-05-09  sm      v1
*******************************************************************************/
create proc am.sp_getAccountStructure
	@id varchar(8)
as
begin
	declare @t  table(id varchar(8), voidl1 varchar(8), voidl2 varchar(8), [level] int);
	--declare @id varchar(8) = '50857007'; --'80700000';

	insert into @t(id, [level], voidl1, voidl2)
	select 
		a.id, a.level, v.voidl1, v.voidl2
	from am.account a 
	inner join am.VAccountHierarchy v on v.id = a.id
	where a.id = @id;

	insert into @t(id, [level], voidl1, voidl2)
	select 
		a.id, a.level, v.voidl1, v.voidl2
	from @t t 
	inner join @t tt on tt.id = t.id 
	inner join am.account a on a.parentid = t.id and a.level = 2
	inner join am.VAccountHierarchy v on v.id = a.id
	where 1 = 1 ;

	insert into @t(id, [level], voidl1, voidl2)
	select 
		a.id, a.level, v.voidl1, v.voidl2
	from @t t 
	inner join am.account a on a.parentid = t.id and a.level = 3
	inner join am.VAccountHierarchy v on v.id = a.id
	where 
			1 = 1 
		and t.level = 2;

	select * from @t
end
go

/*****************************************************************************
** Desc: Represents the account hierarchy
** Auth: sm
** Date: 2023-02-03
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-02-03  sm      v1
**  2   2023-03-27  sm      account.id switched
*******************************************************************************/
CREATE VIEW am.VAccountHierarchy as 
select 
	a.id	,
	a.level	,
	case when a.level = 3 then aa.id	else null	end as voidl2  ,
	case when a.level = 3 then aaa.id	else aa.id	end as voidl1
from am.account a 
left outer join am.account as aa	on	aa.id	= a.parentid
left outer join am.account as aaa	on	aaa.id	= aa.parentid 
go


/*****************************************************************************
** Desc: Deliver the booking rights for all account 
** Auth: sm
** Date: 2023-02-03
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-02-03  sm      v1
*******************************************************************************/
CREATE view [am].[VAccountBooking] as 
select 
	tt.Void,
	cast(tt.bookvodafone as bit) as bookvodafone,
	cast(tt.bookotelo as bit) as bookotelo,
	cast(tt.nbaallowed as bit) as nbaallowed,
	cast(tt.bookcable as bit) as bookcable,
	cast(tt.bookdsl as bit) as bookdsl,
	cast(tt.bookunity as bit) as bookunity,
	cast(tt.bookcallya as bit) as bookcallya,
	cast(tt.BookVodafoneHardware as bit) as BookVodafoneHardware
from 
(
	select 
		t.Void,
		case 
			when t.p1 = 1 then 1 
			else 0
		end as bookotelo,
		case 
			when t.p1 = 1 or t.p2 = 1 or t.p4 = 1 then 1 
			else 0
		end as bookvodafone,
		case 
			when t.p1 = 1 or t.p2 = 1 or t.p4 = 1 then 1 
			else 0
		end as nbaallowed,
		case 
			when (t.p1 = 1 or t.p2 = 1 or t.p3 = 1) and isnull(t.fnVoid, '') <> '' then 1 
			else 0 
		end as bookdsl,
		case 
			when (t.p1 = 1 or t.p2 = 1 or t.p3 = 1) and isnull(t.VPKN, '') <> '' then 1 
			else 0 
		end as bookcable,
		case 
			when (t.p1 = 1 or t.p2 = 1 or t.p3 = 1) and isnull(t.UnitySalesId, '') <> '' then 1 
			else 0 
		end as bookunity,
		t.p5 as bookcallya,
		t.p6 as BookVodafoneHardware
	from 
	(
	select 
		a.Void	,
		a.VPKN,
		a.fnVoid,
		a.UnitySalesId,
		case when p1.form is null then 0 else 1 end as p1,
		case when p2.form is null then 0 else 1 end as p2,
		case when p3.form is null then 0 else 1 end as p3,
		case when p4.form is null then 0 else 1 end as p4,
		case when p5.form is null then 0 else 1 end as p5,
		case when p6.form is null then 0 else 1 end as p6
	from am.account a 
	-- Brand - Paket 1 Freigabe(Vodafone Mobilfunk, otelo, DSL, Kable + TV, Unity)
	left outer join am.AccountBookingPackage p1 on p1.form = a.SfForm and p1.[type] = a.SfType and p1.packageid = 1
	-- Brand - Pakte 2 Freigabe(Vodafone Mobilfunk, DSL, Kabel + TV, Unity)
	left outer join am.AccountBookingPackage p2 on p2.form = a.SfForm and p2.[type] = a.SfType and p2.packageid = 2
	-- Brand - Paket 3 Freigabe(DSL, Kabel + TV, Unity)
	left outer join am.AccountBookingPackage p3 on p3.form = a.SfForm and p3.[type] = a.SfType and p3.packageid = 3
	-- Brand - Paket 4 Freigabe(Vodafone Mobilfunk)
	left outer join am.AccountBookingPackage p4 on p4.form = a.SfForm and p4.[type] = a.SfType and p4.packageid = 4
	-- Brand - Paket 5 Freigabe(Prepaid)
	left outer join am.AccountBookingPackage p5 on p5.form = a.SfForm and p5.[type] = a.SfType and p5.packageid = 5
	-- Brand - Paket 6 Freigabe(Auftragsversandhandel bei VVL)
	left outer join am.AccountBookingPackage p6 on p6.form = a.SfForm and p6.[type] = a.SfType and p6.packageid = 6
	) as t
) as tt 

GO


/*****************************************************************************
** Desc: This proz will filter accounts according to given ctiteria
** Auth: sm
** Date: 2023-01-17
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-01-17  sm      v1
**  2   2023-02-05  sm      hierarchy added
**  3   2023-02-21  sm      user account filter
**  4   2023-03-27  sm      account.id switched
*******************************************************************************/
CREATE PROCEDURE [am].[sp_accountFilter]
	@user		varchar(100)			,
	@needle		varchar(100)			,
	@status		varchar(2)		= null	,
	@region		varchar(100)	= null	,	
    @start		int				= 0		,
    @pageSize	int				= 10	,
	@all		int				= 0 output
AS
BEGIN
		/*
			declare @i int 
			exec am.sp_accountfilter 'sm', '99', null, null, 0, 10, @i out
			print @i
		*/
		--;WITH t as 

		declare @t table (id varchar(16));

		-- append by admin
		insert into @t(id)
		select a.id
		from am.Account a
		inner join am.UserAccountFilter f on f.AccountFilterTypeId = 4
		inner join am.[User] u on u.id = f.userid
		where 
			1 = 1 
			and f.AccountFilterTypeId = 4
			and u.Username = @user;

		-- append by controllerid
		insert into @t(id)
		select a.id
		from am.Account a
		inner join am.UserAccountFilter f on f.FilterValue = a.ControllerId
		inner join am.[User] u on u.id = f.userid
		left outer join @t t on t.id = a.Id
		where 
			1 = 1 
			and t.id is null
			and f.AccountFilterTypeId = 1
			and u.Username = @user;

		-- append by region
		insert into @t(id)
		select a.id
		from am.Account a
		inner join am.UserAccountFilter f on f.FilterValue = a.RegionId
		inner join am.[User] u on u.id = f.userid
		left outer join @t t on t.id = a.Id
		where 
			1 = 1 
			and t.id is null
			and f.AccountFilterTypeId = 3
			and u.Username = @user;

        select 
			ROW_NUMBER() over(order by a.id) as p	,
			a.id									,
			h.voidl1								,
			h.voidl2
		into #t
		from am.[account] a
		inner join @t						t	on t.id		= a.Id
		inner join type.AccountStatusType	ast on ast.id	= a.statusCode
		inner join type.AccountRegionType	art	on art.id	= a.regionId
		inner join am.VAccountHierarchy		h	on h.id		= a.id
		left outer join am.account			a2	on a2.id	= a.parentId
		left outer join am.account			a1	on a1.id	= a2.parentId
		where 
    			1 = 1 
    		and a.id like '%' + isnull(@needle, '') + '%'
    		and 1 =
    		(
    			case 
    				when @status is null or @status = '0'	then 1	-- all
    				when @status = a.statusCode				then 1	-- single
    				else 0									-- reject
    			end
    		)
    		and 1 =
    		(
    			case 
    				when @region is null			then 1	-- all
    				when @region = a.regionId		then 1	-- single
    				else 0									-- reject
    			end
    		)
		order by a.id;

    SELECT 
		id, voidl1, voidl2
	FROM #t 
	WHERE p between @start AND (@start + @pageSize);

	SELECT @all = count(*) from #t;
END
GO


/*****************************************************************************
** Desc: This proz will filter users according to given ctiteria
** Auth: sm
** Date: 2023-01-16
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-01-16  sm      v1
**  2   2023-01-23  sm      dynamic sort
**  3   2023-01-25  sm      pagination fixed 10/11
**  3   2023-01-26  sm      fix ordering
*******************************************************************************/
CREATE PROCEDURE [am].[sp_userFilter]
	@user		varchar(100),
	@needle		varchar(100),
	@status		int			,
	@type		int			,
	@sort		varchar(max),
    @start		int = 0		,
    @pageSize	int = 10	,
	@all		int = 0 output
AS
BEGIN
		DECLARE @sql varchar(max);
		/*
			debug

			declare @i int 
			exec am.sp_userFilter null, 0, 0, 'username desc', 0, 10, @i out 
			print @i
		*/
		--;WITH t as 
		declare @t table (p int, id uniqueidentifier, username varchar(255), statuscode varchar(5));
		--select -1 as p, newid() as id, '' as username, '' as statuscode into #t;

		--select * from #t;

        set @sql = 'select 
			ROW_NUMBER() over(order by getdate()) as p ,
			u.id		,
			u.username	,
			a.StatusCode
		from am.[user] u
		inner join type.UserStatusType			ust on ust.id = u.statusid
		inner join type.UserPositionType		upt	on upt.id = u.positionid
		left outer join am.account				a	on a.id	  = u.void
		left outer join am.[user]				man on man.id = u.ManagerId
		where 
    			1 = 1 
    		' + (case when isnull(@needle, '') <> '' then ' AND	u.username like ''%' + @needle + '%'' ' else '' end) + '
    		' + (case when isnull(@status, 0) > 0 then ' AND u.statusid = ' + convert(varchar, @status) else '' end ) + '
			' + (case when isnull(@type, 0) > 0 then ' AND u.typeid = ' + convert(varchar, @type) else '' end ) + '
			' + (case when isnull(@sort, '') <> '' then ' order by ' + @sort else '' end);

	--print '[' + convert(varchar, @start) + '][' + convert(varchar, @pageSize) + ']' 
	--print @sql

	insert @t exec(@sql);

	delete from @t where p < 0;

	SELECT @all = count(*) from @t;

    SELECT 
		id, username, statusCode
	FROM @t 
	WHERE p between @start AND (@start + (@pageSize - (case when @start = 0 then 0 else 1 end) ));
END
GO


/*****************************************************************************
** Desc: This proz will filter orders according to given ctiteria
** Auth: gp
** Date: 2023-02-01
******************************************************************************
** Change History
******************************************************************************
** PR   Date	    Author	Description	
** --   ----------	-------	------------------------------------
**  1   2023-02-01  gp      v1
**  2   2023-04-24  sm      user filter
*******************************************************************************/
CREATE PROCEDURE [shop].[sp_orderFilter]
	@user		varchar(100)			,
	@needle		varchar(100)			,
	@status		varchar(2)		= null	,
    @start		int				= 0		,
    @pageSize	int				= 10	,
	@all		int				= 0 output
AS
BEGIN
		/*
			declare @i int 
			exec am.sp_accountfilter 'NTU', '', null, null, 0, 1000000, @i out;
			print @i

			declare @i int 
			exec shop.sp_orderFilter1 'NTU', '', null, 0, 100000, @i out
			print @i
		*/
		--;WITH t as 
		declare @i int;

		declare @t table (p int, id uniqueidentifier, void varchar(16), typeid int, username varchar(255), statuscode varchar(5));
		declare @f table (id varchar(16), void1 varchar(16), void2 varchar(16));

		insert into @f
		exec am.sp_accountfilter @user, '', null, null, 0, 1000000, @i out;

        select 
			ROW_NUMBER() over(order by a.id) as p ,
			a.id	as void	,
			o.id			
		into #t
		from shop.[Order] o 
		inner join am.[account]			a	on	a.id = o.Void
		inner join @f					f	on	f.id = o.Void
		where 
    			1 = 1 
    		and a.id like '%' + isnull(@needle, '') + '%'
    		and 1 =
    		(
    			case 
    				when @status is null or @status = '0'	then 1	-- all
    				when @status = o.StatusId				then 1	-- single
    				else 0									-- reject
    			end
    		)
		order by o.Created desc;

	declare @end int = @start + @pageSize

	if @start > 0
		set @end = @end - 1

    SELECT 
		t.id, t.void , cast(sum(isnull(op.amount, 0)) as int) as productsCount
	FROM #t as t 
	inner join shop.OrderProduct	op	on	op.orderid = t.id
	WHERE p between @start AND (@end)
	GROUP BY t.id, t.void;

	SELECT @all = count(*) from #t;
END
GO

/*
	tables
*/

if 1 = 0 
begin 
	if 'accessip' = ''
	begin
		CREATE TABLE [am].[AccessIp](
			[Id] [int] IDENTITY(1,1) NOT NULL,
			[Ip] [nvarchar](max) NULL,
			[UserId] [uniqueidentifier] NOT NULL,
			[AccountId] [nvarchar](16) NULL,
			[ApplicationId] [uniqueidentifier] NOT NULL,
		 CONSTRAINT [PK_AccessIp] PRIMARY KEY CLUSTERED 
		(
			[Id] ASC
		)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

		ALTER TABLE [am].[AccessIp]  WITH CHECK ADD  CONSTRAINT [FK_AccessIp_Account_AccountId] FOREIGN KEY([AccountId])
		REFERENCES [am].[Account] ([Id]);

		ALTER TABLE [am].[AccessIp] CHECK CONSTRAINT [FK_AccessIp_Account_AccountId]

		ALTER TABLE [am].[AccessIp]  WITH CHECK ADD  CONSTRAINT [FK_AccessIp_ApplicationType_ApplicationId] FOREIGN KEY([ApplicationId])
		REFERENCES [am].[ApplicationType] ([Id])
		ON DELETE CASCADE

		ALTER TABLE [am].[AccessIp] CHECK CONSTRAINT [FK_AccessIp_ApplicationType_ApplicationId]

		ALTER TABLE [am].[AccessIp]  WITH CHECK ADD  CONSTRAINT [FK_AccessIp_User_UserId] FOREIGN KEY([UserId])
		REFERENCES [am].[User] ([Id])
		ON DELETE CASCADE

		ALTER TABLE [am].[AccessIp] CHECK CONSTRAINT [FK_AccessIp_User_UserId]
	end

	if 'AccessToken' = ''
	begin
		CREATE TABLE [am].[AccessToken](
			[Id] [int] IDENTITY(1,1) NOT NULL,
			[Token] [nvarchar](max) NULL,
			[UserId] [uniqueidentifier] NOT NULL,
			[ApplicationId] [uniqueidentifier] NOT NULL,
		 CONSTRAINT [PK_AccessToken] PRIMARY KEY CLUSTERED 
		(
			[Id] ASC
		)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

		ALTER TABLE [am].[AccessToken]  WITH CHECK ADD  CONSTRAINT [FK_AccessToken_ApplicationType_ApplicationId] FOREIGN KEY([ApplicationId])
		REFERENCES [am].[ApplicationType] ([Id])
		;--ON DELETE CASCADE;

		ALTER TABLE [am].[AccessToken] CHECK CONSTRAINT [FK_AccessToken_ApplicationType_ApplicationId];

		ALTER TABLE [am].[AccessToken]  WITH CHECK ADD  CONSTRAINT [FK_AccessToken_User_UserId] FOREIGN KEY([UserId])
		REFERENCES [am].[User] ([Id])
		;--ON DELETE CASCADE;

		ALTER TABLE [am].[AccessToken] CHECK CONSTRAINT [FK_AccessToken_User_UserId];
	end

	if 'Account' = ''
	begin
		CREATE TABLE [am].[Account](
			[Id] [nvarchar](16) NOT NULL,
			[StatusCode] [nvarchar](31) NULL,
			[Name] [nvarchar](128) NULL,
			[Zip] [nvarchar](max) NULL,
			[City] [nvarchar](max) NULL,
			[Street] [nvarchar](max) NULL,
			[Nr] [nvarchar](max) NULL,
			[Nre] [nvarchar](max) NULL,
			[Changed] [datetime2](7) NULL,
			[Created] [datetime2](7) NOT NULL,
			[Fnvoid] [nvarchar](16) NULL,
			[Latitude] [real] NULL,
			[Level] [int] NOT NULL,
			[Longitude] [real] NULL,
			[ParentId] [nvarchar](16) NULL,
			[RmsId] [nvarchar](16) NULL,
			[Vpkn] [nvarchar](16) NULL,
			[Email] [nvarchar](max) NULL,
			[Fon] [nvarchar](max) NULL,
			[SfForm] [nvarchar](2) NULL,
			[SfType] [nvarchar](2) NULL,
			[UnitySalesId] [varchar](15) NULL,
			[RegionId] [nvarchar](31) NULL,
			[KamControllerId] [nvarchar](max) NULL,
			[KamName] [nvarchar](max) NULL,
			[ControllerId] [nvarchar](max) NULL,
			[VbName] [nvarchar](max) NULL,
			[VlName] [nvarchar](max) NULL,
			[AccountTypeId] [int] NOT NULL
		 CONSTRAINT [PK_Accounts] PRIMARY KEY CLUSTERED 
		(
			[Id] ASC
		)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

		ALTER TABLE [am].[Account] ADD  CONSTRAINT [DF__Account__Level__36F11965]  DEFAULT ((0)) FOR [Level];

		ALTER TABLE [am].[Account] ADD  DEFAULT ((0)) FOR [AccountTypeId];

		--ALTER TABLE [am].[Account] ADD  DEFAULT (N'x') FOR [Id];

		ALTER TABLE [am].[Account]  WITH CHECK ADD  CONSTRAINT [FK_Account_AccountRegionType_RegionId] FOREIGN KEY([RegionId])
		REFERENCES [type].[AccountRegionType] ([Id]);

		ALTER TABLE [am].[Account] CHECK CONSTRAINT [FK_Account_AccountRegionType_RegionId];

		ALTER TABLE [am].[Account]  WITH CHECK ADD  CONSTRAINT [FK_Account_AccountStatusType_StatusCode] FOREIGN KEY([StatusCode])
		REFERENCES [type].[AccountStatusType] ([Id]);

		ALTER TABLE [am].[Account] CHECK CONSTRAINT [FK_Account_AccountStatusType_StatusCode];

		ALTER TABLE [am].[Account]  WITH CHECK ADD  CONSTRAINT [FK_Account_AccountType_AccountTypeId] FOREIGN KEY([AccountTypeId])
		REFERENCES [type].[AccountType] ([Id])
		;--ON DELETE CASCADE;

		ALTER TABLE [am].[Account] CHECK CONSTRAINT [FK_Account_AccountType_AccountTypeId];
	end

	if 'AccountEposConfig' = ''
	begin
		CREATE TABLE [am].[AccountEposConfig](
			[Id] [nvarchar](16) NOT NULL,
			[Cc] [nvarchar](5) NULL,
			[Ndc] [nvarchar](10) NULL,
			[Sn] [nvarchar](20) NULL,
			[Zip] [nvarchar](max) NULL,
			[City] [nvarchar](max) NULL,
			[Street] [nvarchar](max) NULL,
			[Nr] [nvarchar](max) NULL,
			[Nre] [nvarchar](max) NULL,
		 CONSTRAINT [PK_AccountEposConfig] PRIMARY KEY CLUSTERED 
		(
			[Id] ASC
		)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

		ALTER TABLE [am].[AccountEposConfig]  WITH CHECK ADD  CONSTRAINT [FK_AccountEposConfig_Account_Id] FOREIGN KEY([Id])
		REFERENCES [am].[Account] ([Id])
		;--ON DELETE CASCADE;

		ALTER TABLE [am].[AccountEposConfig] CHECK CONSTRAINT [FK_AccountEposConfig_Account_Id];
	end

	if 'AccountProperties' = ''
	begin
		CREATE TABLE [am].[AccountProperties](
			[Id] [nvarchar](16) NOT NULL,
			[Changed] [datetime2](7) NULL,
			[BookVodafone] [bit] NOT NULL,
			[BookOtelo] [bit] NOT NULL,
			[BookCable] [bit] NOT NULL,
			[BookDsl] [bit] NOT NULL,
			[BookTivano] [bit] NOT NULL,
			[BookCallya] [bit] NOT NULL,
			[Created] [datetime2](7) NOT NULL,
			[BookBusiness] [bit] NOT NULL,
			[BookManualDate] [datetime2](7) NULL,
			[NbaAllowed] [bit] NOT NULL,
			[VfVvlHardware] [bit] NOT NULL,
			[Creator] [nvarchar](max) NULL,
			[Name] [nvarchar](max) NULL,
			[State] [int] NULL,
			[ParkingEnabled] [bit] NOT NULL,
			[TanAuthDateSet] [datetime2](7) NULL,
			[KabelOrderState] [bit] NOT NULL,
			[BookHardwarelistBNTmnpDCS] [bit] NOT NULL,
			[FraudCounter] [bit] NOT NULL,
			[BuvLimit] [bit] NOT NULL,
			[FreeTextCMallowed] [bit] NOT NULL,
			[RegionId] [int] NULL,
			[BookUnity] [bit] NOT NULL,
			[TanAuthExCustomer] [bit] NOT NULL,
			[TanAuthExtCustomer] [bit] NULL,
			[DigitalSignAllowed] [bit] NOT NULL,
		 CONSTRAINT [PK_AccountProperties] PRIMARY KEY CLUSTERED 
		(
			[Id] ASC
		)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

		ALTER TABLE [am].[AccountProperties] ADD  CONSTRAINT [DF__AccountPr__BookB__1A1FD08D]  DEFAULT (CONVERT([bit],(0))) FOR [BookBusiness];

		ALTER TABLE [am].[AccountProperties] ADD  CONSTRAINT [DF__AccountPr__NbaAl__1B13F4C6]  DEFAULT (CONVERT([bit],(0))) FOR [NbaAllowed];

		ALTER TABLE [am].[AccountProperties] ADD  CONSTRAINT [DF__AccountPr__VfVvl__1C0818FF]  DEFAULT (CONVERT([bit],(0))) FOR [VfVvlHardware];

		ALTER TABLE [am].[AccountProperties] ADD  CONSTRAINT [DF__AccountPr__Parki__20CCCE1C]  DEFAULT (CONVERT([bit],(0))) FOR [ParkingEnabled];

		ALTER TABLE [am].[AccountProperties] ADD  CONSTRAINT [DF__AccountPr__Kabel__2E26C93A]  DEFAULT (CONVERT([bit],(0))) FOR [KabelOrderState];

		ALTER TABLE [am].[AccountProperties] ADD  CONSTRAINT [DF__AccountPr__BookH__2F1AED73]  DEFAULT (CONVERT([bit],(0))) FOR [BookHardwarelistBNTmnpDCS];

		ALTER TABLE [am].[AccountProperties] ADD  CONSTRAINT [DF__AccountPr__Fraud__300F11AC]  DEFAULT ((0)) FOR [FraudCounter];

		ALTER TABLE [am].[AccountProperties] ADD  CONSTRAINT [DF__AccountPr__BuvLi__310335E5]  DEFAULT (CONVERT([bit],(0))) FOR [BuvLimit];

		ALTER TABLE [am].[AccountProperties] ADD  CONSTRAINT [DF__AccountPr__FreeT__31F75A1E]  DEFAULT (CONVERT([bit],(0))) FOR [FreeTextCMallowed];

		ALTER TABLE [am].[AccountProperties] ADD  DEFAULT (CONVERT([bit],(0))) FOR [BookUnity];

		ALTER TABLE [am].[AccountProperties] ADD  DEFAULT (CONVERT([bit],(0))) FOR [TanAuthExCustomer];

		ALTER TABLE [am].[AccountProperties] ADD  DEFAULT ((0)) FOR [TanAuthExtCustomer];

		ALTER TABLE [am].[AccountProperties] ADD  DEFAULT (CONVERT([bit],(0))) FOR [DigitalSignAllowed];

		ALTER TABLE [am].[AccountProperties]  WITH CHECK ADD  CONSTRAINT [FK_AccountProperties_Account_Id] FOREIGN KEY([Id])
		REFERENCES [am].[Account] ([Id])
		;--ON DELETE CASCADE;

		ALTER TABLE [am].[AccountProperties] CHECK CONSTRAINT [FK_AccountProperties_Account_Id];
	end

	if 'user' = ''
	begin
		CREATE TABLE [am].[User](
			[Id] [uniqueidentifier] NOT NULL,
			[Username] [nvarchar](max) NULL,
			[Password] [nvarchar](max) NULL,
			[Email] [nvarchar](max) NULL,
			[Mobile] [nvarchar](max) NULL,
			[StatusId] [int] NOT NULL,
			[TypeId] [int] NOT NULL,
			[ControllerId] [nvarchar](max) NULL,
			[Changed] [datetime2](7) NULL,
			[Created] [datetime2](7) NOT NULL,
			[IsSuperuser] [bit] NULL,
			[LastLoginDate] [datetime2](7) NULL,
			[PositionId] [int] NOT NULL,
			[PwTryBlocked] [int] NOT NULL,
			[PwTryBlockedTime] [datetime2](7) NULL,
			[PwTryCounter] [int] NOT NULL,
			[Void] [nvarchar](max) NULL,
			[Firstname] [nvarchar](max) NULL,
			[Surname] [nvarchar](max) NULL,
			[TotpSecret] [nvarchar](max) NULL,
			[PwChangedDate] [datetime2](7) NULL,
			[SalutationId] [int] NOT NULL,
			[ManagerId] [uniqueidentifier] NULL,
		 CONSTRAINT [PK_User] PRIMARY KEY CLUSTERED 
		(
			[Id] ASC
		)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

		ALTER TABLE [am].[User] ADD  DEFAULT ('0001-01-01T00:00:00.0000000') FOR [Created];

		ALTER TABLE [am].[User] ADD  DEFAULT ((0)) FOR [PositionId];

		ALTER TABLE [am].[User] ADD  DEFAULT ((0)) FOR [PwTryBlocked];

		ALTER TABLE [am].[User] ADD  DEFAULT ((0)) FOR [PwTryCounter];

		ALTER TABLE [am].[User] ADD  DEFAULT ((0)) FOR [SalutationId];

		ALTER TABLE [am].[User]  WITH CHECK ADD  CONSTRAINT [FK_User_SalutationType_SalutationId] FOREIGN KEY([SalutationId])
		REFERENCES [type].[SalutationType] ([Id])
		;--ON DELETE CASCADE;

		ALTER TABLE [am].[User] CHECK CONSTRAINT [FK_User_SalutationType_SalutationId];

		ALTER TABLE [am].[User]  WITH CHECK ADD  CONSTRAINT [FK_User_UserPositionType_PositionId] FOREIGN KEY([PositionId])
		REFERENCES [type].[UserPositionType] ([Id])
		;--ON DELETE CASCADE;

		ALTER TABLE [am].[User] CHECK CONSTRAINT [FK_User_UserPositionType_PositionId];

		ALTER TABLE [am].[User]  WITH CHECK ADD  CONSTRAINT [FK_User_UserStatusType_StatusId] FOREIGN KEY([StatusId])
		REFERENCES [type].[UserStatusType] ([Id])
		;--ON DELETE CASCADE;

		ALTER TABLE [am].[User] CHECK CONSTRAINT [FK_User_UserStatusType_StatusId];

		ALTER TABLE [am].[User]  WITH CHECK ADD  CONSTRAINT [FK_User_UserType_TypeId] FOREIGN KEY([TypeId])
		REFERENCES [type].[UserType] ([Id])
		;--ON DELETE CASCADE;

		ALTER TABLE [am].[User] CHECK CONSTRAINT [FK_User_UserType_TypeId];
	end

	if 'UserSubstitution' = ''
	begin
		CREATE TABLE [am].[UserSubstitution](
			[Id] [uniqueidentifier] NOT NULL,
			[From] [datetime2](7) NOT NULL,
			[To] [datetime2](7) NULL,
			[SourceId] [uniqueidentifier] NOT NULL,
			[TargetId] [uniqueidentifier] NOT NULL,
		 CONSTRAINT [PK_UserSubstitution] PRIMARY KEY CLUSTERED 
		(
			[Id] ASC
		)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY];

		ALTER TABLE [am].[UserSubstitution]  WITH CHECK ADD  CONSTRAINT [FK_UserSubstitution_User_SourceId] FOREIGN KEY([SourceId])
		REFERENCES [am].[User] ([Id]);

		ALTER TABLE [am].[UserSubstitution] CHECK CONSTRAINT [FK_UserSubstitution_User_SourceId];

		ALTER TABLE [am].[UserSubstitution]  WITH CHECK ADD  CONSTRAINT [FK_UserSubstitution_User_TargetId] FOREIGN KEY([TargetId])
		REFERENCES [am].[User] ([Id]);

		ALTER TABLE [am].[UserSubstitution] CHECK CONSTRAINT [FK_UserSubstitution_User_TargetId];
	end

	if 'accessip' = ''
	begin
	end

	if 'accessip' = ''
	begin
	end

	if 'accessip' = ''
	begin
	end
end