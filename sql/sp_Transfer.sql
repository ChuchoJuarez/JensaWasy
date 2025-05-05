IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Transfer' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Transfer;
END
GO

CREATE PROCEDURE sp_Transfer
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
    @OBS VARCHAR(MAX) = NULL,
    @RFC NVARCHAR(13) = NULL,
    @CURP NVARCHAR(18) = NULL,
    @CLAVE_PAIS NVARCHAR(3) = NULL,
    @IDENTIFICADOR NVARCHAR(17) = NULL,
    @ULTIMA_MOD SMALLDATETIME = NULL,
    @USUARIO_ID INT = NULL,
    @CAAT CHAR(5) = NULL,
    @SCAC CHAR(9) = NULL,
    @FLEREMAUT BIT = NULL,
    @SCAC_CODE VARCHAR(9) = NULL,
    @TRANUM VARCHAR(10) = NULL,
    @ACTIVO BIT = NULL,
    @CTPAT BIT = NULL,
    @Date_ADD SMALLDATETIME = NULL,
    @User_ADD INT = NULL,
    @CTPATCODE VARCHAR(50) = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Transfer (
            tranombre, tradireccion, traciudad, traEstado, traCP,
            tratelefono, trafax, tracontacto, traemail, OBS, RFC,
            CURP, CLAVE_PAIS, IDENTIFICADOR, ULTIMA_MOD, USUARIO_ID,
            CAAT, SCAC, FLEREMAUT, SCAC_CODE, TRANUM, ACTIVO,
            CTPAT, Date_ADD, User_ADD, CTPATCODE
        )
        VALUES (
            @tranombre, @tradireccion, @traciudad, @traEstado, @traCP,
            @tratelefono, @trafax, @tracontacto, @traemail, @OBS, @RFC,
            @CURP, @CLAVE_PAIS, @IDENTIFICADOR, ISNULL(@ULTIMA_MOD, GETDATE()), @USUARIO_ID,
            @CAAT, @SCAC, @FLEREMAUT, @SCAC_CODE, @TRANUM, ISNULL(@ACTIVO, 1),
            ISNULL(@CTPAT, 0), ISNULL(@Date_ADD, GETDATE()), ISNULL(@User_ADD, 1), @CTPATCODE
        );

        SELECT @traClave = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@traClave) + '-Transfer register sucessfully' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Transfer SET
            tranombre = @tranombre,
            tradireccion = @tradireccion,
            traciudad = @traciudad,
            traEstado = @traEstado,
            traCP = @traCP,
            tratelefono = @tratelefono,
            trafax = @trafax,
            tracontacto = @tracontacto,
            traemail = @traemail,
            OBS = @OBS,
            RFC = @RFC,
            CURP = @CURP,
            CLAVE_PAIS = @CLAVE_PAIS,
            IDENTIFICADOR = @IDENTIFICADOR,
            ULTIMA_MOD = GETDATE(),
            USUARIO_ID = @USUARIO_ID,
            CAAT = @CAAT,
            SCAC = @SCAC,
            FLEREMAUT = @FLEREMAUT,
            SCAC_CODE = @SCAC_CODE,
            TRANUM = @TRANUM,
            ACTIVO = @ACTIVO,
            CTPAT = @CTPAT,
            CTPATCODE = @CTPATCODE
        WHERE traClave = @traClave;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@traClave) + '-Transfer updated sucessfully' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Transfer
        WHERE traClave = @traClave;
        
        SELECT 1 AS Exito, 'Transfer deleted sucessfully' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Transfer
        WHERE traClave = @traClave OR @traClave IS NULL;
    END
    ELSE
    BEGIN
        SELECT 0 AS Exito, 'Not Valid Actions!' AS Descripcion;
    END

    COMMIT TRANSACTION;
END TRY  
BEGIN CATCH  
    SELECT 0 AS Exito, ERROR_MESSAGE() AS Descripcion;
    ROLLBACK TRANSACTION;
END CATCH;   
END
GO

GRANT EXEC ON sp_Transfer TO Public;
GO