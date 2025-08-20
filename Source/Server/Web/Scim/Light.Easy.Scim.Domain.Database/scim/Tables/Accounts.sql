CREATE TABLE [scim].[Accounts] (
    [Id]            INT             IDENTITY (1, 1) NOT NULL,
    [UniqueId]      NVARCHAR (255) NOT NULL,
    [ExternalId]    NVARCHAR (255) NOT NULL,
    [Created]       DATETIME2 (7)  NOT NULL,
    [Changed]       DATETIME2 (7)  NULL,

    CONSTRAINT [PK_Accounts]             PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [AK_Accounts_ExternalId]  UNIQUE NONCLUSTERED ([ExternalId] ASC),
    CONSTRAINT [AK_Accounts_UniqueId]    UNIQUE NONCLUSTERED ([UniqueId] ASC)
);

