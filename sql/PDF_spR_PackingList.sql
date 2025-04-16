IF EXISTS (SELECT name FROM sysobjects WHERE name = 'PDF_spR_PackingList' AND type = 'P')
BEGIN
	DROP PROCEDURE PDF_spR_PackingList;
END
GO
CREATE PROCEDURE PDF_spR_PackingList
(
   @noControl VARCHAR(25) = '',
   @bodega INT = 0
)
WITH ENCRYPTION
AS
BEGIN

SELECT DISTINCT	
			convert(varchar(25),S.DATE_ADD,120) as FechaS,s.placas,
			l.traClave as Linea,
			co.Nombre as Consig,isnull(co.Direccion,'')+isnull(co.SectorCol,'') as 'Destino', 
			isnull(co.cd,'')+','+isnull(co.edo,'')+','+isnull(co.pais,'')+', ZIP'+isnull(co.cp,'') as 'DestinoCD',
			c.nom as 'Cliente',isnull(c.dir,'')+','+isnull(c.col,'')+','+isnull(c.cd,'')+','+isnull(c.edo,'')+
			','+isnull(c.pais,'')+', ZIP'+isnull(c.cp,'') as 'Origen', '' as Driver,
			I.cantidad_salida,
			U.descripcion as DESCB,
			I.no_parte,
			I.descripcion,
			s.no_control,
			s.caja,
			s.sellos,
			I.peso,
			i.cantidad_Salida,
			(SELECT SUM(IV.cantidad_salida)
			FROM Salidas EN
			LEFT JOIN inventarioDesalida IV ON IV.no_controls = EN.no_control AND EN.bodega = IV.bodega
			WHERE EN.no_control = S.no_control AND EN.bodega = S.bodega)  as TotalC,
				s.trackingBOL,
			S.especial_instructions,
			I.no_pallet,ISNULL(ub.descripcion,'PALLET') as TBulto, S.ReferenciaS
			FROM Salidas S
			left join inventarioDesalida I on I.no_controls =S.no_control
			left join Transfer L on L.traClave	=S.linea
			left join cliente c on c.id = S.cliente
			left join ConsignatariosBodega Co on Co.ID = S.Consignatario 
			left join Pallets Pa on Pa.no_pallet = i.no_pallet
			LEFT JOIN cto_unidad U ON U.ID = I.unidad
			LEFT JOIN cto_unidad Ub ON Ub.ID = Pa.TipoBulto
			where S.no_control =  @noControl and s.bodega = @bodega
			order by I.no_pallet

END
GO
GRANT EXEC ON PDF_spR_PackingList TO Public;
GO