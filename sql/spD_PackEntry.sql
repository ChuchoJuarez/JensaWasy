IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spD_PackEntry' AND type = 'P')
BEGIN
	DROP PROCEDURE spD_PackEntry;
END
GO
CREATE PROCEDURE spD_PackEntry
(
   @noControl VARCHAR (25) = ''

)
WITH ENCRYPTION
AS
BEGIN
		Delete from Entrada_Packlist where  Entrada = @noControl;

END
GO
GRANT EXEC ON spD_PackEntry TO Public;
GO