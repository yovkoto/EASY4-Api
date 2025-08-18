CREATE TABLE [scim].[Version]
(
	[Id]				INT				IDENTITY (1, 1) NOT NULL,
	[Name]				VARCHAR(255)	NOT NULL,
	[Description]		VARCHAR(MAX)	NOT NULL,
	[Created]			DATETIME2 (7)	NOT NULL,
	[Changed]			DATETIME2 (7)	NULL,

	CONSTRAINT [PK_Version] PRIMARY KEY CLUSTERED ([Id] ASC)
)
