IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_cto_motivos' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_cto_motivos;
END
GO

CREATE PROCEDURE sp_cto_motivos
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @Descripcion VARCHAR(50) = NULL,
    @DeEntrada BIT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO cto_motivos (
            Descripcion, DeEntrada
        )
        VALUES (
            @Descripcion, ISNULL(@DeEntrada, 1)
        );

        SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Motivo registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE cto_motivos SET
            Descripcion = @Descripcion,
            DeEntrada = @DeEntrada
        WHERE ID = @ID;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Motivo actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM cto_motivos
        WHERE ID = @ID;
        
        SELECT 1 AS Exito, 'Motivo eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM cto_motivos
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

GRANT EXEC ON sp_cto_motivos TO Public;
GO