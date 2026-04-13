IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_Entrada' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_UI_Entrada;
END
GO
CREATE PROCEDURE SP_UI_Entrada
(
@Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @control VARCHAR(25) = NULL,
    @bodegaId INT = NULL,
    @fecha_llegada SMALLDATETIME = NULL,
    @hora_llegada VARCHAR(15) = NULL,
    @cliente INT = NULL,
    @bl VARCHAR(25) = NULL,
    @factura VARCHAR(35) = NULL,
    @referencia_cliente VARCHAR(25) = NULL,
    @entrada VARCHAR(25) = NULL,
    @linea INT = NULL,
    @caja VARCHAR(10) = NULL,
    @sellos VARCHAR(50) = NULL,
    @comentarios VARCHAR(MAX) = NULL,
    @total_tarimas INT = NULL,
    @USER INT = NULL, 
    @numero_orden VARCHAR(30) = NULL,
    @gate_pass VARCHAR(30) = NULL,    
    @po VARCHAR(40) = NULL,
    @danada BIT = NULL,
    @pl BIT = NULL,
    @UnidadG INT = NULL,
    @Status INT = NULL,
    @Directo BIT = NULL,
    @Total_Tarimas2 INT = NULL,
    @Fecha_Descar DATE = NULL,
    @IniD VARCHAR(8) = NULL,
    @FinD VARCHAR(8) = NULL,
    @CAPTURAFINALIZADA BIT = NULL,
    @Transbordo bit =0,
    @LTL bit =0
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  
 IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Entrada (
            control, bodegaId, fecha_llegada, hora_llegada, cliente, bl, factura,
            referencia_cliente, entrada, linea, caja, sellos, comentarios, total_tarimas,
            USER_ADD, numero_orden, po, danada, pl,
            UnidadG, Status, Directo, Total_Tarimas2, Fecha_Descargo, IniD, FinD,
            CAPTURAFINALIZADA,gate_pass, Transbordo, LTL
        )
        VALUES (
            @control, @bodegaId, @fecha_llegada, @hora_llegada, @cliente, @bl, @factura,
            @referencia_cliente, @entrada, @linea, @caja, @sellos, @comentarios, @total_tarimas,
            @USER, @numero_orden, @po, @danada, @pl,
            @UnidadG, @Status, @Directo, @Total_Tarimas2, @Fecha_Descar, 
            getdate(), @FinD, @CAPTURAFINALIZADA,@gate_pass, @Transbordo, @LTL
        );
		SELECT @ID = SCOPE_IDENTITY()

	 Select 1 as Exito,convert(varchar(10),@ID)+ '-Entry Register successfully' as Descripcion

    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Entrada
        SET
            control = @control,
            bodegaId = @bodegaId,
            fecha_llegada = @fecha_llegada,
            hora_llegada = @hora_llegada,
            cliente = @cliente,
            bl = @bl,
            factura = @factura,
            referencia_cliente = @referencia_cliente,
            entrada = @entrada,
            linea = @linea,
            caja = @caja,
            sellos = @sellos,
            comentarios = @comentarios,
            total_tarimas = @total_tarimas,
            USER_UPDATE = @USER,
            DATE_UPDATE = getdate(),
            numero_orden = @numero_orden,
            gate_pass = @gate_pass,
            po = @po,
            danada = @danada,
            pl = @pl,
            UnidadG = @UnidadG,
            Status = @Status,
            Directo = @Directo,
            Total_Tarimas2 = @Total_Tarimas2,
            Fecha_Descargo = @Fecha_Descar,
            CAPTURAFINALIZADA = @CAPTURAFINALIZADA,
            Transbordo = @Transbordo,
            LTL= @LTL
        WHERE ID = @ID;
        update inventariovivo set Cliente = @cliente where no_control = @control
        if @CAPTURAFINALIZADA = 1
        begin
         UPDATE Entrada
         SET FinD =getdate()
         WHERE ID = @ID;
        end 


		Select 1 as Exito, convert(varchar(10),@ID)+ '-Updated Entry successfully' as Descripcion
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Entrada
        WHERE ID = @ID;
		Select 1 as Exito, 'Deleted Entry successfully' as Descripcion
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Entrada
        WHERE ID = @ID OR @ID IS NULL;
    END
    ELSE
    BEGIN
        PRINT 'Acción no válida';
    END

COMMIT TRANSACTION 
END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON SP_UI_Entrada TO Public;
GO