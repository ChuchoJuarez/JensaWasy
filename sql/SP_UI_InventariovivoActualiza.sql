IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_InventariovivoActualiza' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_UI_InventariovivoActualiza;
END
GO
CREATE PROCEDURE SP_UI_InventariovivoActualiza
(
    @cantidad FLOAT = 0,
	@cantidadB FLOAT  = 0,
	@ID INT = 0,
	@bodega INT = 0,
	@controlE VARCHAR(25) = '',	
	@controlS VARCHAR(25) = '',
    @usuario INT = 0
)
WITH ENCRYPTION
AS
BEGIN
            UPDATE inventariovivo SET 
			cantidad_salida = @cantidad, 
			cantidad_disponible = ISNULL(cantidad_disponible,0) - @cantidad, 
			no_controlS = @controlS,
			USER_UPDATE = @usuario,
			DATE_UPDATE = GETDATE()
			WHERE ID = @ID
END
GO
GRANT EXEC ON SP_UI_InventariovivoActualiza TO Public;
GO

