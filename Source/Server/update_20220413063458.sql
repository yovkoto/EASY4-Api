
/****************************************************************************************** 

** Name: insert into table OptionRule,OptionAction 

** Desc: Will import data from easy3 in easy4  

** Auth: sh 

** Date: 27/05/2022

************************** 

** Change History 

************************** 

** PR   Date          Author    Description  

** --   -----------   -------   ------------------------------------ 

** 


******************************************************************************************/ 


USE [otelo_raw] --change it
GO


--change it [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test
insert into 
[EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.OptionRule(OptionId, typeid, removesoc)
select
ss.id ,
r.type_id,
r.RemoveSOC
from epm_service_rule as r
inner join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Option] as ss on ss.[key] = r.service_id

GO

--change it [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test
insert into [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.OptionAction(optionid, targetid, actionid, changed)
select
ts.id,
tt.id,
a.action_id,
a.l_changed
from epm_act_service_action as a
inner join epm_act_service as ss on ss.l_id = a.service_id
inner join epm_act_service as st on st.l_id = a.target_id
inner join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Option] as ts on ts.[key] = ss.l_key
inner join [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.[Option] as tt on tt.[key] = st.l_key
GO

