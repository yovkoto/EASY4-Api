CREATE TABLE [scim].[AccountProperty]
(
	[Id]					INT					IDENTITY (1, 1) NOT NULL,
	[AccountId]				INT					NOT NULL,
	[PropertyId]			INT					NOT NULL,
	[VersionId]				INT					NOT NULL,
	[Value]					NVARCHAR(MAX)		NOT NULL,
	[Created]				DATETIME2 (7)		NOT NULL,
	[Changed]				DATETIME2 (7)		NULL,

	CONSTRAINT	[PK_AccountProperty]	PRIMARY KEY CLUSTERED ([Id] ASC),

	CONSTRAINT	[FK_AccountProperty_AccountId_Account_Id]
	FOREIGN KEY	([AccountId])
	REFERENCES	[scim].[Account] ([Id]),

	CONSTRAINT	[FK_AccountProperty_PropertyId_Property_Id]
	FOREIGN KEY	([PropertyId])
	REFERENCES	[scim].[Property] ([Id]),

	CONSTRAINT	[FK_AccountProperty_VersionId_Version_Id]
	FOREIGN KEY	([VersionId])
	REFERENCES	[scim].[Version] ([Id])
)
