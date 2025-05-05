USE [JensaTrazabilidad]
GO

IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Cliente' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_Cliente;
END
GO

CREATE PROCEDURE sp_Cliente
(
    @Accion NVARCHAR(10), -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @Id BIGINT = NULL,
    @Clave VARCHAR(6) = NULL,
    @Nom VARCHAR(120) = NULL,
    @Dir VARCHAR(80) = NULL,
    @col VARCHAR(80) = NULL,
    @Cd VARCHAR(80) = NULL,
    @Pais NVARCHAR(3) = NULL,
    @Edo NVARCHAR(3) = NULL,
    @CP NVARCHAR(15) = NULL,
    @Tel NVARCHAR(15) = NULL,
    @Fax NVARCHAR(15) = NULL,
    @Email VARCHAR(80) = NULL,
    @RFC NVARCHAR(13) = NULL,
    @Fecha SMALLDATETIME = NULL,
    @cliCredito_limite FLOAT = NULL,
    @ctaNum NVARCHAR(14) = NULL,
    @Cancelado BIT = NULL,
    @OBS VARCHAR(MAX) = NULL,
    @CURP NVARCHAR(18) = NULL,
    @NUMINT VARCHAR(20) = NULL,
    @NUMEXT NVARCHAR(10) = NULL,
    @USER_ADD INT = NULL,
    @DATE_ADD SMALLDATETIME = NULL,
    @USER_UPDATE INT = NULL,
    @DATE_UPDATE SMALLDATETIME = NULL,
    @TerminoPago INT = NULL,
    @DiasLibres INT = NULL,
    @CostoCarton MONEY = NULL,
    @NotificaArribo BIT = NULL,
    @NotificaSurtido BIT = NULL,
    @NotificaCaga BIT = NULL,
    @ACTIVO BIT = NULL
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY  
    BEGIN TRANSACTION;

    IF @Accion = 'INSERT'
    BEGIN
        INSERT INTO Cliente (
            Clave, Nom, Dir, col, Cd, Pais, Edo, CP, Tel, Fax,
            Email, RFC, Fecha, cliCredito_limite, ctaNum, Cancelado,
            OBS, CURP, NUMINT, NUMEXT, USER_ADD, DATE_ADD,
            TerminoPago, DiasLibres, CostoCarton, NotificaArribo,
            NotificaSurtido, NotificaCaga, ACTIVO
        )
        VALUES (
            @Clave, @Nom, @Dir, @col, @Cd, @Pais, @Edo, @CP, @Tel, @Fax,
            @Email, @RFC, ISNULL(@Fecha, GETDATE()), @cliCredito_limite, @ctaNum, ISNULL(@Cancelado, 0),
            @OBS, @CURP, @NUMINT, @NUMEXT, @USER_ADD, ISNULL(@DATE_ADD, GETDATE()),
            @TerminoPago, @DiasLibres, @CostoCarton, @NotificaArribo,
            @NotificaSurtido, @NotificaCaga, ISNULL(@ACTIVO, 1)
        );

        SELECT @Id = SCOPE_IDENTITY();
        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Cliente registrado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Cliente SET
            Clave = @Clave,
            Nom = @Nom,
            Dir = @Dir,
            col = @col,
            Cd = @Cd,
            Pais = @Pais,
            Edo = @Edo,
            CP = @CP,
            Tel = @Tel,
            Fax = @Fax,
            Email = @Email,
            RFC = @RFC,
            Fecha = @Fecha,
            cliCredito_limite = @cliCredito_limite,
            ctaNum = @ctaNum,
            Cancelado = @Cancelado,
            OBS = @OBS,
            CURP = @CURP,
            NUMINT = @NUMINT,
            NUMEXT = @NUMEXT,
            USER_UPDATE = @USER_UPDATE,
            DATE_UPDATE = GETDATE(),
            TerminoPago = @TerminoPago,
            DiasLibres = @DiasLibres,
            CostoCarton = @CostoCarton,
            NotificaArribo = @NotificaArribo,
            NotificaSurtido = @NotificaSurtido,
            NotificaCaga = @NotificaCaga,
            ACTIVO = @ACTIVO
        WHERE Id = @Id;

        SELECT 1 AS Exito, CONVERT(VARCHAR(10),@Id) + '-Cliente actualizado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'DELETE'
    BEGIN
        DELETE FROM Cliente
        WHERE Id = @Id;
        
        SELECT 1 AS Exito, 'Cliente eliminado exitosamente' AS Descripcion;
    END
    ELSE IF @Accion = 'SELECT'
    BEGIN
        SELECT *
        FROM Cliente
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

GRANT EXEC ON sp_Cliente TO Public;
GO