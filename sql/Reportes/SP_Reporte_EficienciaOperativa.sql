-- =============================================
-- SP_Reporte_EficienciaOperativa
-- Tiempos de proceso y eficiencia
-- =============================================
IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_Reporte_EficienciaOperativa' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_Reporte_EficienciaOperativa;
END
GO
CREATE PROCEDURE [dbo].[SP_Reporte_EficienciaOperativa]
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL,
    @BodegaId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @FechaInicio IS NULL SET @FechaInicio = DATEADD(MONTH, -1, GETDATE())
    IF @FechaFin IS NULL SET @FechaFin = GETDATE()

    SELECT 
        -- Tiempo promedio de descarga de llegadas
        AVG(DATEDIFF(MINUTE, Lr.Inicia_descargo, Lr.Fecha_descargo)) AS 'Tiempo Promedio Descarga Min',
        
        -- Tiempo promedio de carga en salidas
        AVG(DATEDIFF(MINUTE, S.DATE_ADD, S.departure_date)) AS 'Tiempo Promedio Preparacion Min',
        
        -- Porcentaje de entregas completadas a tiempo
        (CAST(SUM(CASE WHEN LR.Fecha_salida <= DATEADD(DAY, 1, Lr.FechaReg) THEN 1 ELSE 0 END) AS FLOAT) / 
         NULLIF(COUNT(*), 0) * 100) AS 'Porcentaje Cumplimiento',
        
        -- Eficiencia de uso de patio
        AVG(CASE WHEN Salio = 1 THEN DATEDIFF(HOUR, FechaReg, LR.FechaReg) ELSE NULL END) AS 'Tiempo Promedio Patio Horas',
        
        -- Total operaciones
        COUNT(DISTINCT E.ID) AS 'Total Entradas',
        COUNT(DISTINCT S.ID) AS 'Total Salidas',
        COUNT(DISTINCT LR.ID) AS 'Total Llegadas Patio',
        
        -- Eficiencia de personal (operaciones por usuario)
        (COUNT(DISTINCT E.ID) + COUNT(DISTINCT S.ID)) / 
        NULLIF((SELECT COUNT(DISTINCT USER_ADD) FROM Entrada WHERE DATE_ADD BETWEEN @FechaInicio AND @FechaFin), 0) AS 'Operaciones Por Usuario'
    FROM BODEGAS B
    LEFT JOIN Entrada E ON B.ID = E.bodegaId AND E.DATE_ADD BETWEEN @FechaInicio AND @FechaFin
    LEFT JOIN Salidas S ON B.ID = S.bodega AND S.DATE_ADD BETWEEN @FechaInicio AND @FechaFin AND S.cancelado = 0
    LEFT JOIN Llegadas_registro LR ON B.ID = LR.Bodega_Id AND LR.FechaReg BETWEEN @FechaInicio AND @FechaFin
    WHERE (@BodegaId IS NULL OR B.ID = @BodegaId)
END
GO