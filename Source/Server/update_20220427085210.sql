BEGIN TRANSACTION Mnp 
SELECT 
	   [Id]
      ,[OrderId]
      ,[TypeId]
      ,[Network]
      ,[Provider]
      ,[DifferentCustomer]
      ,[SalutationId]
      ,[Firstname]
      ,[Surname]
      ,[Birthday]
into [booking].[Mnp_] from [booking].[Mnp]
order by [Id] asc
GO


ALTER TABLE [booking].[Mnp] DROP CONSTRAINT [FK_Mnp_Order_OrderId]
GO

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[booking].[Mnp]') AND type in (N'U'))
DROP TABLE [booking].[Mnp]
GO

sp_rename '[booking].[Mnp_]', 'Mnp'

ALTER TABLE [booking].[Mnp]  WITH CHECK ADD  
 CONSTRAINT [PK_Mnp] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

GO

ALTER TABLE [booking].[Mnp]  WITH CHECK ADD  CONSTRAINT [FK_Mnp_Order_OrderId] FOREIGN KEY([OrderId])
REFERENCES [booking].[Order] ([Id])
ON DELETE CASCADE
GO



ALTER TABLE [booking].[Mnp] CHECK CONSTRAINT [FK_Mnp_Order_OrderId]
GO

COMMIT TRANSACTION Mnp;  
GO



