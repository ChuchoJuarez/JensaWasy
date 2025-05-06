IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Fleteras' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Fleteras;
END
GO

CREATE PROCEDURE sp_Fleteras
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @fleClave INT = NULL,
    @fleNombre NVARCHAR(50) = NULL,
    @flePais NVARCHAR(15) = NULL,
    @fleDireccion NVARCHAR(50) = NULL,
    @fleCiudad NVARCHAR(20) = NULL,
    @fleEstado NVARCHAR(3) = NULL,
    @fleCPostal NVARCHAR(10) = NULL,
    @fleTelefono NVARCHAR(15) = NULL,
    @fleFax NVARCHAR(15) = NULL,
    @fleContacto NVARCHAR(30) = NULL,
    @fleemail NVARCHAR(30) = NULL,
    @OBS VARCHAR(MAX) = NULL,
    @CLAVE_PAIS NVARCHAR(3) = NULL,
    @IDENTIFICADOR NVARCHAR(17) = NULL,
    @ISR NVARCHAR(13) = NULL,
    @PARA_ARTEVA BIT = NULL,
    @CLAVE_ARTEVA NVARCHAR(10) = NULL,
    @ULTIMA_MOD SMALLDATETIME = NULL,
    @PROVEEDOR8 NVARCHAR(10) = NULL,
    @USUARIO_ID INT = NULL,
    @FLE_DOW VARCHAR(10) = NULL,
    @SCAC VARCHAR(4) = NULL,
    @scac_code VARCHAR(4) = NULL,
    @ISPAQUETERIA BIT = NULL,
    @MASCORREOS NVARCHAR(250) = NULL,
    @FLENUM VARCHAR(10) = NULL,
    @CANCELADO BIT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Fleteras (
            fleNombre, flePais, fleDireccion, fleCiudad, fleEstado,
            fleCPostal, fleTelefono, fleFax, fleContacto, fleemail,
            OBS, CLAVE_PAIS, IDENTIFICADOR, ISR, PARA_ARTEVA,
            CLAVE_ARTEVA, ULTIMA_MOD, PROVEEDOR8, USUARIO_ID,
            FLE_DOW, SCAC, scac_code, ISPAQUETERIA, MASCORREOS,
            FLENUM, CANCELADO
        )
        VALUES (
            @fleNombre, @flePais, @fleDireccion, @fleCiudad, @fleEstado,
            @fleCPostal, @fleTelefono, @fleFax, @fleContacto, @fleemail,
            @OBS, @CLAVE_PAIS, @IDENTIFICADOR, @ISR, ISNULL(@PARA_ARTEVA, 0),
            @CLAVE_ARTEVA, ISNULL(@ULTIMA_MOD, GETDATE()), @PROVEEDOR8, @USUARIO_ID,
            @FLE_DOW, @SCAC, @scac_code, @ISPAQUETERIA, @MASCORREOS,
            @FLENUM, ISNULL(@CANCELADO, 0)
        );

        SELECT @fleClave = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@fleClave) + '-Fletera registrada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Fleteras SET
            fleNombre = @fleNombre,
            flePais = @flePais,
            fleDireccion = @fleDireccion,
            fleCiudad = @fleCiudad,
            fleEstado = @fleEstado,
            fleCPostal = @fleCPostal,
            fleTelefono = @fleTelefono,
            fleFax = @fleFax,
            fleContacto = @fleContacto,
            fleemail = @fleemail,
            OBS = @OBS,
            CLAVE_PAIS = @CLAVE_PAIS,
            IDENTIFICADOR = @IDENTIFICADOR,
            ISR = @ISR,
            PARA_ARTEVA = @PARA_ARTEVA,
            CLAVE_ARTEVA = @CLAVE_ARTEVA,
            ULTIMA_MOD = GETDATE(),
            PROVEEDOR8 = @PROVEEDOR8,
            USUARIO_ID = @USUARIO_ID,
            FLE_DOW = @FLE_DOW,
            SCAC = @SCAC,
            scac_code = @scac_code,
            ISPAQUETERIA = @ISPAQUETERIA,
            MASCORREOS = @MASCORREOS,
            FLENUM = @FLENUM,
            CANCELADO = @CANCELADO
        WHERE fleClave = @fleClave;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@fleClave) + '-Fletera actualizada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Fleteras
        WHERE fleClave = @fleClave;
        
        SELECT 1 AS Exito, 'Fletera eliminada exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Fleteras
        WHERE fleClave = @fleClave OR @fleClave IS NULL;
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

GRANT EXEC ON sp_Fleteras TO Public;
GO