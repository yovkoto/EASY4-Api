CREATE TABLE [scim].[VersionFieldsAlsoKnownAs]
(
	[Id]					INT				IDENTITY (1, 1) NOT NULL,
	[VersionFieldId]		INT				NOT NULL,
	[AlsoKnownAs]			NVARCHAR(255)	NOT NULL,

	[Created]				DATETIME2 (7)	NOT NULL,
	[Changed]				DATETIME2 (7)	NULL,

	CONSTRAINT [PK_VersionFieldsAlsoKnownAs] PRIMARY KEY CLUSTERED ([Id] ASC),

	CONSTRAINT	[FK_VersionFieldsAlsoKnownAs_VersionFieldId__VersionFields_Id]
	FOREIGN KEY	([VersionFieldId])
	REFERENCES	[scim].[VersionFields] ([Id])
)
