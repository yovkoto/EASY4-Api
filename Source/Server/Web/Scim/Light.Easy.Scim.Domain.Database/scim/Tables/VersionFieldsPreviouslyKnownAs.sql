CREATE TABLE [scim].[VersionFieldsPreviouslyKnownAs]
(
	[Id]					INT				IDENTITY (1, 1) NOT NULL,
	[VersionFieldId]		INT				NOT NULL,
	[PreviouslyKnownAs]		NVARCHAR(255)	NOT NULL,

	[Created]				DATETIME2 (7)	NOT NULL,
	[Changed]				DATETIME2 (7)	NULL,

	CONSTRAINT [PK_VersionFieldsPreviouslyKnownAs] PRIMARY KEY CLUSTERED ([Id] ASC),

	CONSTRAINT	[FK_VersionFieldsPreviouslyKnownAs_VersionFieldId__VersionFields_Id]
	FOREIGN KEY	([VersionFieldId])
	REFERENCES	[scim].[VersionFields] ([Id])
)
