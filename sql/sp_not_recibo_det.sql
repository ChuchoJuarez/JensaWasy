IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_not_recibo_det' AND type = 'P')
BEGIN
	DROP PROCEDURE sp_not_recibo_det;
END
GO
CREATE PROCEDURE sp_not_recibo_det
(
   @noControl VARCHAR(25) = '',
   @bodega INT = 0,
   @Notificado int = 0
)
WITH ENCRYPTION
AS
BEGIN

	SELECT Distinct 
			E.control, --0	
			CONVERT(varchar, E.fecha_llegada, 111) as 'fecha_llegada',  --1
			LEFT(E.hora_llegada,5) as 'hora_llegada',  --2
			C.Nom, --3
			'' as nombre, --4
			E. bl, --5
			E.referencia_cliente, --6
			E.caja as caja, --7	
			E.sellos,--8
			I.serie, --9
			I.no_parte, --10
			I.descripcion, --11
			I.numero_referencia, --12
			I.cantidad, --13
			U.descripcion as 'unit' , --14
			I.peso, --15
			S.descripcion as 'seccion', --16
			(SELECT SUM(IV.cantidad) 
			FROM Entrada EN 
			LEFT JOIN inventariovivo IV ON IV.no_control = EN.control AND EN.bodegaId = IV.bodega
			WHERE EN.control = E.control AND EN.bodegaId = E.bodegaId) as 'sum', --17
			E.danada,--18
			l.tranombre as Linea, --19
			E.total_tarimas, --20
			E.factura, --21
			TRIM(I.Packlist) AS Packlist, --22
			Ub.descripcion as 'unit_bundle', --23
			I.cantidad_bulto,	-- 24
			'' AS 'REFERENCIA_INTERNA', --25
			'' AS 'lote_cliente', --26
			I.LOTE_TARIMA --27
			FROM Entrada E
			LEFT JOIN inventariovivo I ON I.no_control = E.control AND E.bodegaId = I.bodega
			LEFT JOIN cto_unidad U ON U.ID = I.unidad
			LEFT JOIN cto_unidad Ub ON Ub.ID = I.unidad_bulto
			LEFT JOIN SeccionesBodega S ON S.ID = I.seccion
			LEFT JOIN CLIENTE C ON C.Id = E.cliente
			left join Transfer l on l.traClave=E.linea	
			WHERE E.control = @noControl AND E.bodegaId = @bodega	

	IF @Notificado = 1
	BEGIN
		UPDATE Entrada SET Notificado = 1 WHERE control=@noControl AND bodegaId=@bodega		
	END

  END
GO
GRANT EXEC ON sp_not_recibo_det TO Public;
GO
