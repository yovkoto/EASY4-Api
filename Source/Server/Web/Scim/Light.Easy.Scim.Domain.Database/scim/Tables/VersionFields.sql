CREATE TABLE [scim].[VersionFields]
(
	[Id]					INT				IDENTITY (1, 1) NOT NULL,
	[VersionId]				INT				NOT NULL,
	[Name]					NVARCHAR(255)	NOT NULL,
	[IsRequired]			BIT				NOT NULL,
	[IsDisabledForCreate]	BIT				NOT NULL,
	[IsDisabledForUpdate]	BIT				NOT NULL,

	[Created]				DATETIME2 (7)	NOT NULL,
	[Changed]				DATETIME2 (7)	NULL,

	CONSTRAINT [PK_VersionFields] PRIMARY KEY CLUSTERED ([Id] ASC),

	CONSTRAINT	[FK_VersionFields_VersionId__Versions_Id]
	FOREIGN KEY	([VersionId])
	REFERENCES	[scim].[Versions] ([Id]),
)

