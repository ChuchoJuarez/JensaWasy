IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_inventarioDesalida' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_inventarioDesalida;
END
GO


CREATE PROCEDURE sp_inventarioDesalida
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @ID_INV INT = NULL,
    @no_controls VARCHAR(25) = NULL,
    @no_parte VARCHAR(35) = NULL,
    @descripcion VARCHAR(250) = NULL,
    @unidad INT = NULL,
    @Cantidad_Salida FLOAT = NULL,
    @UserAdd INT = NULL,
    @Bodega INT = NULL,
    @Peso FLOAT = NULL,
    @Serie VARCHAR(20) = NULL,
    @Seccion INT = NULL,
    @numero_referencia VARCHAR(25) = NULL,
    @no_controle VARCHAR(25) = NULL,
    @cantidad_bulto FLOAT = NULL,
    @unidad_bulto INT = NULL,
    @LOTE_TARIMA VARCHAR(20) = NULL,
    @LOTE_CLIENTE VARCHAR(20) = NULL,
    @LOTE VARCHAR(20) = NULL,
    @TARIMA INT = NULL,
    @PACKLIST VARCHAR(40) = NULL,
    @Pallet VARCHAR (40) = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO inventarioDesalida (
            ID_INV, no_controls, no_parte, descripcion, unidad, Cantidad_Salida,
            DateAdd, UserAdd, Bodega, Peso, Serie, Seccion,
            numero_referencia, no_controle, cantidad_bulto, unidad_bulto,
            LOTE_TARIMA, LOTE_CLIENTE, LOTE, TARIMA, PACKLIST, no_pallet
        )
        VALUES (
            @ID_INV, @no_controls, @no_parte, @descripcion, @unidad, @Cantidad_Salida,
             GETDATE(), @UserAdd, @Bodega, @Peso, @Serie, @Seccion,
            @numero_referencia, @no_controle, @cantidad_bulto, @unidad_bulto,
            @LOTE_TARIMA, @LOTE_CLIENTE, @LOTE, @TARIMA, @PACKLIST, @Pallet
        );

        SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Exit Inventory Register successfully' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE inventarioDesalida SET
            ID_INV = @ID_INV,
            no_controls = @no_controls,
            no_parte = @no_parte,
            descripcion = @descripcion,
            unidad = @unidad,
            Cantidad_Salida = @Cantidad_Salida,
            no_pallet = @Pallet,
            UserAdd = @UserAdd,
            Bodega = @Bodega,
            Peso = @Peso,
            Serie = @Serie,
            Seccion = @Seccion,
            numero_referencia = @numero_referencia,
            no_controle = @no_controle,
            cantidad_bulto = @cantidad_bulto,
            unidad_bulto = @unidad_bulto,
            LOTE_TARIMA = @LOTE_TARIMA,
            LOTE_CLIENTE = @LOTE_CLIENTE,
            LOTE = @LOTE,
            TARIMA = @TARIMA,
            PACKLIST = @PACKLIST
        WHERE ID = @ID;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Updated Exit Inventory successfully' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM inventarioDesalida
        WHERE ID = @ID;
        
        SELECT 1 AS Exito, 'Deleted Exit Inventory successfully' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM inventarioDesalida
        WHERE ID = @ID OR @ID IS NULL;
    END
    ELSE
    BEGIN
        SELECT 0 AS Exito, 'Invalid Action' AS Descripcion;
    END

    COMMIT TRANSACTION;
END TRY  
BEGIN CATCH  
    SELECT 0 AS Exito, ERROR_MESSAGE() AS Descripcion;
    ROLLBACK TRANSACTION;
END CATCH;   
END
GO
GRANT EXEC ON sp_inventarioDesalida TO Public;
GO