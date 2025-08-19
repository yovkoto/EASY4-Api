CREATE PROCEDURE [scim].sp_CreateAccount
@UniqueId NVARCHAR(255),
@ExternalId NVARCHAR(255),
@Properties [scim].UDTTPropertyValues READONLY
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION CreateAccount
		
			DECLARE @AccountIdT TABLE (Id INT NOT NULL);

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
				CURRENT_TIMESTAMP
			);

			DECLARE @AccountId INT = (SELECT TOP 1 Id FROM @AccountIdT);

			SELECT @AccountId;

		ROLLBACK
		--COMMIT TRANSACTION
	END TRY
	BEGIN CATCH
		IF(@@TRANCOUNT > 0)
			ROLLBACK TRANSACTION CreateAccount;
		THROW;
	END CATCH
END

