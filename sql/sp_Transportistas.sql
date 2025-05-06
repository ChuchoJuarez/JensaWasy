IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Transportistas' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Transportistas;
END
GO

CREATE PROCEDURE sp_Transportistas
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @traClave INT = NULL,
    @tranombre NVARCHAR(120) = NULL,
    @tradireccion VARCHAR(150) = NULL,
    @traciudad NVARCHAR(35) = NULL,
    @traEstado NVARCHAR(3) = NULL,
    @traCP NVARCHAR(10) = NULL,
    @tratelefono NVARCHAR(14) = NULL,
    @trafax NVARCHAR(14) = NULL,
    @tracontacto NVARCHAR(35) = NULL,
    @traemail NVARCHAR(30) = NULL,
    @RFC NVARCHAR(13) = NULL,
    @CURP NVARCHAR(18) = NULL,
    @LINTERNET NCHAR(20) = NULL,
    @PINTERNET NCHAR(20) = NULL,
    @TRADIALIMITE INT = NULL,
    @TRATRANSFER BIT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Transportistas (
            tranombre, tradireccion, traciudad, traEstado, traCP,
            tratelefono, trafax, tracontacto, traemail, RFC, CURP,
            LINTERNET, PINTERNET, TRADIALIMITE, TRATRANSFER
        )
        VALUES (
            @tranombre, @tradireccion, @traciudad, @traEstado, @traCP,
            @tratelefono, @trafax, @tracontacto, @traemail, @RFC, @CURP,
            @LINTERNET, @PINTERNET, @TRADIALIMITE, @TRATRANSFER
        );

        SELECT @traClave = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@traClave) + '-Transportista registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Transportistas SET
            tranombre = @tranombre,
            tradireccion = @tradireccion,
            traciudad = @traciudad,
            traEstado = @traEstado,
            traCP = @traCP,
            tratelefono = @tratelefono,
            trafax = @trafax,
            tracontacto = @tracontacto,
            traemail = @traemail,
            RFC = @RFC,
            CURP = @CURP,
            LINTERNET = @LINTERNET,
            PINTERNET = @PINTERNET,
            TRADIALIMITE = @TRADIALIMITE,
            TRATRANSFER = @TRATRANSFER
        WHERE traClave = @traClave;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@traClave) + '-Transportista actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Transportistas
        WHERE traClave = @traClave;
        
        SELECT 1 AS Exito, 'Transportista eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Transportistas
        WHERE traClave = @traClave OR @traClave IS NULL;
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

GRANT EXEC ON sp_Transportistas TO Public;
GO