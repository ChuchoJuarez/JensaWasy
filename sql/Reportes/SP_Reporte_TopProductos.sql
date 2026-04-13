-- =============================================
-- SP_Reporte_TopProductos
-- Productos con mayor movimiento (entradas/salidas)
-- =============================================
IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_Reporte_TopProductos' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_Reporte_TopProductos;
END
GO
CREATE PROCEDURE [dbo].[SP_Reporte_TopProductos]
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL,
    @BodegaId INT = NULL,
    @Top INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @FechaInicio IS NULL SET @FechaInicio = DATEADD(MONTH, -1, GETDATE())
    IF @FechaFin IS NULL SET @FechaFin = GETDATE()

    -- Entradas por producto
    SELECT TOP (@Top)
        I.no_parte as 'No Parte',
        I.descripcion as Descripcion,
           0 AS 'Total Salidas',
        SUM(I.cantidad) AS 'Total Entradas' ,        
        SUM(I.cantidad) AS 'Total Movimiento',
        'ENTRADA' AS 'Tipo Movimiento'
    FROM inventariovivo I
    WHERE I.DATE_ADD BETWEEN @FechaInicio AND @FechaFin
        AND (@BodegaId IS NULL OR I.bodega = @BodegaId)
    GROUP BY I.no_parte, I.descripcion
    
    UNION ALL
    
    -- Salidas por producto
    SELECT TOP (@Top)
        IDS.no_parte,
        IDS.descripcion,
        0 AS 'Total Entradas',
        SUM(IDS.Cantidad_Salida) AS 'Total Salidas',
        SUM(IDS.Cantidad_Salida) AS 'Total Movimiento',
        'SALIDA' AS 'Tipo Movimiento'
    FROM inventarioDesalida IDS
    WHERE IDS.DateAdd BETWEEN @FechaInicio AND @FechaFin
        AND (@BodegaId IS NULL OR IDS.Bodega = @BodegaId)
    GROUP BY IDS.no_parte, IDS.descripcion
    
    ORDER BY 'Total Movimiento' DESC
END
GO