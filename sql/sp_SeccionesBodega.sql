IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_SeccionesBodega' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_SeccionesBodega;
END
GO

CREATE PROCEDURE sp_SeccionesBodega
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @descripcion VARCHAR(250) = NULL,
    @USER_ADD INT = NULL,
    @DATE_ADD DATETIME = NULL,
    @USER_UPDATE INT = NULL,
    @DATE_UPDATE DATETIME = NULL,
    @Activo BIT = NULL,
    @BodegaID INT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO SeccionesBodega (
            descripcion, USER_ADD, DATE_ADD, Activo, BodegaID
        )
        VALUES (
            @descripcion, @USER_ADD, ISNULL(@DATE_ADD, GETDATE()), ISNULL(@Activo, 1), @BodegaID
        );

        SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Sección de bodega registrada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE SeccionesBodega SET
            descripcion = @descripcion,
            USER_UPDATE = @USER_UPDATE,
            DATE_UPDATE = GETDATE(),
            Activo = @Activo,
            BodegaID = @BodegaID
        WHERE ID = @ID;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Sección de bodega actualizada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM SeccionesBodega
        WHERE ID = @ID;
        
        SELECT 1 AS Exito, 'Sección de bodega eliminada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM SeccionesBodega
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

GRANT EXEC ON sp_SeccionesBodega TO Public;
GO