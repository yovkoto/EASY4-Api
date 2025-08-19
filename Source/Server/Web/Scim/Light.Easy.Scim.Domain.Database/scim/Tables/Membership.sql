CREATE TABLE [scim].[Membership] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [M_U_ID]        NVARCHAR (255) NOT NULL,
    [M_AR_ID]       NVARCHAR (255) NOT NULL,
    [AccountId]     INT            NOT NULL,
    [AccessRightId] INT            NOT NULL,
    [Created]       DATETIME2 (7)  NOT NULL,
    [Changed]       DATETIME2 (7)  NULL,
    CONSTRAINT [PK_Membership] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Membership_AccessRight_AR_ID] FOREIGN KEY ([M_AR_ID]) REFERENCES [scim].[AccessRight] ([AR_ID]),
    CONSTRAINT [FK_Membership_AccessRight_Id_Int] FOREIGN KEY ([AccessRightId]) REFERENCES [scim].[AccessRight] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Membership_Account_Id_Int] FOREIGN KEY ([AccountId]) REFERENCES [scim].[Account] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Membership_Account_U_ID] FOREIGN KEY ([M_U_ID]) REFERENCES [scim].[Account] ([UniqueId])
);

