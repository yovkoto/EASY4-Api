--ActiveSatus is Set to 0 
-- 1. insert missing Option from easy3 in easy 4 

declare @rn as int
DECLARE @tbl TABLE
(
	[OsfKey] [nvarchar](max) NULL,
	[BrandId] [int] NOT NULL,
	[Type] [int] NOT NULL,
	[ActivationFee] [int] NULL,
	[MonthlyFee] [int] NULL,
	[Name] [nvarchar](max) NULL,
	[Key] [varchar](63) NULL,
	[ActiveStatus] [int] NOT NULL
)

insert into @tbl
select * from
(
	select 
	ss.osf_id,
	ss.brand_id [BrandId],
	ss.type_id [Type],
	ss.activation_fee [ActivationFee],
	ss.monthly_fee [MonthlyFee],
	ss.name [Name],
	ss.l_key [Key],
	0 [ActiveStatus] -->ActiveSatus is Set to 0 
	from otelo_raw..epm_act_validation_group as vg
	join otelo_raw..epm_act_service ss on ss.l_id = vg.service_id
	left  join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Option] o on o.[Key] = ss.l_key
	where o.Id is null 
) t

set @rn = @@ROWCOUNT
if @rn>0
begin
	insert into [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Option] 
	(
		[OsfKey],
		[BrandId] ,
		[Type] ,
		[ActivationFee] ,
		[MonthlyFee],
		[Name] ,
		[Key] ,
		[ActiveStatus] 
	)

	select [OsfKey],
		[BrandId] ,
		[Type] ,
		[ActivationFee] ,
		[MonthlyFee],
		[Name] ,
		[Key] ,
		[ActiveStatus] 
	 from @tbl
end

print 'insert missing option'
GO


-- 2. insert missing OptionS from easy3 in easy 4 
declare @rn as int
DECLARE @tbl TABLE
(
	[OsfKey] [nvarchar](max) NULL,
	[BrandId] [int] NOT NULL,
	[Type] [int] NOT NULL,
	[ActivationFee] [int] NULL,
	[MonthlyFee] [int] NULL,
	[Name] [nvarchar](max) NULL,
	[Key] [varchar](63) NULL,
	[ActiveStatus] [int] NOT NULL
)

insert into @tbl
select * from
(
	select 
	sss.osf_id,
	sss.brand_id [BrandId],
	sss.type_id [Type],
	sss.activation_fee [ActivationFee],
	sss.monthly_fee [MonthlyFee],
	sss.name [Name],
	sss.l_key [Key],
	0 [ActiveStatus]
		from dbo.fn_split(
		(select vg.services
		from otelo_raw..epm_act_validation_group as vg
	    join otelo_raw..epm_act_service ss on ss.l_id = vg.service_id
		), ';') t
		join otelo_raw..epm_act_service sss on sss.l_id = t.part
	    left  join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Option] o on o.[Key] = sss.l_key
		where o.[Key] is null
		


) t

set @rn = @@ROWCOUNT
if @rn>0
begin
	insert into [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Option] 
	(
		[OsfKey],
		[BrandId] ,
		[Type] ,
		[ActivationFee] ,
		[MonthlyFee],
		[Name] ,
		[Key] ,
		[ActiveStatus] 
	)

	select [OsfKey],
		[BrandId] ,
		[Type] ,
		[ActivationFee] ,
		[MonthlyFee],
		[Name] ,
		[Key] ,
		[ActiveStatus] 
	 from @tbl
end


print 'insert missing Options'
GO


-- 3. insert missing Product from easy3 in easy 4 

declare @rn as int
DECLARE @tbl TABLE
(
	[OsfKey] [nvarchar](max) NULL,
	[BrandId] [int] NOT NULL,
	[FamilyId] [int] NOT NULL,
	[Changed] [datetime2](7) NOT NULL,
	[ActivationFee] [int] NULL,
	[Name] [nvarchar](max) NULL,
	[Key] [varchar](63) NULL,
	[CreditDebitType] [int] NOT NULL,
	[monthlyFee] [int] NULL,
	[ActiveStatus] [int] NOT NULL,
	[CategoryId] [int] NOT NULL,
	[ActivationTypeId] [int] NOT NULL,
	[AgeValidation] [varchar](40) NULL,
	[CustomerTypeId] [int] NOT NULL
)

insert into @tbl
select * from
(
	select distinct
	p.osf_id [OsfKey],
	vg.brand_id [BrandId],-- p.brand_id => is 100->wrong
	p.family_id [FamilyId],
	GetDate() [Changed],
	p.activation_fee [ActivationFee],
	p.name [Name],
	p.l_key [Key],
	p.creditdebit_id [CreditDebitType],
	p.monthly_fee [MonthlyFee],
	0 [ActiveStatus],
	p.cat_id [CategoryId],
	p.activationtype_id [ActivationTypeId],
	p.age_validation [AgeValidation] ,
	p.customertype_id [CustomerTypeId]
	from otelo_raw..epm_act_validation_group as vg
	join otelo_raw..epm_act_product p on p.l_id = vg.product_id
	left  join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Product] pp on pp.[Key] = p.l_key
	where pp.Id is null 
) t

set @rn = @@ROWCOUNT
if @rn>0
begin
	insert into [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Product] 
	(
	   [OsfKey]
      ,[BrandId]
      ,[FamilyId]
      ,[Changed]
      ,[ActivationFee]
      ,[Name]
      ,[Key]
      ,[CreditDebitType]
      ,[monthlyFee]
      ,[ActiveStatus]
      ,[CategoryId]
      ,[ActivationTypeId]
      ,[AgeValidation]
      ,[CustomerTypeId]
	)

	select 
		[OsfKey]
      ,[BrandId]
      ,[FamilyId]
      ,[Changed]
      ,[ActivationFee]
      ,[Name]
      ,[Key]
      ,[CreditDebitType]
      ,[monthlyFee]
      ,[ActiveStatus]
      ,[CategoryId]
      ,[ActivationTypeId]
      ,[AgeValidation]
      ,[CustomerTypeId]
	 from @tbl
