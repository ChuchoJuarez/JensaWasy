IF EXISTS (SELECT name FROM sysobjects WHERE name = 'PDF_spR_RelSalida' AND type = 'P')
BEGIN
	DROP PROCEDURE PDF_spR_RelSalida;
END
GO
CREATE PROCEDURE PDF_spR_RelSalida
(
   @FolioOC VARCHAR(25) = '',
   @bodega INT = 0
)
WITH ENCRYPTION
AS
BEGIN
SELECT DISTINCT
oc.folio,
convert(varchar(25),oc.DateADD,120) as FechaOC,
convert(varchar(25),S.DATE_ADD,120) as FechaS,s.placas,
		 l.tranombre as Linea,
	co.Nombre as Consig,isnull(co.Direccion,'')+isnull(co.SectorCol,'') as 'Destino', 
	isnull(co.cd,'')+', '+isnull(co.edo,'')+', '+isnull(co.pais,'')+',  ZIP'+isnull(co.cp,'') as 'DestinoCD',
	c.nom as 'Cliente',isnull(c.dir,'')+','+isnull(c.col,'')+','+isnull(c.cd,'')+','+isnull(c.edo,'')+
	', '+isnull(c.pais,'')+',  ZIP'+isnull(c.cp,'') as 'Origen', '' as Driver,
	I.cantidad_salida,
	U.descripcion as DESCB,
	I.no_parte,
	I.descripcion,
	s.no_control,
	s.PO,
	s.caja,
	s.sellos,
	I.peso,
    i.cantidad_Salida,
	I.no_controls,
	(SELECT SUM(IV.cantidad_salida)
	FROM Salidas EN
	LEFT JOIN inventarioDesalida IV ON IV.no_controls = EN.no_control AND EN.bodega = IV.bodega
	WHERE EN.no_control = S.no_control AND EN.bodega = S.bodega)  as TotalC,
		s.trackingBOL,
	S.especial_instructions,
	I.no_pallet,
	--isnull((select DESCB from PAQ_DESCB where ID = p.TipoBulto),'PALLET/BUNDLE') as Tpallet
	isnull(Ub.descripcion,'PALLET/BUNDLE') as Tpallet, 
	s.directo, (SELECT SUM(EN.Cantidad_Salida_Tarimas)
	FROM Salidas EN	
	WHERE EN.OC = oc.folio AND EN.bodega = S.bodega) AS cantidad_salida_tarimas,
	ENTRADA.referencia_cliente, I2.Packlist AS 'packing_list', S.PO, S.ReferenciaS
	FROM OrdenesDeCarga oc
	left join Salidas S on S.OC = OC.Folio
	left join Pallets p on p.Orden_carga = OC.id
	left join inventarioDesalida I on I.no_controls =S.no_control 
	left join Transfer L on L.traClave	=S.linea
	left join cliente c on c.id = S.cliente
	left join ConsignatariosBodega Co on Co.ID = S.Consignatario 
	LEFT JOIN cto_unidad U ON U.ID = I.unidad	
	LEFT JOIN cto_unidad Ub ON Ub.ID = p.TipoBulto		
	LEFT JOIN Entrada ENTRADA ON I.no_controlE=ENTRADA.control	
	LEFT JOIN inventariovivo I2 ON I2.ID = I.ID_INV
	where oc.Folio = @FolioOC and s.bodega = @bodega
	order by i.no_controls, I.no_pallet

END
GO
GRANT EXEC ON PDF_spR_RelSalida TO Public;
GO