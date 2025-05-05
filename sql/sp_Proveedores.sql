IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Proveedores' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Proveedores;
END
GO

CREATE PROCEDURE sp_Proveedores
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @Proveedor_id NUMERIC(10, 0) = NULL,
    @proDir VARCHAR(80) = NULL,
    @proContacto VARCHAR(50) = NULL,
    @proTel NVARCHAR(15) = NULL,
    @proEmail VARCHAR(30) = NULL,
    @proNom VARCHAR(120) = NULL,
    @proCd VARCHAR(250) = NULL,
    @proEdo VARCHAR(250) = NULL,
    @ALERTA_ENTRADA BIT = NULL,
    @ALERTA_SALIDA BIT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Proveedores (
            proDir, proContacto, proTel, proEmail, proNom,
            proCd, proEdo, ALERTA_ENTRADA, ALERTA_SALIDA
        )
        VALUES (
            @proDir, @proContacto, @proTel, @proEmail, @proNom,
            @proCd, @proEdo, @ALERTA_ENTRADA, @ALERTA_SALIDA
        );

        SELECT @Proveedor_id = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Proveedor_id) + '-Proveedor registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Proveedores SET
            proDir = @proDir,
            proContacto = @proContacto,
            proTel = @proTel,
            proEmail = @proEmail,
            proNom = @proNom,
            proCd = @proCd,
            proEdo = @proEdo,
            ALERTA_ENTRADA = @ALERTA_ENTRADA,
            ALERTA_SALIDA = @ALERTA_SALIDA
        WHERE Proveedor_id = @Proveedor_id;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Proveedor_id) + '-Proveedor actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Proveedores
        WHERE Proveedor_id = @Proveedor_id;
        
        SELECT 1 AS Exito, 'Proveedor eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Proveedores
        WHERE Proveedor_id = @Proveedor_id OR @Proveedor_id IS NULL;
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

GRANT EXEC ON sp_Proveedores TO Public;
GO