IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_cto_unidad' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_cto_unidad;
END
GO

CREATE PROCEDURE sp_cto_unidad
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @id INT = NULL,
    @descripcion VARCHAR(50) = NULL,
    @abrev VARCHAR(50) = NULL,
    @abreving VARCHAR(50) = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO cto_unidad (
            descripcion, abrev, abreving
        )
        VALUES (
            @descripcion, @abrev, @abreving
        );

        SELECT @id = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@id) + '-Unidad registrada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE cto_unidad SET
            descripcion = @descripcion,
            abrev = @abrev,
            abreving = @abreving
        WHERE id = @id;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@id) + '-Unidad actualizada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM cto_unidad
        WHERE id = @id;
        
        SELECT 1 AS Exito, 'Unidad eliminada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM cto_unidad
        WHERE id = @id OR @id IS NULL;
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

GRANT EXEC ON sp_cto_unidad TO Public;
GO