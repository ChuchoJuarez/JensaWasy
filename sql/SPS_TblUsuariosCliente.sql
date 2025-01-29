IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_TblUsuariosCliente' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_TblUsuariosCliente;
END
GO
CREATE PROCEDURE SPS_TblUsuariosCliente
(
@KeyCompany  as Varchar(25)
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
from Usuarios_Cliente where KeyCompany = @KeyCompany


END
GO
GRANT EXEC ON SPS_TblUsuariosCliente TO Public;
GO