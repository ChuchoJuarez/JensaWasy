IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Racks' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Racks;
END
GO

CREATE PROCEDURE sp_Racks
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @descripcion VARCHAR(250) = NULL,
    @USER_ADD INT = NULL,
    @DATE_ADD DATETIME = NULL,
    @USER_UPDATE INT = NULL,
    @DATE_UPDATE DATETIME = NULL,
    @Activo BIT = NULL,
    @SeccionID INT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Racks (
            descripcion, USER_ADD, DATE_ADD, Activo, SeccionID
        )
        VALUES (
            @descripcion, @USER_ADD, ISNULL(@DATE_ADD, GETDATE()), ISNULL(@Activo, 1), @SeccionID
        );

        SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Rack registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Racks SET
            descripcion = @descripcion,
            USER_UPDATE = @USER_UPDATE,
            DATE_UPDATE = GETDATE(),
            Activo = @Activo,
            SeccionID = @SeccionID
        WHERE ID = @ID;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Rack actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Racks
        WHERE ID = @ID;
        
        SELECT 1 AS Exito, 'Rack eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Racks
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

GRANT EXEC ON sp_Racks TO Public;
GO