end

print 'insert missing Products'
GO


--4. Check for missing Hardwares from easy 3 in easy 4

declare @rn as int
DECLARE @tbl TABLE
(
	--[Id] [int] IDENTITY(1,1) NOT NULL,
	[OsfKey] [nvarchar](max) NULL,
	[BrandId] [int] NOT NULL,
	[ActivationFee] [int] NULL,
	[MonthlyFee] [int] NULL,
	[Name] [nvarchar](max) NULL,
	[Key] [varchar](63) NULL,
	[ActiveStatus] [int] NOT NULL
)

insert into @tbl
select * from
(
	select 
	s.osf_id,
	s.brand_id [BrandId],
	s.activation_fee [ActivationFee],
	s.monthly_fee [MonthlyFee],
	s.name [Name],
	s.l_key [Key],
	0 [ActiveStatus]
	from otelo_raw..epm_act_validation_group as vg
	join otelo_raw..epm_act_sub s on s.l_id = vg.sub_id
	left  join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Hardware] h on h.[Key] = s.l_key
	where h.Id is null 
		


) t

set @rn = @@ROWCOUNT
if @rn>0
begin
	insert into [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Hardware] 
	(
		[OsfKey]
      ,[BrandId]
      ,[ActivationFee]
      ,[MonthlyFee]
      ,[Name]
      ,[Key]
      ,[ActiveStatus]
	)

	select [OsfKey]
      ,[BrandId]
      ,[ActivationFee]
      ,[MonthlyFee]
      ,[Name]
      ,[Key]
      ,[ActiveStatus]
	 from @tbl
end

print 'insert missing Hardwares'
GO


--5. Insert OptionGroup and OptionGroupOption from easy 3 into easy 4



use otelo_raw;
 
insert into [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[OptionGroup] 
	(
		[BrandId],
		[ProductId] ,
		[HardwareId] ,
		[OptionId],
		[TypeId],
		[BusinesscaseId] ,
		[ActivationTypeId] ,
		[Changed]
	)

	select  
	vg.brand_id,
	p.Id, 
	s.Id,
	ss.Id,
	vg.type_id,
	vg.businesscase_id,
	vg.activationtype_id,
	GetDate()
	from otelo_raw..epm_act_validation_group as vg
	left join
	(
		select 
		p.l_key, p.l_id, pp.[Key], pp.Id
		from otelo_Raw..epm_act_product p 
		join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.Product pp on pp.[Key] = p.l_key
	) p
	on p.l_id = vg.product_id
	left join
	(
		select 
		s.l_key, s.l_id, h.[Key], h.Id
		from otelo_raw..epm_act_sub s
		join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.Hardware h on h.[Key] = s.l_key
	) s
	on s.l_id = vg.sub_id
	left join
	(
		select 
		ss.l_key, ss.l_id, o.[Key], o.Id
		from otelo_raw..epm_act_service ss 
	    join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Option] o on o.[Key] = ss.l_key
	) ss
	on ss.l_id = vg.service_id
	order by p.l_key,s.l_key,ss.l_key 

print 'inserting OptionGroup'
GO

DECLARE @DataID int, @DataIDMin int;
SELECT @DataID = Max([Id]) ,
@DataIDMin = Min([Id]) 
from [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[OptionGroup]

 WHILE @DataID>@DataIDMin-1
 BEGIN

 insert into [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[OptionGroupOption] 
	(
		[OptionGroupId],
		[OptionId]
	)
	select @DataID,*
	 from dbo.fn_split( (select top 1 Options from 
	(select  

	p.Id [ProductId],
	s.Id [HardwareId],
	ss.Id [OptionId],
	(
	   
	    select STRING_AGG(o.[Id], ';')
		from dbo.fn_split(vg.services, ';') t
		join otelo_Raw..epm_act_service ss on ss.l_id = t.part
		join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Option] o on o.[Key] = ss.l_key
	) Options
	from otelo_raw..epm_act_validation_group as vg
	left join
	(
		select 
		p.l_key, p.l_id, pp.[Key], pp.Id
		from otelo_Raw..epm_act_product p 
		join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.Product pp on pp.[Key] = p.l_key
	) p
	on p.l_id = vg.product_id
	left join
	(
		select 
		s.l_key, s.l_id, h.[Key], h.Id
		from otelo_raw..epm_act_sub s
		join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.Hardware h on h.[Key] = s.l_key
	) s
	on s.l_id = vg.sub_id
	left join
	(
		select 
		ss.l_key, ss.l_id, o.[Key], o.Id
		from otelo_raw..epm_act_service ss 
	    join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Option] o on o.[Key] = ss.l_key
	) ss
	on ss.l_id = vg.service_id
	) t2

	left join
	[EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[OptionGroup] ogg 
	on IsNull(ogg.[ProductId],0) =IsNull(t2.ProductId,0) and
		IsNull(ogg.[HardwareId],0)= IsNull(t2.HardwareId,0)  and
		IsNull(ogg.[OptionId],0)= IsNull(t2.OptionId,0)
   where ogg.Id = @DataID
) , ';') t
set @DataID =  @DataID  - 1
select @DataID
END

print 'inserting OptionGroupOption'
GO

