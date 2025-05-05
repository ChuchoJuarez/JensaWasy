IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Patio_anden' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Patio_anden;
END
GO

CREATE PROCEDURE sp_Patio_anden
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @PatioID INT = NULL,
    @Anden VARCHAR(50) = NULL,
    @Ocupado BIT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Patio_anden (
            PatioID, Anden, Ocupado
        )
        VALUES (
            @PatioID, @Anden, ISNULL(@Ocupado, 0)
        );

        SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Andén registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Patio_anden SET
            PatioID = @PatioID,
            Anden = @Anden,
            Ocupado = @Ocupado
        WHERE ID = @ID;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Andén actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Patio_anden
        WHERE ID = @ID;
        
        SELECT 1 AS Exito, 'Andén eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Patio_anden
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

GRANT EXEC ON sp_Patio_anden TO Public;
GO