USE [otelo_raw]
GO

/****** Object:  StoredProcedure [dbo].[gp_get_user_list]    Script Date: 01/10/2022 16:52:18 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

alter PROCEDURE [dbo].[gp_get_user_list2] 
	@page int,
	@count int,
	@search NVARCHAR(100),	
	@status int,
	@total  int OUTPUT

AS
BEGIN

IF OBJECT_ID('tempdb..#UserTemp') IS NOT NULL
begin
        drop table #UserTemp
end

create table #UserTemp
(
	Id uniqueidentifier,
	Void nvarchar(500),
	Salutation	nvarchar(500),
	City	nvarchar(500),
	Street	nvarchar(500),
	Zip		nvarchar(500),
	Username	nvarchar(500),
	Firstname		nvarchar(500),
	Surname	nvarchar(500),
	Email		nvarchar(500),
	Mobile		nvarchar(500),
	[Status] nvarchar(500),
	Vl		nvarchar(500),
	Vb		nvarchar(500),
	Kam nvarchar(500),
	SsoStatus int,
	SsoStatusText nvarchar(500)
)
	
if @search is null
	insert into #UserTemp (Id, Void, Salutation, City, Street, Zip, Username, 
							Firstname, Surname, Email, Mobile, [Status], Vl, Vb, Kam, SsoStatus, SsoStatusText)
	select 
      t.*
    from
    (
        select
          u.[id],
		  a.[internal_id],
		  s27.name,
          a.[city],
          a.[address] as street,
          a.[zip],
          c.[employee_id],
          u.[firstname],
          u.[surname],
          u.[email],
          u.[mobile],
		  sc.txt as 'Status',
		  vl.txt as 'Vl',
		  vb.txt  as 'Vb', 
		  kam.txt  as 'Kam',
		  u.user_status_id,
		  ss.txt as SsoStatusText
        from otelo_raw..contacts as c
		inner join otelo_raw..accounts as a on a.l_id = c.account_id
		inner join otelo_sso..[user] as u on u.username collate database_default = c.employee_id collate database_default
		inner join otelo_sso..[salutation] as s27 on s27.l_id = isnull(u.[salutation_id], 3)
		left outer join all_structures as vb on vb.sttype_id = 16 and vb.st_id = a.filter_account
		left outer join all_structures as kam on kam.sttype_id = 64 and kam.st_id = a.Group16
		left outer join all_structures as vl on vl.sttype_id = 16 and vl.st_id = vb.parent_id
		left outer join all_structures as sc on sc.sttype_id = 118 and sc.st_id = a.status_code
		left outer join all_structures as ss on ss.sttype_id = 138 and ss.st_id = u.user_status_id
        Group by
          u.[id],
		  a.[internal_id],
		  s27.name,
          a.[city],
          a.[address],
          a.[zip],
          c.[employee_id],
          u.[firstname],
          u.[surname],
          u.[email],
          u.[mobile],
		  sc.txt,
		  vl.txt, 
		  vb.txt, 
		  kam.txt,
		  u.user_status_id,
		  ss.txt
     ) as t

else
	insert into #UserTemp (Id, Void, Salutation, City, Street, Zip, Username, 
							Firstname, Surname, Email, Mobile, [Status], Vl, Vb, Kam, SsoStatus, SsoStatusText)
	select 
      t.*
    from
    (
        select
          u.[id],
		  a.[internal_id],
		  s27.name,
          a.[city],
          a.[address] as street,
          a.[zip],
          c.[employee_id],
          u.[firstname],
          u.[surname],
          u.[email],
          u.[mobile],
		  sc.txt as 'Status',
		  vl.txt as 'Vl',
		  vb.txt  as 'Vb', 
		  kam.txt  as 'Kam',
		  u.user_status_id,
		  ss.txt as SsoStatusText
        from otelo_raw..contacts as c
		inner join otelo_raw..accounts as a on a.l_id = c.account_id
		inner join otelo_sso..[user] as u on u.username collate database_default = c.employee_id collate database_default
		inner join otelo_sso..[salutation] as s27 on s27.l_id = isnull(u.[salutation_id], 3)
		left outer join all_structures as vb on vb.sttype_id = 16 and vb.st_id = a.filter_account
		left outer join all_structures as kam on kam.sttype_id = 64 and kam.st_id = a.Group16
		left outer join all_structures as vl on vl.sttype_id = 16 and vl.st_id = vb.parent_id
		left outer join all_structures as sc on sc.sttype_id = 118 and sc.st_id = a.status_code
		left outer join all_structures as ss on ss.sttype_id = 138 and ss.st_id = u.user_status_id
		WHERE
			( -- search
				u.[city] like '%' + @search + '%'
				or a.[internal_id] like '%' + @search + '%'
				or s27.name like '%' + @search + '%'
				or u.[street] like '%' + @search + '%'
				or u.[zip] like '%' + @search + '%'
				or c.[employee_id] like '%' + @search + '%'
				or u.[firstname] like '%' + @search + '%'
				or u.[surname] like '%' + @search + '%'
				or u.[email] like '%' + @search + '%'
				or u.[username] like '%' + @search + '%'
			)
        Group by
          u.[id],
		  a.[internal_id],
		  s27.name,
          a.[city],
          a.[address],
          a.[zip],
          c.[employee_id],
          u.[firstname],
          u.[surname],
          u.[email],
          u.[mobile],
		  sc.txt,
		  vl.txt, 
		  vb.txt, 
		  kam.txt,
		  u.user_status_id,
		  ss.txt
     ) as t

	 if @status > 0 
		delete from #UserTemp where SsoStatus <> @status;

	set @total = (select count(1) from #UserTemp);
	 
	select * from #UserTemp
	ORDER BY Id desc
	OFFSET ((@page - 1) * @count) ROWS
	FETCH NEXT @count ROWS ONLY;
	
	IF OBJECT_ID('tempdb..#UserTemp') IS NOT NULL
	begin
			drop table #UserTemp
	end

	RETURN;
END
GO


