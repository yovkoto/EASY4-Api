DECLARE @brandId int = 999;

/*	
	[easy4int].[easy4_test]
*/

select s.l_key, s.name, s.brand_id, o.[key]
from [sql1\sql1].[otelo_raw].dbo.epm_act_service s 
left outer join [easy4prod].[easy4_prod].epm.[option] o on o.[key] = s.l_key
where 
		1 = 1 
	and s.brand_id in (1, 100) 
	and s.l_key in (select part from otelo_raw.dbo.fn_split('MAILBOX;MESSAGE;NRDEFJA;SO_SO;YOUAGEVAL', ';'))
;

DELETE o
FROM [easy4int].[easy4_test].epm.[OptionMap] o
INNER JOIN [easy4int].[easy4_test].epm.productHardware ph on ph.id = o.productHardwareId
INNER JOIN [easy4int].[easy4_test].epm.Product p on p.id = ph.productId
where p.brandId = @brandId;

delete from [easy4int].[easy4_test].epm.[optionexclude] where OptionId in (select id from [easy4int].[easy4_test].epm.[option] where brandId = @brandId);
delete from [easy4int].[easy4_test].epm.[ProductHardware] where productId in (select id from [easy4int].[easy4_test].epm.product where brandId  = @brandId);
delete from [easy4int].[easy4_test].epm.[ProductProperty] where productId in (select id from [easy4int].[easy4_test].epm.product where brandId  = @brandId);
delete from [easy4int].[easy4_test].epm.[hardware] where brandId  = @brandId;
delete from [easy4int].[easy4_test].epm.[option] where brandId  = @brandId;
delete from [easy4int].[easy4_test].epm.product where brandId  = @brandId;

insert into [easy4int].[easy4_test].epm.product ([key], name, monthlyFee, activationFee, brandId, creditDebitType, familyId, changed, osfKey) 
select l_key, name, monthly_fee, activation_fee, @brandId, CreditDebit_id, family_id, getdate(), osf_id from [sql2\sql2].[otelo_raw].dbo.epm_act_product with(nolock) where brand_id = @brandId;

insert into [easy4int].[easy4_test].epm.hardware ([key], name, monthlyFee, activationFee, brandId, osfKey) 
select l_key, name, monthly_fee, activation_fee, @brandId, osf_id as OsfKey from [sql2\sql2].[otelo_raw].dbo.epm_Act_sub with(nolock) where brand_id = @brandId;

insert into [easy4int].[easy4_test].epm.[option] ([key], name, monthlyFee, activationFee, brandId, [type], osfKey) 
select l_key, name, monthly_fee, activation_fee, @brandId, type_id, osf_id from [sql2\sql2].[otelo_raw].dbo.epm_act_service with(nolock) where brand_id = @brandId;

insert into [easy4int].[easy4_test].epm.producthardware(productId, hardwareId, activationTypeId, businessCaseId) 
select 
	pt.id,
	st.id,
	s.activationtype_id,
	s.businesscase_id
from [sql2\sql2].[otelo_raw].dbo.epm_act_product_sub s with(nolock)
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_product ps on ps.l_id = s.product_id 
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_sub ss on ss.l_id = s.sub_id
inner join [easy4int].[easy4_test].epm.product pt on pt.[key] = ps.l_key collate database_Default
inner join [easy4int].[easy4_test].epm.Hardware st on st.[key] = ss.l_key collate database_Default
where ps.brand_id = @brandId;

insert into [easy4int].[easy4_test].epm.optionmap (productHardwareId, optionId, activationtypeId, businesscaseId, mandatory)
select h.id, ot.id, pss.activationtype_id, pss.businesscase_id, pss.mandatory_id
from [sql2\sql2].[otelo_raw].dbo.epm_act_product_sub_service as pss with(nolock)
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_product_sub x on x.l_id = pss.product_sub_id
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_product ps on ps.l_id = x.product_id 
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_sub ss on ss.l_id = x.sub_id
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_service os on os.l_id = pss.service_id
inner join [easy4int].[easy4_test].epm.product pt on pt.[key] = ps.l_key collate database_Default
inner join [easy4int].[easy4_test].epm.Hardware st on st.[key] = ss.l_key collate database_Default
inner join [easy4int].[easy4_test].epm.[option] ot on ot.[key] = os.l_key collate database_Default
inner join [easy4int].[easy4_test].epm.producthardware as h on h.productId = pt.id and h.hardwareId = st.id
where ps.brand_id = @brandId;

insert into [easy4int].[easy4_test].epm.optionexclude(optionId, excludeId)
select distinct
	os.id, oe.id
from [sql2\sql2].[otelo_raw].dbo.epm_act_service_exclude as e with(nolock)
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_service as ss on ss.l_id = e.service_id
inner join [sql2\sql2].[otelo_raw].dbo.epm_act_service as se on se.l_id = e.exclude_service_id
inner join [easy4int].[easy4_test].epm.[option] as os on os.[key] = ss.l_key
inner join [easy4int].[easy4_test].epm.[option] as oe on oe.[key] = se.l_key
where 
		1 = 1 
	and ss.brand_id = @brandId
	and se.brand_id = @brandId;