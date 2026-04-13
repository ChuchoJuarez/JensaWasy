-- =============================================
-- SP_Reporte_RendimientoCliente
-- Resumen de actividad por cliente
-- =============================================
IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_Reporte_RendimientoCliente' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_Reporte_RendimientoCliente;
END
GO
CREATE PROCEDURE [dbo].[SP_Reporte_RendimientoCliente]
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @FechaInicio IS NULL SET @FechaInicio = DATEADD(MONTH, -1, GETDATE())
    IF @FechaFin IS NULL SET @FechaFin = GETDATE()

    SELECT 
        C.Id,
        C.Nom AS Cliente,
        C.RFC,
        (SELECT COUNT(*) FROM Entrada E WHERE E.cliente = C.Id AND E.DATE_ADD BETWEEN @FechaInicio AND @FechaFin) AS 'Total Entradas',
        (SELECT COUNT(*) FROM Salidas S WHERE S.cliente = C.Id AND S.DATE_ADD BETWEEN @FechaInicio AND @FechaFin AND S.cancelado = 0) AS 'Total Salidas',
        (SELECT COUNT(*) FROM OrdenesDeCarga OC WHERE OC.Cliente = C.Id AND OC.DateADD BETWEEN @FechaInicio AND @FechaFin) AS 'Ordenes Carga',
        (SELECT COUNT(*) FROM Llegadas_registro LR WHERE LR.Cliente = C.Id AND LR.FechaReg BETWEEN @FechaInicio AND @FechaFin) AS 'Llegadas Patio',
        (SELECT ISNULL(SUM(I.cantidad_disponible), 0) FROM inventariovivo I WHERE I.Cliente = C.Id AND I.STATUS = 'ACTIVO') AS 'Inventario Actual',
        (SELECT COUNT(*) FROM Invoice_ws IW WHERE IW.Cliente = C.Id AND IW.Pagada = 0 AND IW.Cancelada = 0) AS 'Facturas Pendientes',
        (SELECT ISNULL(SUM(Total), 0) FROM Invoice_ws IW WHERE IW.Cliente = C.Id AND IW.Pagada = 0 AND IW.Cancelada = 0) AS 'Monto Pendiente'
    FROM Cliente C
    WHERE C.ACTIVO = 1
     ORDER BY 'Total Entradas' DESC
END
GO