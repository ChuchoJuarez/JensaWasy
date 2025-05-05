IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_TipoTarifas' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_TipoTarifas;
END
GO

CREATE PROCEDURE sp_TipoTarifas
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @Id INT = NULL,
    @Nombre VARCHAR(50) = NULL,
    @Descripcion VARCHAR(75) = NULL,
    @Clave VARCHAR(5) = NULL,
    @User_ADD INT = NULL,
    @Date_add SMALLDATETIME = NULL,
    @User_Update INT = NULL,
    @Date_Update SMALLDATETIME = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO TipoTarifas (
            Nombre, Descripcion, Clave, User_ADD, Date_add
        )
        VALUES (
            @Nombre, @Descripcion, @Clave, @User_ADD, ISNULL(@Date_add, GETDATE())
        );

        SELECT @Id = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Tipo de tarifa registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE TipoTarifas SET
            Nombre = @Nombre,
            Descripcion = @Descripcion,
            Clave = @Clave,
            User_Update = @User_Update,
            Date_Update = GETDATE()
        WHERE Id = @Id;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Tipo de tarifa actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM TipoTarifas
        WHERE Id = @Id;
        
        SELECT 1 AS Exito, 'Tipo de tarifa eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM TipoTarifas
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

GRANT EXEC ON sp_TipoTarifas TO Public;
GO