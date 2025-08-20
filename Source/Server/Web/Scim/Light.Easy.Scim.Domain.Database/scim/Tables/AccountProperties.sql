CREATE TABLE [scim].[AccountProperties]
(
	[Id]					INT					IDENTITY (1, 1) NOT NULL,
	[AccountId]				INT					NOT NULL,
	[PropertyId]			INT					NOT NULL,
	[VersionId]				INT					NOT NULL,
	[Value]					NVARCHAR(MAX)		NOT NULL,
	[Created]				DATETIME2 (7)		NOT NULL,
	[Changed]				DATETIME2 (7)		NULL,

	CONSTRAINT	[PK_AccountProperties]	PRIMARY KEY CLUSTERED ([Id] ASC),

	CONSTRAINT	[FK_AccountProperties_AccountId___Accounts_Id]
	FOREIGN KEY	([AccountId])
	REFERENCES	[scim].[Accounts] ([Id]),

	CONSTRAINT	[FK_AccountProperties_PropertyId___Properties_Id]
	FOREIGN KEY	([PropertyId])
	REFERENCES	[scim].[Properties] ([Id]),

	CONSTRAINT	[FK_AccountProperty_VersionId_Version_Id]
	FOREIGN KEY	([VersionId])
	REFERENCES	[scim].[Versions] ([Id])
)
