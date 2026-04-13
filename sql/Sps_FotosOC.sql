IF EXISTS (SELECT name FROM sysobjects WHERE name = 'Sps_FotosOC' AND type = 'P')
BEGIN
	DROP PROCEDURE Sps_FotosOC;
END
GO
CREATE PROCEDURE Sps_FotosOC
(
	@OcId int
)
WITH ENCRYPTION
AS
BEGIN
select c.Id,c.Foto,
c.Comentario, u.Nombre, convert(varchar(16), c.date_add) as Fecha
from [OC_Fotos] c
left join [dbo].[Usuarios_General] u on c.User_Add = u.id
where c.OcId = @OcId

END
GO
GRANT EXEC ON Sps_FotosOC TO Public;
GO