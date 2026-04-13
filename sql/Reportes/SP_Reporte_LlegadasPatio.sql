-- =============================================
-- SP_Reporte_LlegadasPatio
-- Reporte de llegadas y gestión de patio
-- =============================================
IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_Reporte_LlegadasPatio' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_Reporte_LlegadasPatio;
END
GO
CREATE PROCEDURE [dbo].[SP_Reporte_LlegadasPatio]
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL,
    @BodegaId INT = NULL,
    @PatioId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @FechaInicio IS NULL SET @FechaInicio = DATEADD(DAY, -7, GETDATE())
    IF @FechaFin IS NULL SET @FechaFin = GETDATE()

    SELECT 
        LR.Id,
         C.Nom AS Cliente,
        B.NOMBRE AS Bodega,
        P.nombre AS Patio,
        L.nombre AS Linea,
        LR.NumOperacion as 'Gate Pass',
        LR.NumVehiculo as 'Caja',
        LR.TipoVehiculo as 'Tipo',
        LR.Nombre_Chofer as 'Operador',
        LR.Telefono_Chofer as 'Telefono',
        LR.Licencia_chofer as Licencia,
        LR.PlacasTrck as 'Placas Camion',
        LR.PlacasCaja as 'Placas Caja',
        LR.Pallets as 'Pallets',
        LR.Dock as 'Puerta',
        case isnull(LR.EsDirecto,0) when 0  then '' else '<span class="fas fa-biohazard text-danger"></span>' end as Directo,
        LR.Vacia,
        LR.Sello,
        LR.Descargada,
        LR.FechaReg as 'Fecha Reg',
        LR.FechaInicioCarga as 'Fecha Inicio Carga',
        LR.FechaFinCarga as 'Fecha Fin Carga',
        LR.Fecha_salida as 'Fecha Salida',
        LR.Salio,       
        E.Descripcion AS Estatus,
        Pri.Descripcion AS Prioridad,        
        U.Nombre AS 'Usuario Asigno'
    FROM Llegadas_registro LR
    INNER JOIN BODEGAS B ON LR.Bodega_Id = B.ID
    LEFT JOIN Cliente C ON LR.Cliente = C.Id
    LEFT JOIN PATIO P ON LR.PatioId = P.id
    LEFT JOIN Llegadas_cat_estatus E ON LR.Estatus_Id = E.Id
    LEFT JOIN Llegadas_cat_prioridad Pri ON LR.PrioridadID = Pri.Id
    LEFT JOIN LineasBodega L ON LR.Linea = L.Id
    LEFT JOIN Usuarios_General U ON LR.Asigno = U.ID
    WHERE LR.FechaReg BETWEEN @FechaInicio AND @FechaFin
        AND (@BodegaId IS NULL OR LR.Bodega_Id = @BodegaId)
        AND (@PatioId IS NULL OR LR.PatioId = @PatioId)
    ORDER BY LR.FechaReg DESC
END
GO