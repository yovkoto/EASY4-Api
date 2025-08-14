CREATE TABLE [scim].[AccountToAccountProperties]
(
	[Id]					INT					IDENTITY (1, 1) NOT NULL,
	[AccountId]				INT					NOT NULL,
	[AccountPropertiesId]	INT					NOT NULL,

	CONSTRAINT	[PK_AccountToAccountProperties]		PRIMARY KEY CLUSTERED ([Id] ASC),

	CONSTRAINT	[FK_AccountId_Account_Id]
	FOREIGN KEY	([AccountId])
	REFERENCES	[scim].[Account] ([Id]),

	CONSTRAINT	[FK_AccountPropertiesId_AccountProperties_Id]
	FOREIGN KEY	([AccountPropertiesId])
	REFERENCES	[scim].[AccountProperties] ([Id])
)
