IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spD_Detentry' AND type = 'P')
BEGIN
	DROP PROCEDURE spD_Detentry;
END
GO
CREATE PROCEDURE spD_Detentry
(
   @noControl VARCHAR (25) = ''

)
WITH ENCRYPTION
AS
BEGIN
		Delete from inventariovivo where  no_control = @noControl;

END
GO
GRANT EXEC ON spD_Detentry TO Public;
GO