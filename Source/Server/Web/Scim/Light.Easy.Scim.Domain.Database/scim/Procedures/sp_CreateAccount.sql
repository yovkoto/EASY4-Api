CREATE PROCEDURE [scim].sp_CreateAccount
@UniqueId NVARCHAR(255),
@ExternalId NVARCHAR(255),
@Properties [scim].UDTTPropertyValues READONLY,
@VersionId INT
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION TrnCreateAccount
		
			DECLARE @AccountIdT TABLE (Id INT NOT NULL);
			DECLARE @TimeStamp DATETIME2(7) = CURRENT_TIMESTAMP;

			-- Create the account

			INSERT INTO [scim].Accounts
			(
				UniqueId, 
				ExternalId, 
				Created
			)
			OUTPUT inserted.Id INTO @AccountIdT
			VALUES
			(
				@UniqueId, 
				@ExternalId,
				@TimeStamp
			);

			DECLARE @AccountId INT = (SELECT TOP 1 Id FROM @AccountIdT);

			-- Create properties, that are not yet present in DB
			INSERT INTO [scim].[Fields]
			(
				[Name],
				[Created]
			)
			SELECT
				PARAMProperties.[Name],
				@TimeStamp
			FROM
				@Properties PARAMProperties
			LEFT JOIN [scim].[Fields] P ON P.[Name] = PARAMProperties.[Name]
			WHERE 
				P.[Id] IS NULL;

			-- Create the account properties
			INSERT INTO [scim].[AccountFields]
			(
				[AccountId],
				[PropertyId],
				[VersionId],
				[Value],
				[Created]
			)
			SELECT
				@AccountId,
				P.[Id],
				@VersionId,
				PARAMProperties.[Value],
				@TimeStamp
			FROM 
				@Properties PARAMProperties
			INNER JOIN [scim].[Fields] P ON PARAMProperties.[Name] = P.[Name]

			SELECT * FROM [scim].Accounts;

			SELECT * FROM [scim].vw_AccountProperties;

		COMMIT TRANSACTION TrnCreateAccount
	END TRY
	BEGIN CATCH
		IF(@@TRANCOUNT > 0)
			ROLLBACK TRANSACTION TrnCreateAccount;
		THROW;
	END CATCH
END

