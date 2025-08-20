CREATE PROCEDURE [scim].[sp_EnsureVersion]
	@VersionDefinition NVARCHAR(MAX)
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION TrnEnsureVersion

		DECLARE @Version INT;
		DECLARE @Required NVARCHAR(MAX);
		DECLARE @Optional NVARCHAR(MAX);

		-- Get the outermost structures
		SELECT
				@Version = [Version],
				@Required = [Required], 
				@Optional = [Optional]
		FROM OPENJSON(@VersionDefinition)
		WITH (
				[Version] INT,
				[Required] NVARCHAR(MAX) AS JSON,
				[Optional] NVARCHAR(MAX) AS JSON
			 )

		IF @Version IS NULL
		BEGIN
			RAISERROR('Version not found.', 16, 1);
		END

		IF @Required IS NULL AND @Optional IS NULL
		BEGIN
			RAISERROR('Required or optional fields not found.', 16, 1);
		END

		SELECT @Version;
		SELECT @Required;
		SELECT @Optional;



		COMMIT TRANSACTION TrnEnsureVersion
	END TRY
	BEGIN CATCH
		IF(@@TRANCOUNT > 0)
			ROLLBACK TRANSACTION TrnEnsureVersion;
		THROW;
	END CATCH
END
