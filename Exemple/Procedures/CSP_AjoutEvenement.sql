CREATE PROCEDURE [AppUserSchema].[CSP_AjoutEvenement]
	@Nom NVARCHAR(255)
AS
BEGIN
	IF LEN(TRIM(@Nom)) = 0
	BEGIN
		RAISERROR('@Nom est invalide', 16, 1);
		RETURN -1;
	END

	IF EXISTS(SELECT Id FROM Evenement WHERE Nom = TRIM(@Nom))
	BEGIN
		RAISERROR('L''événement existe déjà', 16, 1);
		RETURN -1;
	END

	INSERT INTO Evenement (Nom) VALUES (TRIM(@Nom));
END
