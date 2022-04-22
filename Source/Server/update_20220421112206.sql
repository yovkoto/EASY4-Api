USE [otelo_raw] --change it
GO

UPDATE
ps
SET ps.AgeValidation = p.age_validation
FROM [EASY4-SRV.DATABASE.WINDOWS.NET].easy4_test.epm.Product ps
JOIN [dbo].[epm_act_product] p
ON p.l_key =ps.[Key] 

GO


USE [easy4_test] -- change it
GO

UPDATE [epm].[ProductCategory]
SET [Key] = 'vf'
WHERE [Name] = 'Vodafone'

UPDATE [epm].[ProductCategory]
SET [Key] = 'vf'
WHERE [Name] = 'Vodafone'

UPDATE [epm].[ProductCategory]
SET [Key] = 'otelo'
WHERE [Name] ='Oteo' 

GO


USE [easy4_test] -- change it-- this is for prod
GO

EXEC sp_rename '[epm].Product.activationType_id', 'activationTypeId', 'COLUMN'; 

EXEC sp_rename '[epm].Product.customerType_id', 'customerTypeId', 'COLUMN'; 


GO