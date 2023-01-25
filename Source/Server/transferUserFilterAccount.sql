

insert into [easy4int].[easy4_test].[am].[UserAccountFilter](UserId,AccountFilterTypeId,FilterValue)
select UserId,AccountFilterTypeId,FilterValue from [sql1\sql1].[otelo_sso].[dbo].[User_AccountFilter] with(nolock)