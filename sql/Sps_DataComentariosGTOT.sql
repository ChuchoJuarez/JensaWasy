IF EXISTS (SELECT name FROM sysobjects WHERE name = 'Sps_DataComentariosGTOT' AND type = 'P')
BEGIN
	DROP PROCEDURE Sps_DataComentariosGTOT;
END
GO
CREATE PROCEDURE Sps_DataComentariosGTOT
(
	@IDb int,
	@Tipo varchar(50) = ''
)
WITH ENCRYPTION
AS
BEGIN


IF @Tipo = 'GT'
begin 

/*solo lo que sea gt y que ot sea cero osea no exista de ot*/
select c.Id, isnull(g.NumOperacion,'') as GatePass,
isnull(D.PassOut,'') as OutPass, c.Typo as Tipo,
c.Comentario, u.Nombre, convert(varchar(17), c.date_add, 100) as Fecha
from Comentarios_GateOutPass c
left join [dbo].[Usuarios_General] u on c.user_id = u.id
left join Llegadas_registro  g on c.gt_id = g.id
left join Llegadas_registro_despacho d on c.ot_id = d.id
where gt_id = @IDb and c.Typo = 'GT'


end
else if @Tipo = 'OT'	
begin 
/*Solo lo que sea ot*/
select c.Id, isnull(g.NumOperacion,'') as GatePass,
isnull(D.PassOut,'') as OutPass, c.Typo as Tipo,
c.Comentario, u.Nombre, convert(varchar(17), c.date_add,100) as Fecha
from Comentarios_GateOutPass c
left join [dbo].[Usuarios_General] u on c.user_id = u.id
left join Llegadas_registro  g on c.gt_id = g.id
left join Llegadas_registro_despacho d on c.ot_id = d.id
where Ot_Id = @IDb and c.Typo = 'OT'

end
else 
begin 
/*Todo sin importar si es ot o gt*/
select c.Id, isnull(g.NumOperacion,'') as GatePass,
isnull(D.PassOut,'') as OutPass,  c.Typo as Tipo,
c.Comentario, u.Nombre, convert(varchar(17), c.date_add, 100) as Fecha
from Comentarios_GateOutPass c
left join [dbo].[Usuarios_General] u on c.user_id = u.id
left join Llegadas_registro  g on c.gt_id = g.id
left join Llegadas_registro_despacho d on c.ot_id = d.id
where gt_id = @IDb 

end 

END
GO
GRANT EXEC ON Sps_DataComentariosGTOT TO Public;
GO