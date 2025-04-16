IF EXISTS (SELECT name FROM sysobjects WHERE name = 'PDF_etiquetaTrailerSalida' AND type = 'P')
BEGIN
	DROP PROCEDURE PDF_etiquetaTrailerSalida;
END
GO
CREATE PROCEDURE PDF_etiquetaTrailerSalida
(
	@OC varchar(50) = '',
	@No_Control varchar(50)='',
	@Opcion int = 0
)
WITH ENCRYPTION
AS
BEGIN
IF @Opcion = 0 or @opcion is null 
BEGIN
	IF @OC <> '0'	
	BEGIN	
		SELECT OC.FOLIO,
		(SELECT tranombre FROM Transfer WHERE traClave=OC.Carrier) AS CARRIER, 
		OC.CAJA, 
		OC.DATEADD,
		OC.CLIENTE,
		OC.BODEGA 
		FROM OrdenesDeCarga OC WHERE OC.FOLIO=@OC
	END 
	/*ELSE 
	BEGIN
		SELECT T.No_Control AS 'FOLIO',
		(SELECT NOMBRE FROM dst_cat_lineas WHERE ID=T.Linea) AS CARRIER, 
		T.CAJA as 'CAJA', 
		T.Fecha_Llegada as 'DATEADD',
		T.CLIENTE,
		T.BODEGA 
		FROM DST_TRANSLOAD T WHERE T.No_Control=@No_Control
	END*/
END
/*ELSE 
BEGIN
	SELECT T.No_ControlS AS 'FOLIO',
	(SELECT NOMBRE FROM dst_cat_lineas WHERE ID=T.LineaSalida) AS CARRIER, 
	T.CAJASalida as 'CAJA', 
	T.Fecha_Salida as 'DATEADD',
	T.CLIENTE,
	T.BODEGA 
	FROM DST_TRANSLOAD T WHERE T.No_ControlS=@No_Control
END*/
END
GO
GRANT EXEC ON PDF_etiquetaTrailerSalida TO Public;
GO