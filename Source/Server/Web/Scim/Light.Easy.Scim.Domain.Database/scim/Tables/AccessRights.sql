CREATE TABLE [scim].[AccessRights] (
    [Id]              INT            IDENTITY (1, 1) NOT NULL,
    [AR_ID]           NVARCHAR (255) NOT NULL,
    [AccessRightName] NVARCHAR (255) NOT NULL,
    [Created]         DATETIME2 (7)  NOT NULL,
    [Changed]         DATETIME2 (7)  NULL,
    CONSTRAINT [PK_AccessRights] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [AK_AccessRights_AR_ID] UNIQUE NONCLUSTERED ([AR_ID] ASC),
    CONSTRAINT [AK_AccessRights_Name] UNIQUE NONCLUSTERED ([AccessRightName] ASC)
);

