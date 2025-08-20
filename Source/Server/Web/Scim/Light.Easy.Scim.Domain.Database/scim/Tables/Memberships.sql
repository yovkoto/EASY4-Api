CREATE TABLE [scim].[Memberships] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [M_U_ID]        NVARCHAR (255) NOT NULL,
    [M_AR_ID]       NVARCHAR (255) NOT NULL,
    [AccountId]     INT            NOT NULL,
    [AccessRightId] INT            NOT NULL,
    [Created]       DATETIME2 (7)  NOT NULL,
    [Changed]       DATETIME2 (7)  NULL,
    CONSTRAINT [PK_Memberships] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Memberships_AccessRight_AR_ID] FOREIGN KEY ([M_AR_ID]) REFERENCES [scim].[AccessRights] ([AR_ID]),
    CONSTRAINT [FK_Memberships_AccessRight_Id_Int] FOREIGN KEY ([AccessRightId]) REFERENCES [scim].[AccessRights] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Memberships_Account_Id_Int] FOREIGN KEY ([AccountId]) REFERENCES [scim].[Accounts] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Memberships_Account_U_ID] FOREIGN KEY ([M_U_ID]) REFERENCES [scim].[Accounts] ([UniqueId])
);

