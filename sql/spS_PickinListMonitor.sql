IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spS_PickinListMonitor' AND type = 'P')
BEGIN
	DROP PROCEDURE spS_PickinListMonitor;
END
GO
CREATE PROCEDURE spS_PickinListMonitor
(
	@fechaInicio varchar(20) = ''
   ,@fechaFinal varchar(20) = ''
   ,@ClienteID int
    ,@Bodega int	
)
WITH ENCRYPTION
AS
BEGIN

SELECT 	
S.id as SalidaID,
	MAX(S.no_control) AS 'No Control',
	'' AS Detail,
	MAX(C.Nom) AS Customer,
	MAX(CONVERT(varchar, S.fecha_salida, 111))  AS 'Date',
	MAX(S.hora_salida) AS 'Time',
	MAX(T.tranombre) AS Carrier,
	MAX(S.caja) AS Trailer,
	'' AS 'Print Pick List Order',
	'' AS 'Scan Part Numbers',
	'' AS 'Build Bundles',	
	MAX(S.date_end_validateSNP) AS valSNP,
	MAX(S.date_end_validateSNI) AS valSNI,
	MAX(S.departure_date) AS valDeparture,
	MAX(S.bodega) AS BodegaID,
	'' as 'Edit PickList',	
	'' as 'Delete PickList',
	'' as 'Print BL',
	MAX(S.cliente) as cliente,
	MAX(S.linea) as linea,
	MAX(S.especial_instructions) as especial_instructions,
	MAX(S.sellos) as sellos,
	MAX(s.trackingBOL) as trackingBOL,
	MAX(s.caja) as caja,
	MAX(s.Consignatario) as Consignatario,
	MAX(S.placas) as placas, 
	MAX(S.OC) as OC,
	MAX(S.TipoF) as TipoF,
	MAX(convert(varchar,S.GenBodega)) as GenBodega,
	MAX(S.PO) as PO,
	'' AS FacturaEnviadaLCS,
	MAX(S.OrderNumber) as 'OrderNumber',
	MAX(S.referencias) as 'Reference',
	(select referencia_cliente from entrada where control = 
  (select top 1 no_control from inventariovivo where  no_controlS = S.no_control)) as 'RB Reference'
	FROM Salidas S
	LEFT JOIN CLIENTE C ON S.cliente =c.ID
	LEFT JOIN [Transfer] T ON T.traClave = S.linea	
	LEFT JOIN OrdenesDeCarga O ON  S.OC	=O.Folio
WHERE 
	S.fecha_salida BETWEEN 
		CONVERT(smalldatetime, @fechaInicio + ' 00:00:00', 120) 
		AND 
		CONVERT(smalldatetime, @fechaFinal + ' 23:59:59', 120)
	AND S.cancelado = 0 
	AND S.cliente = CASE WHEN @ClienteID <> '-1' THEN @ClienteID ELSE S.cliente END 
	AND S.bodega = CASE WHEN @Bodega <> '-1' THEN @Bodega ELSE S.bodega END  			
	GROUP BY S.NO_CONTROL,S.ID

END
GO
GRANT EXEC ON spS_PickinListMonitor TO Public;
GO