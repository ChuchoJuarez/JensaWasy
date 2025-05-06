IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_CONTENEDORES' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_CONTENEDORES;
END
GO

CREATE PROCEDURE sp_CONTENEDORES
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @clave INT = NULL,
    @desc_cont VARCHAR(100) = NULL,
    @DETALLE VARCHAR(250) = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO CONTENEDORES (
            desc_cont, DETALLE
        )
        VALUES (
            @desc_cont, @DETALLE
        );

        SELECT @clave = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@clave) + '-Contenedor registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE CONTENEDORES SET
            desc_cont = @desc_cont,
            DETALLE = @DETALLE
        WHERE clave = @clave;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@clave) + '-Contenedor actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM CONTENEDORES
        WHERE clave = @clave;
        
        SELECT 1 AS Exito, 'Contenedor eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM CONTENEDORES
        WHERE clave = @clave OR @clave IS NULL;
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

GRANT EXEC ON sp_CONTENEDORES TO Public;
GO