IF EXISTS (SELECT name FROM sysobjects WHERE name = 'PDF_BlRpt' AND type = 'P')
BEGIN
	DROP PROCEDURE PDF_BlRpt;
END
GO
CREATE PROCEDURE PDF_BlRpt
(
   @noControl VARCHAR(25) = '',
   @bodega INT = 0
)
WITH ENCRYPTION
AS
BEGIN

SELECT distinct E.no_control, 
	C.Nom, 
	 E.caja, E.sellos,convert(VARCHAR(10),E.fecha_salida,126) AS Fecha,E.placas,
	'' AS serie, I.no_parte, I.descripcion, E.no_control as numero_referencia, I.cantidad_salida, I.peso,
		 l.tranombre AS Linea,
	co.Nombre as Consig,isnull(co.Direccion,'')+isnull(co.SectorCol,'') as 'Destino', 
	isnull(co.cd,'')+','+isnull(co.edo,'')+','+isnull(co.pais,'')+', ZIP'+isnull(co.cp,'') AS 'DestinoCD',
	c.nom AS 'Cliente',isnull(c.dir,'')+','+isnull(c.cd,'')+','+isnull(c.edo,'')+
	','+isnull(c.pais,'')+', ZIP'+isnull(c.cp,'') AS 'Origen', E.Driver AS Driver,	
	(SELECT SUM(IPESO.Peso) FROM inventariodesalida 
IPESO LEFT JOIN inventariovivo PESOL ON IPESO.no_controls=PESOL.no_controlS  and IPESO.ID_INV=PESOL.id
WHERE IPESO.no_controls=E.NO_CONTROL) AS 'TOTALPESO',
	E.especial_instructions,
(SELECT distinct SUM(isnull(IV.cantidad_salida,0))
	FROM salidas EN
	LEFT JOIN inventariodesalida IV ON IV.no_controls = EN.no_control AND EN.bodega = IV.bodega
	WHERE EN.no_control = E.no_control AND EN.bodega = E.bodega)  AS TotalC,E.TipoF,isnull(pq.descripcion,'Packages') AS Unidad,
	(SELECT Cantidad_Salida_Tarimas 
	FROM salidas EN
	WHERE EN.no_control = E.no_control AND EN.bodega = E.bodega)  AS TotalP,
	c.nom AS 'Cliente',isnull(o.direccion,'')+','+isnull(o.ciudad_estado,'')+
	','+isnull(o.pais,'')+', ZIP '+isnull(o.cp,'') AS 'Origen2',E.PO,e.REFERENCIAS
	FROM salidas E
	LEFT JOIN inventariodesalida I ON I.no_controls = E.no_control AND E.bodega = I.bodega
	LEFT JOIN CLIENTE C ON C.id = E.cliente
	LEFT JOIN ConsignatariosBodega co on co.ID = e.Consignatario
	LEFT JOIN cto_unidad pq on pq.ID = i.unidad
	LEFT JOIN Transfer l on l.traClave = e.linea
	LEFT JOIN BODEGAS O ON O.ID = E.bodega
	WHERE E.no_control = @noControl AND E.bodega = @bodega

END
GO
GRANT EXEC ON PDF_BlRpt TO Public;
GO