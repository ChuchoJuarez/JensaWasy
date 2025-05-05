IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Sucursales' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Sucursales;
END
GO

CREATE PROCEDURE sp_Sucursales
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @ID INT = NULL,
    @sucursal VARCHAR(250) = NULL,
    @direccion VARCHAR(250) = NULL,
    @Sector VARCHAR(250) = NULL,
    @ciudad VARCHAR(100) = NULL,
    @Estado VARCHAR(100) = NULL,
    @pais VARCHAR(3) = NULL,
    @cp VARCHAR(15) = NULL,
    @telefono VARCHAR(20) = NULL,
    @fax VARCHAR(20) = NULL,
    @prefijor VARCHAR(5) = NULL,
    @sufijor VARCHAR(5) = NULL,
    @despachos INT = NULL,
    @prefijod VARCHAR(5) = NULL,
    @sufijod VARCHAR(5) = NULL,
    @USER_ADD INT = NULL,
    @DATE_ADD DATETIME = NULL,
    @USER_UPDATE INT = NULL,
    @DATE_UPDATE DATETIME = NULL,
    @prefijoC VARCHAR(5) = NULL,
    @OCs INT = NULL,
    @LogoSusursal TEXT = NULL,
    @ACTIVO BIT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Sucursales (
            sucursal, direccion, Sector, ciudad, Estado, pais, cp,
            telefono, fax, prefijor, sufijor, despachos, prefijod,
            sufijod, USER_ADD, DATE_ADD, prefijoC, OCs, LogoSusursal, ACTIVO
        )
        VALUES (
            @sucursal, @direccion, @Sector, @ciudad, @Estado, @pais, @cp,
            @telefono, @fax, @prefijor, @sufijor, @despachos, @prefijod,
            @sufijod, @USER_ADD, ISNULL(@DATE_ADD, GETDATE()), @prefijoC, @OCs, @LogoSusursal, ISNULL(@ACTIVO, 1)
        );

        SELECT @ID = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Sucursal registrada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Sucursales SET
            sucursal = @sucursal,
            direccion = @direccion,
            Sector = @Sector,
            ciudad = @ciudad,
            Estado = @Estado,
            pais = @pais,
            cp = @cp,
            telefono = @telefono,
            fax = @fax,
            prefijor = @prefijor,
            sufijor = @sufijor,
            despachos = @despachos,
            prefijod = @prefijod,
            sufijod = @sufijod,
            USER_UPDATE = @USER_UPDATE,
            DATE_UPDATE = GETDATE(),
            prefijoC = @prefijoC,
            OCs = @OCs,
            LogoSusursal = @LogoSusursal,
            ACTIVO = @ACTIVO
        WHERE ID = @ID;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@ID) + '-Sucursal actualizada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Sucursales
        WHERE ID = @ID;
        
        SELECT 1 AS Exito, 'Sucursal eliminada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Sucursales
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

GRANT EXEC ON sp_Sucursales TO Public;
GO