-- =============================================
-- SP_Dashboard_IndicadoresPrincipales
-- Muestra los KPI principales para el dashboard
-- =============================================
IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_Dashboard_IndicadoresPrincipales' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_Dashboard_IndicadoresPrincipales;
END
GO
CREATE PROCEDURE [dbo].[SP_Dashboard_IndicadoresPrincipales]
    @BodegaId INT = NULL,
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Si no se especifican fechas, tomar el mes actual
    IF @FechaInicio IS NULL SET @FechaInicio = DATEADD(MONTH, -1, GETDATE())
    IF @FechaFin IS NULL SET @FechaFin = GETDATE()

    SELECT 
        -- Entradas del período
        (SELECT COUNT(*) FROM Entrada 
         WHERE (@BodegaId IS NULL OR bodegaId = @BodegaId)
         AND DATE_ADD BETWEEN @FechaInicio AND @FechaFin) AS 'Total Entradas',
        
        -- Salidas del período
        (SELECT COUNT(*) FROM Salidas 
         WHERE (@BodegaId IS NULL OR bodega = @BodegaId)
         AND DATE_ADD BETWEEN @FechaInicio AND @FechaFin
         AND cancelado = 0) AS 'Total Salidas',
        
        -- Órdenes de carga activas
        (SELECT COUNT(*) FROM OrdenesDeCarga 
         WHERE (@BodegaId IS NULL OR Bodega = @BodegaId)
         AND Activa = 1 AND Cancelada = 0) AS 'Ordenes Carga Activas',
        
        -- Llegadas pendientes en patio
        (SELECT COUNT(*) FROM Llegadas_registro 
         WHERE (@BodegaId IS NULL OR Bodega_Id = @BodegaId)
         AND Descargada = 0 AND Salio = 0) AS 'Llegadas Pendientes',
        
        -- Facturas por cobrar
        (SELECT COUNT(*) FROM Invoice_ws 
         WHERE Pagada = 0 AND Cancelada = 0) AS 'Facturas Pendientes',
        
        -- Inventario actual (suma de cantidades)
        (SELECT ISNULL(SUM(cantidad_disponible), 0) FROM inventariovivo 
         WHERE (@BodegaId IS NULL OR bodega = @BodegaId)
         AND STATUS = 'ACTIVO') AS 'Inventario Total',
        
        -- Tarimas en inventario
        (SELECT COUNT(DISTINCT no_pallet) FROM inventariovivo 
         WHERE (@BodegaId IS NULL OR bodega = @BodegaId)
         AND STATUS = 'ACTIVO' AND no_pallet IS NOT NULL) AS 'Total Tarimas'
END
GO