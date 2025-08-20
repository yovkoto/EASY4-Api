CREATE TABLE [scim].[VersionFieldsValueRestrictions]
(
	[Id]					INT				IDENTITY (1, 1) NOT NULL,
	[VersionFieldId]		INT				NOT NULL,
	[AllowedValue]			NVARCHAR(MAX)	NOT NULL,

	[Created]				DATETIME2 (7)	NOT NULL,
	[Changed]				DATETIME2 (7)	NULL,

	CONSTRAINT [PK_VersionFieldsValueRestrictions] PRIMARY KEY CLUSTERED ([Id] ASC),

	CONSTRAINT	[FK_VersionFieldsValueRestrictions_VersionFieldId__VersionFields_Id]
	FOREIGN KEY	([VersionFieldId])
	REFERENCES	[scim].[VersionFields] ([Id])
)
