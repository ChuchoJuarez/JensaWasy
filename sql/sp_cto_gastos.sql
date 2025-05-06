IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_cto_gastos' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_cto_gastos;
END
GO

CREATE PROCEDURE sp_cto_gastos
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @Id INT = NULL,
    @Descrpcion VARCHAR(50) = NULL,
    @Codigo VARCHAR(5) = NULL,
    @User_ADD INT = NULL,
    @Date_ADD SMALLDATETIME = NULL,
    @User_Update INT = NULL,
    @Date_Update SMALLDATETIME = NULL,
    @Costo MONEY = NULL,
    @RbType VARCHAR(75) = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO cto_gastos (
            Descrpcion, Codigo, User_ADD, Date_ADD, Costo, RbType
        )
        VALUES (
            @Descrpcion, @Codigo, @User_ADD, ISNULL(@Date_ADD, GETDATE()), @Costo, @RbType
        );

        SELECT @Id = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Gasto registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE cto_gastos SET
            Descrpcion = @Descrpcion,
            Codigo = @Codigo,
            User_Update = @User_Update,
            Date_Update = GETDATE(),
            Costo = @Costo,
            RbType = @RbType
        WHERE Id = @Id;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Gasto actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM cto_gastos
        WHERE Id = @Id;
        
        SELECT 1 AS Exito, 'Gasto eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM cto_gastos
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

GRANT EXEC ON sp_cto_gastos TO Public;
GO