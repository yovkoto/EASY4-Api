CREATE PROCEDURE [scim].[sp_EnsureVersion]
	@VersionDefinition NVARCHAR(MAX)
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

		-- Drill down to the indifidual fields & unify the required/optional structures
		DECLARE @SemiParsed TABLE
		(
			[RowNr]					INT IDENTITY  NOT NULL,
			[Name]					NVARCHAR(MAX),	
			[IsRequired]			BIT,
			[IsDisabledForCreate]	BIT,
			[IsDisabledForUpdate]	BIT,
			[IsRestrictedToValues]	NVARCHAR(MAX),
			[AlsoKnownAs]			NVARCHAR(MAX),
			[PreviouslyKnownAs]		NVARCHAR(MAX)
		);

		INSERT INTO @SemiParsed
		(
			[Name],
			[IsRequired],
			[IsDisabledForCreate],
			[IsDisabledForUpdate],	
			[IsRestrictedToValues],	
			[AlsoKnownAs],
			[PreviouslyKnownAs]
		)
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
				[Name]					NVARCHAR(MAX),	
				[IsDisabledForCreate]	BIT,
				[IsDisabledForUpdate]	BIT,
				[IsRestrictedToValues]	NVARCHAR(MAX) AS JSON,
				[AlsoKnownAs]			NVARCHAR(MAX) AS JSON,
				[PreviouslyKnownAs]		NVARCHAR(MAX) AS JSON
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
				[Name]					NVARCHAR(MAX),	
				[IsDisabledForCreate]	BIT,
				[IsDisabledForUpdate]	BIT,
				[IsRestrictedToValues]	NVARCHAR(MAX) AS JSON,
				[AlsoKnownAs]			NVARCHAR(MAX) AS JSON,
				[PreviouslyKnownAs]		NVARCHAR(MAX) AS JSON
			 );
		
		SELECT
			[RowNr],
			[Name],				
			[IsDisabledForCreate],
			[IsDisabledForUpdate],
			irtv.[IsRestrictedToValues],
			aka.[AlsoKnownAs]
			--pka.[PreviouslyKnownAs]
		FROM @SemiParsed sp
		OUTER APPLY
			OPENJSON(COALESCE(sp.[IsRestrictedToValues], '[]'))
			WITH ([IsRestrictedToValues] NVARCHAR(MAX) '$') 
		AS irtv
		OUTER APPLY
			OPENJSON(COALESCE(sp.[AlsoKnownAs], '[]'))
			WITH ([AlsoKnownAs] NVARCHAR(MAX) '$') 
		AS aka
		OUTER APPLY
			OPENJSON(COALESCE(sp.[PreviouslyKnownAs], '[]'))
			WITH ([PreviouslyKnownAs] NVARCHAR(MAX) '$') 
		AS pka;


		COMMIT TRANSACTION TrnEnsureVersion
	END TRY
	BEGIN CATCH
		IF(@@TRANCOUNT > 0)
			ROLLBACK TRANSACTION TrnEnsureVersion;
		THROW;
	END CATCH
END
