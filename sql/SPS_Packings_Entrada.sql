IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_Packings_Entrada' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_Packings_Entrada;
END
GO
CREATE PROCEDURE SPS_Packings_Entrada
(
	@Control varchar(50) = ''

)
WITH ENCRYPTION
AS
BEGIN

select packlist as packlist from inventariovivo where no_control = @Control group by Packlist

END
GO
GRANT EXEC ON SPS_Packings_Entrada TO Public;
GO