IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spUI_CancelarPick' AND type = 'P')
BEGIN
    DROP PROCEDURE spUI_CancelarPick;
END
GO

CREATE PROCEDURE spUI_CancelarPick
(
   @Folio_Salida VARCHAR (25) = '',
   @UserId Int = 0
)
WITH ENCRYPTION
AS
BEGIN
    DECLARE @ID varchar(15)            
    WHILE (SELECT COUNT(*) FROM inventariodesalida WHERE no_controls = @Folio_Salida) > 0
    BEGIN
        SELECT TOP 1 @ID = ID FROM inventariodesalida WHERE no_controls = @Folio_Salida
        
        DECLARE 
            @Cantidad FLOAT,
            @Restante FLOAT,
            @Seccion INT,
            @CantidadNueva FLOAT,                    
            @NoParte VARCHAR(50),
            @ControlE VARCHAR(20),    
            @ControlS VARCHAR(20),    
            @Pallet VARCHAR(20),    
            @ID_INV INT,
            @cantidadBultoActual INT,
            @cantidadBultoSalida INT,
            @QuantityPerBundl INT 

        SET @CantidadNueva = 0
        SET @cantidadBultoActual = 0
        SET @ID_INV = (SELECT id_inv FROM inventariodesalida WHERE id = @ID)
        SET @Cantidad = (SELECT TOP 1 Cantidad_Salida FROM inventariodesalida WHERE id = @ID)
        SET @cantidadBultoSalida = (SELECT TOP 1 ISNULL(cantidad_bulto, 0) FROM inventariodesalida WHERE id = @ID)
        SET @NoParte = (SELECT TOP 1 no_parte FROM inventariodesalida WHERE id = @ID)
        SET @ControlE = (SELECT TOP 1 no_controle FROM inventariodesalida WHERE id = @ID)
        SET @Pallet = (SELECT TOP 1 no_pallet FROM inventariodesalida WHERE id = @ID)
        SET @Seccion = (SELECT TOP 1 seccion FROM inventariodesalida WHERE id = @ID)
        SET @ControlS = (SELECT TOP 1 no_controls FROM inventariodesalida WHERE id = @ID)

        SET @Restante = CASE 
            WHEN @ID_INV IS NULL THEN (SELECT TOP 1 cantidad_disponible FROM inventariovivo WHERE no_parte = @NoParte AND no_control = @ControlE AND seccion = @Seccion)
            ELSE (SELECT TOP 1 cantidad_disponible FROM inventariovivo WHERE id = @ID_INV) 
        END

        SET @cantidadBultoActual = CASE 
            WHEN @ID_INV IS NULL THEN (SELECT TOP 1 ISNULL(cantidad_bulto, 0) FROM inventariovivo WHERE no_parte = @NoParte AND no_control = @ControlE AND seccion = @Seccion)
            ELSE (SELECT TOP 1 ISNULL(cantidad_bulto, 0) FROM inventariovivo WHERE id = @ID_INV) 
        END
		    SET @CantidadNueva = @Cantidad + @Restante

    IF @ID_INV IS NULL
    BEGIN
        UPDATE inventariovivo 
        SET cantidad_disponible = @CantidadNueva 
        WHERE no_parte = @NoParte 
          AND no_control = @ControlE 
          AND seccion = @Seccion 
    END
    ELSE
    BEGIN
        UPDATE inventariovivo 
        SET cantidad_disponible = @CantidadNueva 
        WHERE id = @ID_INV
    END

    DELETE FROM pallets WHERE no_pallet = @Pallet
    DELETE FROM inventariodesalida WHERE id = @ID

    UPDATE salidas 
    SET cancelado = 1, 
        user_cancel = @UserId, 
        DATE_UPDATE = GETDATE() 
    WHERE no_control = @Folio_Salida

    IF (SELECT DIRECTO FROM salidas WHERE NO_CONTROL = @Folio_Salida) = 1
    BEGIN
        DECLARE @CANTIDADGENERAL INT = (SELECT CANTIDAD_SALIDA_TARIMAS FROM Salidas WHERE NO_CONTROL = @Folio_Salida)
        UPDATE Entrada 
        SET TOTAL_TARIMAS = TOTAL_TARIMAS + @CANTIDADGENERAL 
        WHERE control = @ControlE
    END

        -- Aquí estaba el END de más (lo eliminamos)
    END  -- Cierre del WHILE


END  -- Cierre final del PROCEDURE
GO

GRANT EXEC ON spUI_CancelarPick TO Public
GO