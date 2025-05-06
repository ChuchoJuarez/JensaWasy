IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_NumPartes' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_NumPartes;
END
GO

CREATE PROCEDURE sp_NumPartes
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @description VARCHAR(250) = NULL,
    @numparte VARCHAR(20) = NULL,
    @numeroparteprov VARCHAR(20) = NULL,
    @USER_ADD INT = NULL,
    @DATE_ADD DATETIME = NULL,
    @USER_UPDATE INT = NULL,
    @DATE_UPDATE DATETIME = NULL,
    @weightlbs MONEY = NULL,
    @Activo BIT = NULL,
    @Cliente_ID INT = NULL,
    @PrecioUnitario MONEY = NULL,
    @Unidad1 INT = NULL,
    @Cantidad1 INT = NULL,
    @Unidad2 INT = NULL,
    @Cantidad2 INT = NULL,
    @CUSTOMERID VARCHAR(20) = NULL,
    @CURRENCY_TYPE VARCHAR(10) = NULL,
    @Categoria VARCHAR(50) = NULL,
    @HTSMX VARCHAR(50) = NULL,
    @HTSUSA VARCHAR(50) = NULL,
    @HAZMAT BIT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO NumPartes (
            description, numparte, numeroparteprov, USER_ADD, DATE_ADD,
            weightlbs, Activo, Cliente_ID, PrecioUnitario, Unidad1,
            Cantidad1, Unidad2, Cantidad2, CUSTOMERID, CURRENCY_TYPE,
            Categoria, HTSMX, HTSUSA, HAZMAT
        )
        VALUES (
            @description, @numparte, @numeroparteprov, @USER_ADD, ISNULL(@DATE_ADD, GETDATE()),
            @weightlbs, ISNULL(@Activo, 1), @Cliente_ID, @PrecioUnitario, @Unidad1,
            @Cantidad1, @Unidad2, @Cantidad2, @CUSTOMERID, @CURRENCY_TYPE,
            @Categoria, @HTSMX, @HTSUSA, ISNULL(@HAZMAT, 0)
        );

        SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Número de parte registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE NumPartes SET
            description = @description,
            numparte = @numparte,
            numeroparteprov = @numeroparteprov,
            USER_UPDATE = @USER_UPDATE,
            DATE_UPDATE = GETDATE(),
            weightlbs = @weightlbs,
            Activo = @Activo,
            Cliente_ID = @Cliente_ID,
            PrecioUnitario = @PrecioUnitario,
            Unidad1 = @Unidad1,
            Cantidad1 = @Cantidad1,
            Unidad2 = @Unidad2,
            Cantidad2 = @Cantidad2,
            CUSTOMERID = @CUSTOMERID,
            CURRENCY_TYPE = @CURRENCY_TYPE,
            Categoria = @Categoria,
            HTSMX = @HTSMX,
            HTSUSA = @HTSUSA,
            HAZMAT = @HAZMAT
        WHERE ID = @ID;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Número de parte actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM NumPartes
        WHERE ID = @ID;
        
        SELECT 1 AS Exito, 'Número de parte eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM NumPartes
        WHERE ID = @ID OR @ID IS NULL;
    END
    ELSE
    BEGIN
        SELECT 0 AS Exito, 'Acción no válida' AS Descripcion;
    END

    COMMIT TRANSACTION;
END TRY  
BEGIN CATCH  
    SELECT 0 AS Exito, ERROR_MESSAGE() AS Descripcion;
    ROLLBACK TRANSACTION;
END CATCH;   
END
GO

GRANT EXEC ON sp_NumPartes TO Public;
GO