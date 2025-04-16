IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sps_obtenercatalogos' AND type = 'P')
BEGIN
	DROP PROCEDURE sps_obtenercatalogos;
END
GO
CREATE PROCEDURE sps_obtenercatalogos
(
   @tipoCatalogo CHAR(1) = '', 
   @valor VARCHAR(50) = '',
   @ParamExtra int =0
)
WITH ENCRYPTION
AS
BEGIN
IF @tipoCatalogo = 'A'
BEGIN
SELECT ID as strID, NOMBRE as strOficina
FROM BODEGAS
where activo=1
ORDER BY ID
END

IF @tipoCatalogo = 'B'
BEGIN
SELECT nom as strNombre, id as strClienteID,
Dir AS strDireccion,col AS strDireccion2, Cd + ', ' + Edo AS strCiudadEstado,
rfc AS strRFC, Tel AS strTelefono
FROM CLIENTE
WHERE NOM LIKE '%' + @valor + '%'
and activo=1
ORDER BY Nom
END

IF @tipoCatalogo = 'D'
BEGIN
SELECT ID AS id, descripcion AS descripcion
FROM cto_unidad
END


IF @tipoCatalogo = 'F'
BEGIN
IF @valor='W001'
BEGIN
SELECT ID AS id, descripcion AS descripcion
FROM SeccionesBodega
END
IF @valor='LAREDO'
BEGIN
SELECT ID AS id, descripcion AS descripcion
FROM SeccionesBodega
WHERE Activo = 0
END
ELSE
BEGIN
SELECT ID AS id, descripcion AS descripcion
FROM SeccionesBodega
WHERE descripcion LIKE '%' + @valor + '%'
END
END

IF @tipoCatalogo = 'G'
BEGIN
SELECT numparte AS strParte, numeroparteprov AS strPartePlexus, description AS strDescripcion, weightLbs AS strPeso, currency_type AS currency_type
FROM NumPartes
WHERE numparte LIKE '%' + @valor + '%' and Cliente_ID=@ParamExtra
ORDER BY numparte desc
END

IF @tipoCatalogo = 'H'
BEGIN
SELECT tranombre AS strLinea ,traClave AS strIdLinea
FROM Transfer
ORDER BY tranombre
END
/*
IF @tipoCatalogo = 'I'
BEGIN

SELECT codigo_retencion as codigo, descripcion as descripcion
FROM dst_cat_codigoRetencion
ORDER BY codigo_retencion
END

*/
	
	
	END
GO
GRANT EXEC ON sps_obtenercatalogos TO Public;
GO