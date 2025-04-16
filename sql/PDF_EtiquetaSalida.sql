IF EXISTS (SELECT name FROM sysobjects WHERE name = 'PDF_EtiquetaSalida' AND type = 'P')
BEGIN
	DROP PROCEDURE PDF_EtiquetaSalida;
END
GO
CREATE PROCEDURE PDF_EtiquetaSalida
(
	@noControl varchar(50) = '',
	@Pallet varchar(50) = ''
)
WITH ENCRYPTION
AS
BEGIN
select  convert(varchar(25),p.DATE_ADD,110) as fecha_gen,
convert(varchar(25),p.DATE_ADD,108) as hora_gen,c.Nom, l.tranombre as Nombre, e.caja,
COUNT(I.id) as Qty,
Un.descripcion as DescB,max(CAST(e.directo AS int)) AS directo,p.no_pallet
from Salidas e
left join cliente c on e.cliente= c.id
left join Transfer l on e.linea= l.traClave
left join inventarioDesalida I on i.no_controlS = e.no_control
left JOIN Pallets P ON P.no_pallet = I.no_pallet
left join cto_unidad Un on Un.Id = P.TipoBulto
where e.no_control = @noControl and P.no_pallet =CASE WHEN ISNULL(@Pallet,'') = '' THEN p.no_pallet ELSE @Pallet END
GROUP BY p.DATE_ADD,c.Nom, l.tranombre, e.caja,Un.descripcion,p.no_pallet
END
GO
GRANT EXEC ON PDF_EtiquetaSalida TO Public;
GO