IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spI_EntradaPckList' AND type = 'P')
BEGIN
	DROP PROCEDURE spI_EntradaPckList;
END
GO
CREATE PROCEDURE spI_EntradaPckList
(
   @Entrada VARCHAR(50) = '',
   @Packlist VARCHAR(150) = '',
   @UserInsert int

)
WITH ENCRYPTION
AS
BEGIN	

INSERT INTO Entrada_Packlist(Entrada, Packlist,UserADD)
		VALUES( @Entrada, TRIM(@Packlist), @UserInsert)
END
GO
GRANT EXEC ON spI_EntradaPckList TO Public;
GO

