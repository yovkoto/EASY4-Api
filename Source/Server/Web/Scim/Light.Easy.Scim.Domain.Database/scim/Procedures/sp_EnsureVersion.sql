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

		SELECT 
			[Name],
			1									AS [IsRequired],
			COALESCE([IsDisabledForCreate], 0)	AS [IsDisabledForCreate],
			COALESCE([IsDisabledForUpdate], 0)	AS [IsDisabledForUpdate],
			[IsRestrictedToValues],
			[AlsoKnownAs],
			[PreviouslyKnownAs]
		FROM OPENJSON(@Required)
		WITH (
				[Name] NVARCHAR(MAX),	
				[IsDisabledForCreate]	 BIT,
				[IsDisabledForUpdate]	 BIT,
				[IsRestrictedToValues]	NVARCHAR(MAX) AS JSON,
				[AlsoKnownAs]			NVARCHAR(MAX) AS JSON,
				[PreviouslyKnownAs]		NVARCHAR(MAX)  AS JSON
			 )
		UNION ALL
		SELECT 
			[Name],
			0									AS [IsRequired],
			COALESCE([IsDisabledForCreate], 0)	AS [IsDisabledForCreate],
			COALESCE([IsDisabledForUpdate], 0)	AS [IsDisabledForUpdate],
			[IsRestrictedToValues],
			[AlsoKnownAs],
			[PreviouslyKnownAs]
		FROM OPENJSON(@Optional)
		WITH (
				[Name] NVARCHAR(MAX),	
				[IsDisabledForCreate]	 BIT,
				[IsDisabledForUpdate]	 BIT,
				[IsRestrictedToValues]	NVARCHAR(MAX) AS JSON,
				[AlsoKnownAs]			NVARCHAR(MAX) AS JSON,
				[PreviouslyKnownAs]		NVARCHAR(MAX)  AS JSON
				)
		
		SELECT * FROM OPENJSON(@Optional);



		COMMIT TRANSACTION TrnEnsureVersion
	END TRY
	BEGIN CATCH
		IF(@@TRANCOUNT > 0)
			ROLLBACK TRANSACTION TrnEnsureVersion;
		THROW;
	END CATCH
END
