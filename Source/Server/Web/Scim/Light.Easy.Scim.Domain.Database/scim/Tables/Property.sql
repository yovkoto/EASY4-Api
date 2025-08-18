CREATE TABLE [scim].[Property]
(
	[Id]		INT						IDENTITY (1, 1) NOT NULL,
	[Name]		VARCHAR(MAX)


	CONSTRAINT	[PK_Property]	PRIMARY KEY CLUSTERED ([Id] ASC)
)
