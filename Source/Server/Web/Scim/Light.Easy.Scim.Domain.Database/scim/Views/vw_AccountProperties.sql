CREATE VIEW [scim].[vw_AccountProperties]
WITH SCHEMABINDING
AS
SELECT
	AP.[Id]			AS [Id],
	A.[Id]			AS [AccountId],
	A.[UniqueId]	AS [UniqueId],
	A.[ExternalId]	AS [ExternalId],
	P.[Id]			AS [PropertyId],
	P.[Name]		AS [PropertyName],
	AP.[Value]		AS [Value],
	V.[Id]			AS [VersionId],
	V.[Number]		AS [VersionNumber]
FROM [scim].[Properties] P
INNER JOIN [scim].[AccountProperties] AP ON AP.PropertyId = P.Id
INNER JOIN [scim].[Versions] V ON AP.VersionId = V.Id
INNER JOIN [scim].[Accounts] A ON AP.AccountId = A.Id

GO;

CREATE UNIQUE CLUSTERED INDEX IDX_vw_AccountProperties_Id ON [scim].[vw_AccountProperties] (
    [Id]
);
