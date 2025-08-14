CREATE TABLE [scim].[AccountProperties]
(
	[Id]		INT						IDENTITY (1, 1) NOT NULL,
	[Name]		VARCHAR(MAX)
	CONSTRAINT	[PK_AccountProperties]	PRIMARY KEY CLUSTERED ([Id] ASC)
)
