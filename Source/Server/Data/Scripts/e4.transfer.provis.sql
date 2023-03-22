use otelo_arvato;

declare @mt table (void varchar(8), src varchar(1));
declare @st table (void varchar(8));

--declare @w table (void varchar(8));

/*
create table _w(void varchar(8) primary key);
delete from _w;

insert into _w
select distinct sales_force_id 
from otelo_raw..fn_get_ssis_accounts();
*/

--select top 1000 * from otelo_arvato..ssis_accounts_additional_structure where sales_force_id = '90721217' order by file_year desc, file_month desc, file_day desc;


declare @li		int		,	--last import
		@lid	datetime,	--last import date
		@pi		int		,	--prev import
		@sli	int		,	--last structurte import
		@spi	int		,	--last structurte import
		@sex	bit;

select @li	= max(import_id) from otelo_arvato..ssis_accounts;
select @li	= max(import_id) from otelo_arvato..ssis_accounts;
select @sli = max(import_id) from otelo_arvato..ssis_accounts_additional_structure;
select @spi = max(import_id) from otelo_arvato..ssis_accounts_additional_structure where import_id <> @sli;
select @pi	= max(import_id) from otelo_arvato..ssis_accounts where import_id <> @li;

select @lid = l_changed from otelo_arvato..ftp_import_history where l_id = @li;

print @li
print @pi
print @lid

print @sli
print @spi


select top 100 
	sl.SALES_FORCE_ID							, 
	sl.import_id, sp.import_id					,
	sl.ADDRESS_NAME_1	, sp.ADDRESS_NAME_1		,
	sl.KA_CONTROLLER_ID , sp.KA_CONTROLLER_ID	,
	s_sl.RMS_ID			, s_sp.RMS_ID			,
	sl.STREET			, sp.STREET				,
	sl.CITY				, sp.CITY				,
	sl.POSTAL_CODE		, sp.POSTAL_CODE		,
	1
from otelo_arvato..ssis_accounts as sl
inner join		_w w on w.void = sl.SALES_FORCE_ID
inner join		otelo_arvato..ssis_accounts							as sp	on sp.import_id		= @pi				and sp.SALES_FORCE_ID = sl.SALES_FORCE_ID
left outer join	otelo_arvato..ssis_accounts_additional_structure	as s_sl	on s_sl.import_id	= @sli				and s_sl.SALES_FORCE_ID = sl.SALES_FORCE_ID
left outer join	otelo_arvato..ssis_accounts_additional_structure	as s_sp	on s_sp.import_id	= @spi				and s_sp.SALES_FORCE_ID = sl.SALES_FORCE_ID
where 
		1 = 1 
	and sl.import_id = @li
	and 
	(
			trim(sl.ADDRESS_NAME_1)		<> trim(sp.ADDRESS_NAME_1)
		or	trim(sl.KA_CONTROLLER_ID)	<> trim(sp.KA_CONTROLLER_ID)
		or	trim(sl.STREET)				<> trim(sp.STREET)
		or	trim(sl.CITY)				<> trim(sp.CITY)
		or	trim(sl.POSTAL_CODE)		<> trim(sp.POSTAL_CODE)

		or	trim(s_sl.RMS_ID)			<> trim(s_sp.RMS_ID)
	)
;

select * 
from [easy4prod].[easy4_prod].am.account;

/*

SELECT *
FROM otelo_arvato..ssis_accounts AS ssis WITH (NOLOCK)
LEFT JOIN [easy4prod].[easy4_prod].[am].[Account] AS azure ON azure.Void = ssis.SALES_FORCE_ID
LEFT JOIN otelo_arvato..ssis_accounts_additional_structure AS struct WITH (NOLOCK) ON struct.SALES_FORCE_ID = ssis.SALES_FORCE_ID
LEFT JOIN [easy4prod].[easy4_prod].[am].[AccountEposConfig] AS epos WITH (NOLOCK) ON azure.Id = epos.Id
LEFT JOIN otelo_raw..v_account_booking AS acb WITH (NOLOCK) ON acb.internal_id = ssis.SALES_FORCE_ID
LEFT JOIN [easy4prod].[easy4_prod].[am].[AccountProperties] AS acprop ON acprop.Id = azure.Id
WHERE (
        LTRIM(RTRIM(ssis.[ADDRESS_NAME_1])) <> azure.[Name]
        OR LTRIM(RTRIM(ssis.[SALES_FORCE_LEVEL])) <> azure.[Level]
        OR LTRIM(RTRIM(ssis.[EMAIL])) <> azure.[Email]
        OR LTRIM(RTRIM(ssis.[STATUS_CODE])) <> azure.[StatusCode]
        OR (
            CASE LTRIM(RTRIM(ssis.[NL_KURZ_DESC]))
                WHEN 'k.A.'
                    THEN 'k.A.'
                WHEN 'N'
                    THEN 'Nord'
                WHEN 'NO'
                    THEN 'Nord-Ost'
                WHEN 'NW'
                    THEN 'Nord-West'
                WHEN 'O'
                    THEN 'Ost'
                WHEN 'RM'
                    THEN 'Rhein-Main'
                WHEN 'S'
                    THEN 'Süd'
                WHEN 'SW'
                    THEN 'Süd-West'
                WHEN 'W'
                    THEN 'West'
                WHEN 'ZV'
                    THEN 'Zentrale'
                ELSE 'k.A.'
                END
            ) <> azure.[RegionId]
        OR LTRIM(RTRIM(ssis.[KA_CONTROLLER_ID])) <> azure.[KamControllerId]
        OR LTRIM(RTRIM(ssis.[CONTROLLER_ID])) <> azure.[ControllerId]
        OR LTRIM(RTRIM(struct.[RMS_ID])) <> azure.RmsId
        OR LTRIM(RTRIM(struct.[SALES_ID])) <> azure.UnitySalesId
        OR LTRIM(RTRIM(struct.[arcor_void])) <> azure.Fnvoid
        OR LTRIM(RTRIM(struct.VPKN)) <> azure.Vpkn
        OR epos.Street <> LTRIM(RTRIM(ssis.STREET))
        OR epos.City <> LTRIM(RTRIM(ssis.CITY))
        OR epos.Nr <> LTRIM(RTRIM(struct.[Nr]))
        OR epos.Zip <> LTRIM(RTRIM(ssis.POSTAL_CODE))
        OR azure.SfType <> acb.SF_TYPE_ID
        OR azure.SfForm <> acb.SF_FORM_ID
        OR acprop.BookCable <> acb.book_kabel
        OR acprop.BookCallya <> acb.book_callya
        OR acprop.BookDsl <> acb.book_dsl
        OR acprop.BookOtelo <> acb.book_otelo
        OR acprop.BookVodafone <> acb.book_vodafone
        OR acprop.NbaAllowed <> acb.nba_allowed
        OR acprop.VfVvlHardware <> acb.book_vvlwithhardware
        --tell check is not needed because epos can take xmls with hardcoded 00 000 0000000 values
        )
    AND ssis.import_id = (
        SELECT MAX(provisone.import_id)
        FROM otelo_arvato..ssis_accounts AS provisone WITH (NOLOCK)
        )
    --AND struct.import_id = (
    --    SELECT MAX(provistwo.import_id)
    --    FROM otelo_arvato..ssis_accounts_additional_structure AS provistwo WITH (NOLOCK)
    --    )
    AND ssis.SALES_FORCE_ID = '20002915' 

*/