CREATE PROCEDURE [scim].sp_CreateAccount
@UniqueId NVARCHAR(255),
@ExternalId NVARCHAR(255),
@Properties [scim].UDTTPropertyValues READONLY
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION CreateAccount
		
			DECLARE @AccountIdT TABLE (Id INT NOT NULL);
			DECLARE @Created DATETIME2(7) = CURRENT_TIMESTAMP;

			INSERT INTO [scim].[Account]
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

			DECLARE @NewProperties TABLE ([Name] NVARCHAR(MAX));
			
			INSERT @NewProperties
			SELECT AccountProperties.[Name] FROM @Properties AccountProperties
			LEFT JOIN [scim].[Property] P ON P.[Name] = AccountProperties.[Name]
			WHERE P.[Id] IS NULL;

			INSERT INTO [scim].[Property]
			(
				[Name],
				[Created]
			)
			SELECT
				[Name],
				@Created
			FROM
				@NewProperties;

			SELECT * FROM @NewProperties;

			SELECT * FROM [scim].Account;

			SELECT * FROM [scim].vw_AccountProperties;

		COMMIT TRANSACTION
	END TRY
	BEGIN CATCH
		IF(@@TRANCOUNT > 0)
			ROLLBACK TRANSACTION CreateAccount;
		THROW;
	END CATCH
END

