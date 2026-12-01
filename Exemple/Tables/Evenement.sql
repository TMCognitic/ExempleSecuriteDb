CREATE TABLE [dbo].[Evenement]
(
	[Id] INT NOT NULL IDENTITY,
	[Nom] NVARCHAR(255) NOT NULL,
	[Actif] BIT NOT NULL
		CONSTRAINT DF_Evenement_Actif DEFAULT(1),
    CONSTRAINT [PK_Evenement] PRIMARY KEY ([Id]), 
    CONSTRAINT [U_Evenement_Nom] UNIQUE ([Nom]) 
)

GO

CREATE TRIGGER [dbo].[CTR_IODeleteEvenement]
ON [dbo].[Evenement]
INSTEAD OF DELETE
AS
BEGIN
    SET NoCount ON;
    UPDATE Evenement SET Actif = 0 WHERE Id IN (SELECT Id From deleted);
END