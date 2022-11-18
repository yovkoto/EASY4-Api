/*	
	[easy4int].[easy4_test]

select * from otelo_Raw..structure_types order by l_id asc

select * from otelo_raw..all_structures where sttype_id = 16 
select * from otelo_raw..all_structures where sttype_id = 64
*/

--kam
insert into [easy4int].[easy4_test].am.vodafonecontroller(Name, uniqueid, positionid, controllerid, created, parentid)
select txt, s_value, 3, s_value2, getdate(), 0 from otelo_raw..all_structures where sttype_id = 64

--vl
insert into [easy4int].[easy4_test].am.vodafonecontroller(Name, uniqueid, positionid, controllerid, created, parentid)
select txt, s_value, 5, s_value2, getdate(), 0 from otelo_raw..all_structures where sttype_id = 16 and parent_id = 0 and parent_id <> st_id;

--vb
insert into [easy4int].[easy4_test].am.vodafonecontroller(Name, uniqueid, positionid, controllerid, created, parentid)
select txt, s_value, 6, s_value2, getdate(), 0 from otelo_raw..all_structures where sttype_id = 16 and parent_id  > 0;
