CREATE TABLE [scim].[Fields]
(
	[Id]					INT				IDENTITY (1, 1) NOT NULL,
	[Name]					NVARCHAR(255)	UNIQUE NOT NULL,
	[CreatedByVersionId]	INT				NOT NULL,
	[Created]				DATETIME2 (7)	NOT NULL,
	[Changed]				DATETIME2 (7)	NULL,

	CONSTRAINT	[PK_Fields]	PRIMARY KEY CLUSTERED ([Id] ASC),

	CONSTRAINT	[FK_Fields_CreatedByVersionId__Versions_Id]
	FOREIGN KEY	([CreatedByVersionId])
	REFERENCES	[scim].[Versions] ([Id]),
)
