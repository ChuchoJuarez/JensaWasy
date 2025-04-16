IF EXISTS (SELECT name FROM sysobjects WHERE name = 'PDF_PickList' AND type = 'P')
BEGIN
	DROP PROCEDURE PDF_PickList;
END
GO
CREATE PROCEDURE PDF_PickList
(
   @noControl VARCHAR(25) = '',
   @bodega INT = 0
)
WITH ENCRYPTION
AS
BEGIN


	SELECT S.no_control,
	CONVERT(varchar, S.fecha_salida, 111), RIGHT(S.hora_salida,8), 
	C.Nom, 
	'',--P.nombre, 
	--E. bl, E.referencia_cliente, 
	'',
	'',S.caja,
	S.sellos,
	I.serie, I.no_parte, I.descripcion, I.numero_referencia, I.cantidad_salida, 
	U.descripcion, I.peso,Ub.descripcion,I.cantidad_bulto, SE.descripcion as Seccion,
	isnull(co.Nombre,'')+' '+
	isnull(Co.Direccion,'')+' '+
	isnull(Co.SectorCol,'')+' '+
	isnull(Co.Cd,'')+' '+
	isnull(Co.Edo,'')+','+
	isnull(Co.Cp,'')+' '+
	isnull(Co.pais,'') as 'shipto',
	--S.shipto, 	
	S.especial_instructions, 
	'',
	'',
	(SELECT SUM(IV.cantidad_salida)
	FROM Salidas SA
	LEFT JOIN inventarioDesalida IV ON IV.no_controlS = SA.no_control AND SA.bodega = IV.bodega
	WHERE SA.no_control = S.no_control AND SA.bodega = S.bodega) as qty,
	/*isnull(I.Packlist, '')*/  '' as Packlist ,
	l.tranombre as Linea,s.REFERENCIAS as ReferenciaS
	FROM Salidas S	
	LEFT JOIN inventarioDesalida I ON I.no_controlS = S.no_control AND S.bodega = I.bodega
	LEFT JOIN cto_unidad U ON U.ID = I.unidad
	LEFT JOIN cto_unidad Ub ON Ub.ID = I.unidad_bulto
	LEFT JOIN SeccionesBodega SE ON SE.ID = I.seccion
	LEFT JOIN CLIENTE C ON C.id = S.cliente
	left join Transfer l On l.traClave =S.linea
	left join ConsignatariosBodega co on co.ID = s.Consignatario
	WHERE S.no_control = @noControl AND S.bodega = @bodega
END
GO
GRANT EXEC ON PDF_PickList TO Public;
GO