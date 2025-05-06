IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Oficinas' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Oficinas;
END
GO

CREATE PROCEDURE sp_Oficinas
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @Nombre VARCHAR(50) = NULL,
    @Direccion VARCHAR(150) = NULL,
    @Numero VARCHAR(10) = NULL,
    @CP VARCHAR(13) = NULL,
    @Colonia VARCHAR(50) = NULL,
    @Cd INT = NULL,
    @Telefono VARCHAR(50) = NULL,
    @Fax VARCHAR(50) = NULL,
    @Representante VARCHAR(50) = NULL,
    @Fecha_reg DATETIME = NULL,
    @User_reg INT = NULL,
    @fecha_Up DATETIME = NULL,
    @User_Up NCHAR(10) = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Oficinas (
            Nombre, Direccion, Numero, CP, Colonia, Cd,
            Telefono, Fax, Representante, Fecha_reg, User_reg
        )
        VALUES (
            @Nombre, @Direccion, @Numero, @CP, @Colonia, @Cd,
            @Telefono, @Fax, @Representante, ISNULL(@Fecha_reg, GETDATE()), @User_reg
        );

        SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Oficina registrada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Oficinas SET
            Nombre = @Nombre,
            Direccion = @Direccion,
            Numero = @Numero,
            CP = @CP,
            Colonia = @Colonia,
            Cd = @Cd,
            Telefono = @Telefono,
            Fax = @Fax,
            Representante = @Representante,
            fecha_Up = GETDATE(),
            User_Up = @User_Up
        WHERE ID = @ID;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Oficina actualizada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Oficinas
        WHERE ID = @ID;
        
        SELECT 1 AS Exito, 'Oficina eliminada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Oficinas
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

GRANT EXEC ON sp_Oficinas TO Public;
GO