IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spUI_CancelaOC' AND type = 'P')
BEGIN
    DROP PROCEDURE spUI_CancelaOC;
END
GO

CREATE PROCEDURE spUI_CancelaOC
(
   @OCID INT = 0,
   @Opcion Int = 0,
   @UserId Int = 0
)
WITH ENCRYPTION
AS
BEGIN
    IF @Opcion = 0
    BEGIN
        UPDATE OrdenesDeCarga 
        SET CANCELADA = 1, 
            FECHA_CANCELA = GETDATE(), 
            USER_CANCELA = @UserId, 
            Activa = 0 
        WHERE ID = @OCID;
    END
    ELSE
    BEGIN 
        DECLARE @Pallet varchar(30);
        DECLARE @FolioSalida varchar(20);

        WHILE (SELECT COUNT(*) FROM Pallets WHERE Orden_carga = @OCID) > 0
        BEGIN
            SELECT TOP 1 @Pallet = no_pallet 
            FROM Pallets 
            WHERE Orden_carga = @OCID;

            SET @FolioSalida = (SELECT no_controls FROM inventarioDesalida WHERE no_pallet = @Pallet);

            WHILE (SELECT COUNT(*) FROM inventarioDesalida WHERE no_pallet = @Pallet) > 0
            BEGIN
                DECLARE @Cantidad float;
                DECLARE @Restante float;
                DECLARE @CantidadNueva float;
                DECLARE @NoParte varchar(50);
                DECLARE @ControlE varchar(20);

                SELECT TOP 1 
                    @Cantidad = Cantidad_Salida, 
                    @NoParte = no_parte, 
                    @ControlE = no_controle 
                FROM inventarioDesalida 
                WHERE no_pallet = @Pallet;

                SET @Restante = (SELECT cantidad_disponible FROM inventariovivo WHERE no_parte = @NoParte AND no_control = @ControlE);
                SET @CantidadNueva = @Cantidad + @Restante;

                UPDATE inventariovivo 
                SET cantidad_disponible = @CantidadNueva 
                WHERE no_parte = @NoParte AND no_control = @ControlE;

                DELETE FROM inventarioDesalida 
                WHERE no_pallet = @Pallet AND no_parte = @NoParte AND Cantidad_Salida = @Cantidad;
            END;

            UPDATE Salidas 
            SET cancelado = 1, 
                user_cancel = @UserId, 
                DATE_UPDATE = GETDATE(), 
                Oc = NULL 
            WHERE no_control = @FolioSalida;

            DELETE FROM Pallets 
            WHERE no_pallet = @Pallet;
        END;

        UPDATE OrdenesDeCarga 
        SET CANCELADA = 1, 
            Activa = 0, 
            Fecha_Cierre = GETDATE(), 
            FECHA_CANCELA = GETDATE(), 
            USER_CANCELA = @UserId 
        WHERE ID = @OCID;
    END;
END;
GO

GRANT EXEC ON spUI_CancelaOC TO Public;
GO