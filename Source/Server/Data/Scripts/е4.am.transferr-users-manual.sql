/*
select u.username, a.* 
from [easy4prod].[easy4_prod].am.[account] a 
left outer join [easy4prod].[easy4_prod].am.[user] u on u.void = a.id
where a.id in
(
'90721295',
'70680209',
'60857513',
'40672615',
'40856693',
'30856873',
'40680471',
'40680470',
'40672618'
)

select top 10 * from [easy4prod].[easy4_prod].am.[user];

select * from otelo_sso..[user] where username like '90721295%';
*/

--declare @t table (username varchar(100));

create table #t(username varchar(100));

-- prepare new
insert into #t(username)
select u.username
from otelo_sso..[user] u
where 
		1 = 1 
	and len(u.username) > 9
	and substring(u.username, 1, 8) in
(
'90721295',
'70680209',
'60857513',
'40672615',
'40856693',
'30856873',
'40680471',
'40680470',
'40672618'
);


insert into [easy4prod].[easy4_prod].am.[user]
(
	id,
	username, password, email, mobile, statusid , 
	typeid, created, void, firstname, surname,
	salutationid, positionid, pwchangeddate, birthdate
)
select 
	u.id,
	t.username, u.password, u.email, u.mobile, 1,
	1, getdate(), substring(u.username, 1, 8), u.firstname, u.surname,
	1, 7, getdate(), u.birthday
from #t t 
inner join otelo_sso..[user] u on u.username = t.username collate database_default 
 

insert into [easy4prod].[easy4_prod].am.[membership](userid, roleid)
select 
	uu.id, r.id
from otelo_sso..[user_membership] m 
inner join otelo_sso..[user] u on u.id = m.user_id 
inner join #t t on t.username = u.username collate database_default 
inner join otelo_sso..[role] r on r.id = m.role_id
inner join [easy4prod].[easy4_prod].am.[user] uu on uu.username = u.username collate database_default 
where 
	r.id in (select id from [easy4prod].[easy4_prod].am.[role]);