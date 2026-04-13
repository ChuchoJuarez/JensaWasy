IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_inventariovivo' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_inventariovivo;
END
GO

CREATE PROCEDURE sp_inventariovivo
(
@Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @no_control VARCHAR(25) = NULL,
    @bodega INT = NULL,
    @serie VARCHAR(20) = NULL,
    @no_parte VARCHAR(35) = NULL,
    @descripcion VARCHAR(250) = NULL,
    @numero_referencia VARCHAR(25) = NULL,
    @cantidad FLOAT = NULL,
    @cantidad_disponible FLOAT = NULL,
    @unidad INT = NULL,
    @peso FLOAT = NULL,
    @seccion INT = NULL,
    @rack INT = NULL,
    @no_controlS VARCHAR(25) = NULL,
    @cantidad_salida FLOAT = NULL,
    @USER INT = NULL,   
    @no_pallet VARCHAR(40) = NULL,
    @no_parte_c VARCHAR(40) = NULL,
    @rma VARCHAR(40) = NULL,
    @Packlist VARCHAR(40) = NULL,
    @Cliente INT = NULL,
    @cantidad_bulto FLOAT = NULL,
    @unidad_bulto INT = NULL,
    @Damage BIT = NULL,
    @HAZMAT BIT = NULL,
    @STATUS VARCHAR(50) = NULL,
    @EXPIRATIONDATE SMALLDATETIME = NULL,
    @cantidad_retencion INT = NULL,
    @codigo_retencion VARCHAR(10) = NULL,
    @lote_tarima VARCHAR(20) = NULL,
    @temperature VARCHAR(10) = NULL,
    @lote_cliente VARCHAR(20) = NULL,
    @CANTIDAD_RENTENCION INT = NULL,
    @LOTE VARCHAR(20) = NULL,
    @HAZMAT_CODE VARCHAR(20) = NULL,
    @PARTEID INT = NULL,
    @ConsecutivoEntrada int = null
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  

  IF @Accion = 'INSERT'
    BEGIN

        INSERT INTO inventariovivo (
            no_control, bodega, serie, no_parte, descripcion, numero_referencia,
            cantidad, cantidad_disponible, unidad, peso, seccion, no_controlS,
            cantidad_salida, USER_ADD, no_pallet,
            no_parte_c, rma, Packlist, Cliente, cantidad_bulto, unidad_bulto,
            Damage, HAZMAT, STATUS, EXPIRATIONDATE, cantidad_retencion,
            codigo_retencion, lote_tarima, temperature, lote_cliente, CANTIDAD_RENTENCION,
            LOTE, HAZMAT_CODE, ParteId, rack,Cantidad_bulto_original,ConsecutivoEntrada
        )
        VALUES (
            @no_control, @bodega, @serie, @no_parte, @descripcion, @numero_referencia,
            @cantidad, @cantidad_disponible, @unidad, @peso, @seccion, @no_controlS,
            @cantidad_salida, @USER, @no_pallet,
            @no_parte_c, @rma, @Packlist, @Cliente, @cantidad_bulto, @unidad_bulto,
            @Damage, @HAZMAT, @STATUS, @EXPIRATIONDATE, @cantidad_retencion,
            @codigo_retencion, @lote_tarima, @temperature, @lote_cliente, @CANTIDAD_RENTENCION,
            @LOTE, @HAZMAT_CODE, @PARTEID, @rack, @cantidad_bulto, @ConsecutivoEntrada
        );

         SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) +'-'+ @no_control+ '-entry detail register successfully' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE inventariovivo
        SET
            no_control = @no_control,
            bodega = @bodega,
            serie = @serie,
            no_parte = @no_parte,
            descripcion = @descripcion,
            numero_referencia = @numero_referencia,
            cantidad = @cantidad,
            cantidad_disponible = @cantidad_disponible,
            unidad = @unidad,
            peso = @peso,
            seccion = @seccion,
            no_controlS = @no_controlS,
            cantidad_salida = @cantidad_salida,
            USER_UPDATE = @USER,
            DATE_UPDATE = getdate(),
            no_pallet = @no_pallet,
            no_parte_c = @no_parte_c,
            rma = @rma,
            Packlist = @Packlist,
            Cliente = @Cliente,
            cantidad_bulto = @cantidad_bulto,
            unidad_bulto = @unidad_bulto,
            Damage = @Damage,
            HAZMAT = @HAZMAT,
            STATUS = @STATUS,
            EXPIRATIONDATE = @EXPIRATIONDATE,
            cantidad_retencion = @cantidad_retencion,
            codigo_retencion = @codigo_retencion,
            lote_tarima = @lote_tarima,
            temperature = @temperature,
            lote_cliente = @lote_cliente,
            CANTIDAD_RENTENCION = @CANTIDAD_RENTENCION,
            LOTE = @LOTE,
            HAZMAT_CODE = @HAZMAT_CODE,
            rack = @rack,
            PARTEID = @PARTEID,
            Cantidad_bulto_original = @cantidad_bulto
        WHERE ID = @ID;
       SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) +'-'+ @no_control+ '-Updated entry detail successfully' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM inventariovivo
        WHERE ID = @ID;
               SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) +'-'+ @no_control+ '-Deleted entry detail successfully' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM inventariovivo
        WHERE ID = @ID OR @ID IS NULL;
    END
    ELSE
    BEGIN
        PRINT 'Acción no válida';
    END

END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON sp_inventariovivo TO Public;
GO