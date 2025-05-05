IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Llegadas_bodega_patio' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Llegadas_bodega_patio;
END
GO

CREATE PROCEDURE sp_Llegadas_bodega_patio
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @Id INT = NULL,
    @Bodega_Id INT = NULL,
    @Patio_Id INT = NULL,
    @FechaReg SMALLDATETIME = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Llegadas_bodega_patio (
            Bodega_Id, Patio_Id, FechaReg
        )
        VALUES (
            @Bodega_Id, @Patio_Id, ISNULL(@FechaReg, GETDATE())
        );

        SELECT @Id = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Llegada bodega-patio registrada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Llegadas_bodega_patio SET
            Bodega_Id = @Bodega_Id,
            Patio_Id = @Patio_Id,
            FechaReg = @FechaReg
        WHERE Id = @Id;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Llegada bodega-patio actualizada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Llegadas_bodega_patio
        WHERE Id = @Id;
        
        SELECT 1 AS Exito, 'Llegada bodega-patio eliminada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Llegadas_bodega_patio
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

GRANT EXEC ON sp_Llegadas_bodega_patio TO Public;
GO