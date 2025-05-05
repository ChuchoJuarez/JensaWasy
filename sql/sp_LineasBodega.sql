IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_LineasBodega' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_LineasBodega;
END
GO

CREATE PROCEDURE sp_LineasBodega
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @Id INT = NULL,
    @Nombre VARCHAR(85) = NULL,
    @Direccion VARCHAR(85) = NULL,
    @Cp VARCHAR(18) = NULL,
    @Ciudad VARCHAR(15) = NULL,
    @Contacto VARCHAR(50) = NULL,
    @Telefono VARCHAR(25) = NULL,
    @Email VARCHAR(35) = NULL,
    @Fecha_reg SMALLDATETIME = NULL,
    @UserInsert INT = NULL,
    @Fecha_Up SMALLDATETIME = NULL,
    @UserUP INT = NULL,
    @Edo VARCHAR(15) = NULL,
    @Pais VARCHAR(15) = NULL,
    @Activo BIT = NULL,
    @SCAC VARCHAR(10) = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO LineasBodega (
            Nombre, Direccion, Cp, Ciudad, Contacto,
            Telefono, Email, Fecha_reg, UserInsert,
            Edo, Pais, Activo, SCAC
        )
        VALUES (
            @Nombre, @Direccion, @Cp, @Ciudad, @Contacto,
            @Telefono, @Email, ISNULL(@Fecha_reg, GETDATE()), @UserInsert,
            @Edo, @Pais, @Activo, @SCAC
        );

        SELECT @Id = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Línea de bodega registrada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE LineasBodega SET
            Nombre = @Nombre,
            Direccion = @Direccion,
            Cp = @Cp,
            Ciudad = @Ciudad,
            Contacto = @Contacto,
            Telefono = @Telefono,
            Email = @Email,
            Fecha_Up = GETDATE(),
            UserUP = @UserUP,
            Edo = @Edo,
            Pais = @Pais,
            Activo = @Activo,
            SCAC = @SCAC
        WHERE Id = @Id;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Línea de bodega actualizada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM LineasBodega
        WHERE Id = @Id;
        
        SELECT 1 AS Exito, 'Línea de bodega eliminada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM LineasBodega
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

GRANT EXEC ON sp_LineasBodega TO Public;
GO