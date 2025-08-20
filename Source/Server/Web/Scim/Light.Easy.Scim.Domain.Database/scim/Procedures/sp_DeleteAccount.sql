CREATE PROCEDURE [scim].[sp_DeleteAccount]
	@Id INT
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION TrnDeleteAccount
		
		-- Delete the account properties
		DELETE FROM [scim].[AccountFields]
		WHERE AccountId = @Id;

		-- Delete the account
		DELETE FROM [scim].Accounts
		WHERE Id = @Id;

		COMMIT TRANSACTION TrnDeleteAccount
	END TRY
	BEGIN CATCH
		IF(@@TRANCOUNT > 0)
			ROLLBACK TRANSACTION TrnDeleteAccount;
		THROW;
	END CATCH
END
