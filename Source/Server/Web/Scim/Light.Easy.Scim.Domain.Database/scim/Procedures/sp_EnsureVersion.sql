CREATE PROCEDURE [scim].[sp_EnsureVersion]
	@VersionDefinition NVARCHAR(MAX)
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION TrnEnsureVersion

		DECLARE @Version INT;
		DECLARE @Name NVARCHAR(255);
		DECLARE @Description NVARCHAR(MAX);
		DECLARE @Required NVARCHAR(MAX);
		DECLARE @Optional NVARCHAR(MAX);

		-- Get the outermost structures
		SELECT
				@Version = [Version],
				@Name = [Name],
				@Description = [Description],
				@Required = [Required], 
				@Optional = [Optional]
		FROM OPENJSON(@VersionDefinition)
		WITH (
				[Version]		INT,
				[Name]			NVARCHAR(255),
				[Description]	NVARCHAR(MAX),
				[Required]		NVARCHAR(MAX) AS JSON,
				[Optional]		NVARCHAR(MAX) AS JSON
			 )

		IF @Version IS NULL
		BEGIN
			RAISERROR('Version not found in JSON.', 16, 1);
		END

		IF @Name IS NULL
		BEGIN
			RAISERROR('Version name not found in JSON.', 16, 1);
		END

		IF @Description IS NULL
		BEGIN
			RAISERROR('Version description not found in JSON.', 16, 1);
		END

		IF @Required IS NULL AND @Optional IS NULL
		BEGIN
			RAISERROR('Required or optional fields not found in JSON.', 16, 1);
		END
		
		DECLARE @VersionId INT = (SELECT TOP 1 [Id] FROM [scim].Versions WHERE [Number] = @Version);		

		-- Create the Version record
		IF @VersionId IS NULL
		BEGIN
			DECLARE @VersionIdT TABLE (Id INT NOT NULL);
			
			PRINT 'Creating new version record.';

			INSERT INTO [scim].Versions			
			(
				[Number],
				[Name],
				[Description],
				[Created]
			)
			OUTPUT inserted.Id INTO @VersionIdT
			VALUES
			(
				@Version,
				@Name,
				@Description,
				CURRENT_TIMESTAMP
			)

			SELECT @VersionId = Id FROM @VersionIdT;

		END
		
		PRINT CONCAT('Version Id: ', @VersionId);		
				
		-- Drill down to the indifidual fields & unify the required/optional structures
		DECLARE @SemiProcessed TABLE
		(
			[FieldNr]			INT IDENTITY  NOT NULL,
			[Name]					NVARCHAR(MAX),	
			[IsRequired]			BIT,
			[IsDisabledForCreate]	BIT,
			[IsDisabledForUpdate]	BIT,
			[IsRestrictedToValues]	NVARCHAR(MAX),
			[AlsoKnownAs]			NVARCHAR(MAX),
			[PreviouslyKnownAs]		NVARCHAR(MAX)
		);

		INSERT INTO @SemiProcessed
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
		
		-- Insert missing version fields
		INSERT INTO [scim].[VersionFields]
		(
			[VersionId],
			[Name],
			[IsRequired],
			[IsDisabledForCreate],
			[IsDisabledForUpdate],
			[Created]
		)
		SELECT
			@VersionId,
			SP.[Name],
			SP.[IsRequired],
			SP.[IsDisabledForCreate],
			SP.[IsDisabledForUpdate],
			CURRENT_TIMESTAMP
		FROM
			@SemiProcessed SP
		LEFT JOIN [scim].[VersionFields] VF 
			ON VF.VersionId = @VersionId AND VF.[Name] = SP.[Name]
		WHERE 
			VF.[Id] IS NULL;
		
		-- Create fields, that are not yet present in DB
		INSERT INTO [scim].[Fields]
		(
			[Name],
			[Created]
		)
		SELECT
			SP.[Name],
			CURRENT_TIMESTAMP
		FROM
			@SemiProcessed SP
		LEFT JOIN [scim].[Fields] F ON F.[Name] = SP.[Name]
		WHERE 
			F.[Id] IS NULL;

		-- Fully expand the structure

		DECLARE @Processed TABLE
		(
			[FieldNr]				INT,
			[VersionFieldId]		INT,
			[Name]					NVARCHAR(MAX),				
			[IsRestrictedToValues]	NVARCHAR(MAX),
			[AlsoKnownAs]			NVARCHAR(MAX),
			[PreviouslyKnownAs]		NVARCHAR(MAX)
		)

		INSERT INTO @Processed
		SELECT
			sp.[FieldNr],
			VF.[Id],
			VF.[Name],			
			irtv.[IsRestrictedToValues],
			aka.[AlsoKnownAs],
			pka.[PreviouslyKnownAs]
		FROM @SemiProcessed sp
		INNER JOIN [scim].VersionFields VF ON VF.VersionId = @VersionId AND sp.Name = VF.Name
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

		--Insert missing field specifics
		DECLARE @CurrentFieldNr INT = 0;
		DECLARE @CurrentFieldId INT = 0;
		DECLARE @MaxPropertyNr INT = (SELECT MAX(FieldNr) FROM @SemiProcessed);
		
		WHILE @CurrentFieldNr < @MaxPropertyNr
		BEGIN
			SET @CurrentFieldNr = @CurrentFieldNr + 1;
			SET @CurrentFieldId = (SELECT DISTINCT VersionFieldId FROM @Processed WHERE FieldNr = @CurrentFieldNr);
			PRINT CONCAT(@CurrentFieldNr, ' => ', @CurrentFieldId);

			DELETE FROM [scim].VersionFieldsAlsoKnownAs
			WHERE VersionFieldId = @CurrentFieldId;

				INSERT INTO [scim].VersionFieldsAlsoKnownAs
				(
					[VersionFieldId],
					[AlsoKnownAs],
					[Created]
				)
				SELECT
					AKA.[VersionFieldId],
					AKA.[AlsoKnownAs],
					CURRENT_TIMESTAMP
				FROM
					(
						SELECT DISTINCT 
							[VersionFieldId], 
							[AlsoKnownAs]
						FROM 
							@Processed
						WHERE
							FieldNr = @CurrentFieldNr
						AND AlsoKnownAs IS NOT NULL
					) AS AKA	
			
			--SELECT DISTINCT [AlsoKnownAs] FROM @Processed
			--WHERE FieldNr = @CurrentFieldNr;

			--SELECT DISTINCT [PreviouslyKnownAs] FROM @Processed
			--WHERE FieldNr = @CurrentFieldNr;
		END;

		SELECT * FROM @Processed

		COMMIT TRANSACTION TrnEnsureVersion
	END TRY
	BEGIN CATCH
		IF(@@TRANCOUNT > 0)
			ROLLBACK TRANSACTION TrnEnsureVersion;
		THROW;
	END CATCH
END