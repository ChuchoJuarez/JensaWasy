IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Cto_Tipo_FileCliente' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Cto_Tipo_FileCliente;
END
GO

CREATE PROCEDURE sp_Cto_Tipo_FileCliente
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @Descripcion VARCHAR(50) = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Cto_Tipo_FileCliente (
            Descripcion
        )
        VALUES (
            @Descripcion
        );

        SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Tipo de archivo de cliente registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Cto_Tipo_FileCliente SET
            Descripcion = @Descripcion
        WHERE ID = @ID;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Tipo de archivo de cliente actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Cto_Tipo_FileCliente
        WHERE ID = @ID;
        
        SELECT 1 AS Exito, 'Tipo de archivo de cliente eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Cto_Tipo_FileCliente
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

GRANT EXEC ON sp_Cto_Tipo_FileCliente TO Public;
GO