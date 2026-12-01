CREATE PROCEDURE [AppUserSchema].[CSP_GetEvenements]
	@All BIT = 0
AS
BEGIN
	IF @All = 1
		SELECT Id, Nom FROM Evenement;
	ELSE
		SELECT Id, Nom FROM Evenement WHERE Actif = 0;

	RETURN 0
END
