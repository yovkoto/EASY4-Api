CREATE PROCEDURE [scim].sp_UpdateAccount
@ExternalId NVARCHAR(255),
@Properties [scim].UDTTPropertyValues READONLY,
@VersionId INT
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION TrnUpdateAccount
			DECLARE @AccountId INT = (SELECT TOP 1 Id FROM [scim].Accounts WHERE ExternalId = @ExternalId);
			
			IF @AccountId IS NULL
			BEGIN
				RAISERROR('External account Id doesn''t exist.', 16, 1);
			END

			DECLARE @TimeStamp DATETIME2(7) = CURRENT_TIMESTAMP;
						
			-- Delete properties that are not supplied / NULL
			DELETE AP
			FROM
				[scim].[AccountFields] AP
			INNER JOIN [scim].[Fields] P ON AP.PropertyId = P.Id
			LEFT JOIN @Properties PARAMProperties ON P.[Name] = PARAMProperties.[Name]
			WHERE
				AP.AccountId = @AccountId
			AND PARAMProperties.[Value] IS NULL;

			-- Update existing properties
			UPDATE AP
			SET
				AP.[Value] = PARAMProperties.[Value],
				AP.[Changed] = @TimeStamp
			FROM
				[scim].[AccountFields] AP
			INNER JOIN [scim].[Fields] P ON AP.PropertyId = P.Id
			INNER JOIN @Properties PARAMProperties ON P.[Name] = PARAMProperties.[Name]
			WHERE
				AP.AccountId = @AccountId

			-- Create missing (new) properties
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
			LEFT JOIN [scim].[AccountFields] AP 
				ON AP.AccountId = @AccountId AND AP.PropertyId = P.[Id]
			WHERE
				AP.[Id] IS NULL

			SELECT * FROM [scim].Accounts;

			SELECT * FROM [scim].vw_AccountProperties;

		COMMIT TRANSACTION TrnUpdateAccount
	END TRY
	BEGIN CATCH
		IF(@@TRANCOUNT > 0)
			ROLLBACK TRANSACTION TrnUpdateAccount;
		THROW;
	END CATCH
END
