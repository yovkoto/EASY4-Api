CREATE TABLE [scim].[AccountProperty]
(
	[Id]					INT					IDENTITY (1, 1) NOT NULL,
	[AccountId]				INT					NOT NULL,
	[PropertyId]			INT					NOT NULL,
	[VersionId]				INT					NOT NULL,
	[Created]				DATETIME2 (7)		NOT NULL,
	[Changed]				DATETIME2 (7)		NULL,

	CONSTRAINT	[PK_AccountToAccountProperty]		PRIMARY KEY CLUSTERED ([Id] ASC),

	CONSTRAINT	[FK_AccountId_Account_Id]
	FOREIGN KEY	([AccountId])
	REFERENCES	[scim].[Account] ([Id]),

	CONSTRAINT	[FK_AccountToAccountProperty_PropertyId_Property_Id]
	FOREIGN KEY	([PropertyId])
	REFERENCES	[scim].[AccountProperty] ([Id]),

	CONSTRAINT	[FK_AccountToAccountProperty_VersionId_Version_Id]
	FOREIGN KEY	([VersionId])
	REFERENCES	[scim].[Version] ([Id])
)
