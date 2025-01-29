IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_TblUsuarios' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_TblUsuarios;
END
GO
CREATE PROCEDURE SPS_TblUsuarios
(
@Oficina  as int
)
WITH ENCRYPTION
AS
BEGIN

select 
ID,	
Nombre,	
UserN as Usuario,	
Email,	
Clave,	
Tipo,	
Nivel,	
Interno,	
Area,	
Oficina,	
Activo,	
Cel
from Usuarios_General where Oficina = @Oficina


END
GO
GRANT EXEC ON SPS_TblUsuarios TO Public;
GO