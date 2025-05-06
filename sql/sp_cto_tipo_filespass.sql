IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_cto_tipo_filespass' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_cto_tipo_filespass;
END
GO

CREATE PROCEDURE sp_cto_tipo_filespass
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @Id INT = NULL,
    @Descripcion VARCHAR(50) = NULL,
    @Activo BIT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO cto_tipo_filespass (
            Descripcion, Activo
        )
        VALUES (
            @Descripcion, ISNULL(@Activo, 1)
        );

        SELECT @Id = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Tipo de archivo SPASS registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE cto_tipo_filespass SET
            Descripcion = @Descripcion,
            Activo = @Activo
        WHERE Id = @Id;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Tipo de archivo SPASS actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM cto_tipo_filespass
        WHERE Id = @Id;
        
        SELECT 1 AS Exito, 'Tipo de archivo SPASS eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM cto_tipo_filespass
        WHERE Id = @Id OR @Id IS NULL;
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

GRANT EXEC ON sp_cto_tipo_filespass TO Public;
GO