CREATE TABLE [scim].[Versions]
(
	[Id]				INT				IDENTITY (1, 1) NOT NULL,
	[Number]			INT				UNIQUE NOT NULL,
	[Name]				NVARCHAR(255)	NOT NULL,
	[Description]		NVARCHAR(MAX)	NOT NULL,
	[Created]			DATETIME2 (7)	NOT NULL,
	[Changed]			DATETIME2 (7)	NULL,

	CONSTRAINT [PK_Versions] PRIMARY KEY CLUSTERED ([Id] ASC)
)
