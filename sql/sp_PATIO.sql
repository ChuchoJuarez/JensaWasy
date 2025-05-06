IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_PATIO' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_PATIO;
END
GO

CREATE PROCEDURE sp_PATIO
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @id BIGINT = NULL,
    @nombre VARCHAR(50) = NULL,
    @direccion VARCHAR(200) = NULL,
    @capacidad INT = NULL,
    @responsable VARCHAR(150) = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO PATIO (
            nombre, direccion, capacidad, responsable
        )
        VALUES (
            @nombre, @direccion, @capacidad, @responsable
        );

        SELECT @id = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@id) + '-Patio registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE PATIO SET
            direccion = @direccion,
            capacidad = @capacidad,
            responsable = @responsable
        WHERE id = @id;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@id) + '-Patio actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM PATIO
        WHERE id = @id;
        
        SELECT 1 AS Exito, 'Patio eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM PATIO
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

GRANT EXEC ON sp_PATIO TO Public;
GO