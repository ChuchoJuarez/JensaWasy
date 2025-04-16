IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spS_PickListDetalle' AND type = 'P')
BEGIN
	DROP PROCEDURE spS_PickListDetalle;
END
GO
CREATE PROCEDURE spS_PickListDetalle
(
   @control VARCHAR(25) = '',
   @bodega INT = 0
)
WITH ENCRYPTION
AS
BEGIN

DECLARE @DIRECTO BIT = (SELECT DIRECTO FROM SALIDAs WHERE NO_CONTROL=@CONTROL)

IF @DIRECTO=1 BEGIN 

	SELECT 
	Ins.numero_referencia AS 'Order Number',
	ins.no_controle as 'Control Arrival',
	Ins.no_parte AS 'Part  Number',
	Ins.cantidad_salida AS Quantity,
	Ins.serie AS 'Serial Number',	
	Ins.descripcion AS 'Description',
	U.descripcion AS Unit,	
	Ins.peso AS 'Weight',
	S.descripcion AS 'Section',
	SA.shipto AS 'Ship To',
	L.tranombre as 'Carrier',
	Sa.Caja as Trailer,
	Ins.ID, Ins.no_controlE AS 'Control', Ins.Bodega, Ins.seccion AS SeccionID,Ins.unidad AS UnidadID,
	'' AS Scanned,
    isnull(Ins.no_pallet,'') AS Pallet,
	 Ins.seccion  as S_ID,
	 Sa.Linea,Sa.cliente
	FROM inventarioDesalida Ins 	
	left join  Salidas SA on ins.no_controls = SA.no_control 
	LEFT JOIN SeccionesBodega S ON S.ID = Ins.seccion
	LEFT JOIN cto_unidad U ON U.ID = Ins.unidad
	Left join Transfer L on L.traClave= Sa.Linea
	WHERE Ins.no_controlS =@control AND Ins.bodega = @bodega

END

ELSE 

BEGIN

SELECT Ins.numero_referencia AS 'Order Number',
	ins.no_controle as 'Control Arrival',
	Ins.no_parte AS 'Part  Number',
	Ins.cantidad_salida AS Quantity,
	Ins.serie AS 'Serial Number',	
	Ins.descripcion AS 'Description',
	U.descripcion AS Unit,	
	Ins.peso AS 'Weight',
	S.descripcion AS 'Section',
	SA.shipto AS 'Ship To',
	L.tranombre as 'Carrier',
	Sa.Caja as Trailer,
	Ins.ID, Ins.no_controlE AS 'Control', Ins.Bodega, Ins.seccion AS SeccionID,Ins.unidad AS UnidadID,
	'' AS Scanned,
    isnull(Ins.no_pallet,'') AS Pallet,
	 Ins.seccion  as S_ID,
	 Sa.Linea,Sa.cliente
	FROM inventarioDesalida Ins 	
	left join  Salidas SA on ins.no_controls = SA.no_control 
	LEFT JOIN SeccionesBodega S ON S.ID = Ins.seccion
	LEFT JOIN cto_unidad U ON U.ID = Ins.unidad
	Left join Transfer L on L.traClave= Sa.Linea
	WHERE Ins.no_controlS = @control AND Ins.bodega = @bodega
  END

END
GO
GRANT EXEC ON spS_PickListDetalle TO Public;
GO