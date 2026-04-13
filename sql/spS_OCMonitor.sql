IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spS_OCMonitor' AND type = 'P')
BEGIN
	DROP PROCEDURE spS_OCMonitor;
END
GO
CREATE PROCEDURE spS_OCMonitor
(
	@fechaInicio SMALLDATETIME = ''
   ,@fechaFinal SMALLDATETIME = ''
    ,@ClienteID int
	,@Bodega int	
)
WITH ENCRYPTION
AS
BEGIN		
		SELECT distinct
	'' as '<span class="fas fa-eye"><span>',	
	OC.Folio AS 'Load Order',	
	c.Nom as 'Customer',
	T.tranombre as 'Carrier',
	Oc.Caja as 'Trailer',
	'' AS 'Trailer Label',
	CONVERT(varchar(25),OC.DateADD,120) as 'Date',
	'<button type="button" class="btn btn-outline-primary"
	  onclick="OPJas('+convert(varchar(10),OC.Id)+','+convert(varchar(10),OC.Bodega)+',2)">
	  <span class="fas fa-print"></span></button>' as 'Print Load Order',


	  case isnull(OC.Activa,0) when 0 
	  then
			--'<div class="d-grid gap-2 my-2 d-md-flex justify-content-center"><div class="d-grid gap-2"><button type="button" class="btn btn-sm btn-warning" id="departureDocumentButton" onclick="openDepartureDocumentModal('+  convert(varchar(20), OC.ID)  +')">Upload Documents</button></div></div>'
			'<div class="d-grid gap-2 my-2 d-md-flex justify-content-center"><div class="d-grid gap-2"><span class="fas fa-calendar-check text-success"></span></div></div>'
	  
	  else
	'<button type="button" class="btn btn-outline-dark" 
	  onclick="OPJas('+convert(varchar(10),OC.Id)+','+convert(varchar(10),OC.Bodega)+',3)">
	  <span class="fas fa-barcode"></span></button>' end as 'Load',


	OC.Bodega as BodegaID,
	Oc.ID,
	OC.Activa,
	CONVERT(varchar, OC.Fecha_Cierre, 120)  AS 'Date Scan',
  case isnull(OC.Activa,0) when 0 then '' else
	'<button type="button" class="btn btn-outline-danger" 
	  onclick="CancelOC('+convert(varchar(10),OC.Id)+')">
	  <span class="fas fa-trash"></span></button>' end as 'Cancel Load Order',
	    case isnull(OC.Activa,0) when 1 then ''
		else
	  '' end  as 'Set Real Time Departure',
ISNULL(TRY_CONVERT(varchar(23), oc.Fecha_salida_real, 120), '') AS 'Real Date',
ISNULL(TRY_CONVERT(varchar(23), oc.Fecha_salida_real, 108), '') AS 'Real Time',
	 '<button type="button" class="btn btn-outline-info" 
	  onclick="PrintControlLabel('+convert(varchar(10),OC.Id)+')">
	  <span class="fas fa-qrcode"></span></button>'  as 'Folder Label',
	  case when ( isnull(OC.Activa,0) = 0 and OC.Despachada=0 )
	  then
		'<button type="button" class="btn btn-outline-warning" 
	  onclick="OPJas('+convert(varchar(10),OC.Id)+','+convert(varchar(10),OC.Bodega)+',4)">
	  <span class="fas fa-camera text-warning"></span></button>' 
	  else ''
	  end as 'Photos',
	  (select referencia_cliente from entrada where control = 
(select top 1 no_control from inventariovivo where  no_controlS =SALIDA.no_control)) as 'RB Reference'
	FROM  OrdenesDeCarga OC 
	LEFT JOIN CLIENTE C ON C.id = OC.Cliente
	LEFT JOIN Transfer T ON T.traClave = OC.Carrier	
	LEFT JOIN Salidas SALIDA ON OC.FOLIO=SALIDA.OC and salida.oc is not null	
	INNER JOIN Pallets P ON P.ORDEN_CARGA = OC.ID
	WHERE OC.DateADD BETWEEN @fechaInicio + '00:00:00' AND @fechaFinal + '23:59:59' 
	and   
	OC.cliente=CASE WHEN @ClienteID<>'-1' THEN @ClienteID ELSE OC.cliente END 
	and   
	OC.bodega=CASE WHEN @Bodega<>'-1' THEN @Bodega ELSE OC.bodega END 

	/*	And OC.Activa = 1*/
	and (isnull(OC.cancelada,'') <>1)		
	ORDER BY Oc.FOLIO DESC	
  END
GO
GRANT EXEC ON spS_OCMonitor TO Public;
GO