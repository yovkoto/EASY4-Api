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
			DECLARE @Created DATETIME2(7) = CURRENT_TIMESTAMP;

			-- Create the account

			INSERT INTO [scim].Account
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
				@Created
			);

			DECLARE @AccountId INT = (SELECT TOP 1 Id FROM @AccountIdT);

			-- Create properties, that are not yet present in DB

			DECLARE @NewProperties TABLE ([Name] NVARCHAR(MAX));
			
			INSERT INTO @NewProperties
			SELECT 
				AccountProperties.[Name] 
			FROM @Properties AccountProperties
			LEFT JOIN [scim].[Property] P ON P.[Name] = AccountProperties.[Name]
			WHERE 
				P.[Id] IS NULL;

			INSERT INTO [scim].Property
			(
				[Name],
				[Created]
			)
			SELECT
				[Name],
				@Created
			FROM
				@NewProperties;

			-- Create the account properties
			INSERT INTO [scim].AccountProperty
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
				AccountProperties.[Value],
				@Created
			FROM 
				@Properties AccountProperties
			INNER JOIN [scim].Property P ON AccountProperties.[Name] = P.[Name]			

			SELECT * FROM @NewProperties;

			SELECT * FROM [scim].Account;

			SELECT * FROM [scim].vw_AccountProperties;

		COMMIT TRANSACTION TrnCreateAccount
	END TRY
	BEGIN CATCH
		IF(@@TRANCOUNT > 0)
			ROLLBACK TRANSACTION TrnCreateAccount;
		THROW;
	END CATCH
END

