CREATE PROCEDURE [AppUserSchema].[CSP_SupprimerEvenement]
	@Id int
AS
BEGIN
	UPDATE Evenement SET Actif = 0 WHERE Id = @Id;
	RETURN 0
END
