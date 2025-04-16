IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_Salidas' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_UI_Salidas;
END
GO

CREATE PROCEDURE SP_UI_Salidas
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @no_control VARCHAR(25) = NULL,
    @bodega INT = NULL,
    @cliente INT = NULL,
    @linea INT = NULL,
    @caja VARCHAR(10) = NULL,
    @placas VARCHAR(10) = NULL,
    @sellos VARCHAR(50) = NULL,
    @USER INT = NULL,
    @trackingBOL VARCHAR(40) = NULL,
    @gps VARCHAR(40) = NULL,
    @especial_instructions VARCHAR(MAX) = NULL,
    @shipto VARCHAR(MAX) = NULL,
    @packing VARCHAR(25) = NULL,
    @Consignatario INT = NULL,
    @TipoF INT = NULL,
    @Directo BIT = NULL,
    @Cantidad_Salida_Tarimas INT = NULL,
    @Notificado BIT = NULL,
    @PO VARCHAR(40) = NULL,
    @ORDERNUMBER VARCHAR(50) = NULL,
    @DRIVER VARCHAR(50) = NULL,
	@CAPTURA_FINALIZADA BIT = NULL,
    @REFERENCIAS VARCHAR(50) = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Salidas (
            no_control, bodega, fecha_salida, hora_salida, cliente, linea, caja,
            placas, sellos, USER_ADD, DATE_ADD, trackingBOL, gps,
            departure_date, especial_instructions, shipto, packing, Consignatario,
            Finalizada, TipoF, Directo, Cantidad_Salida_Tarimas,
            Notificado, PO, ORDERNUMBER, DRIVER, REFERENCIAS
        )
        VALUES (
            @no_control, @bodega, GETDATE(), CONVERT(VARCHAR,GETDATE(), 8), @cliente, @linea, @caja,
            @placas, @sellos, @USER, GETDATE(), @trackingBOL, @gps,
            GETDATE(), @especial_instructions, @shipto, @packing, @Consignatario,
            0, @TipoF, @Directo, @Cantidad_Salida_Tarimas,
            @Notificado, @PO, @ORDERNUMBER, @DRIVER,@Referencias
        );
        
        SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) +'-'+ @no_control+ '-Exit Register successfully' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Salidas SET
            no_control = @no_control,
            bodega = @bodega,
            cliente = @cliente,
            linea = @linea,
            caja = @caja,
            placas = @placas,
            sellos = @sellos,
            USER_UPDATE = @USER,
            DATE_UPDATE = GETDATE(),
            trackingBOL = @trackingBOL,
            gps = @gps,
            especial_instructions = @especial_instructions,
            shipto = @shipto,
            packing = @packing,
            Consignatario = @Consignatario,
            TipoF = @TipoF,
            Directo = @Directo,
            Cantidad_Salida_Tarimas = @Cantidad_Salida_Tarimas,
            Notificado = @Notificado,
            PO = @PO,
            ORDERNUMBER = @ORDERNUMBER,
            CAPTURA_FINALIZADA = @CAPTURA_FINALIZADA,
            DRIVER = @DRIVER,
            REFERENCIAS = @REFERENCIAS
        WHERE ID = @ID;
        
        IF @CAPTURA_FINALIZADA = 1
        BEGIN
            UPDATE Salidas
            SET Fecha_fin = GETDATE()
            WHERE ID = @ID;
        END
        
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) +'-'+ @no_control+ '-Updated Exit successfully' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Salidas
        WHERE ID = @ID;
        
        SELECT 1 AS Exito, 'Deleted Exit successfully' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Salidas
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

GRANT EXEC ON SP_UI_Salidas TO Public;
GO