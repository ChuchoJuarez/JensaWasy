-- =============================================
-- SP_Reporte_Entradas
-- Reporte detallado de entradas a bodega
-- =============================================
IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_Reporte_Entradas' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_Reporte_Entradas;
END
GO
CREATE PROCEDURE [dbo].[SP_Reporte_Entradas]
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL,
    @BodegaId INT = NULL,
    @ClienteId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @FechaInicio IS NULL SET @FechaInicio = DATEADD(MONTH, -1, GETDATE())
    IF @FechaFin IS NULL SET @FechaFin = GETDATE()

    SELECT 
        E.ID,
        C.Nom AS Cliente,
        E.control as 'Entrada',
        convert(varchar(16),E.fecha_llegada,120) as 'Fecha Llegada',
        E.bl,
        E.factura,
        E.referencia_cliente as 'Referencia RB',
        E.numero_orden as 'Orden',
        E.PO,
        E.total_tarimas as 'Bultos',
        E.gate_pass as 'Gate Pass',
       case isnull(E.Transbordo,0) when 1  then '<span class="fas fa-check text-success"></span>' else '<span class="fas fa-ban text-danger"></span>' end as Transbordo, 
       case isnull(E.LTL,0) when 1  then '<span class="fas fa-check text-success"></span>' else '<span class="fas fa-ban text-danger"></span>' end as LTL, 
       case isnull(E.Directo,0) when 1  then '<span class="fas fa-check text-success"></span>' else '<span class="fas fa-ban text-danger"></span>' end as Directa, 
        B.NOMBRE AS Bodega,
        U.Nombre AS 'Usuario Registro'
    FROM Entrada E
    INNER JOIN Cliente C ON E.cliente = C.Id
    INNER JOIN BODEGAS B ON E.bodegaId = B.ID
    INNER JOIN Usuarios_General U ON E.USER_ADD = U.ID
    WHERE E.DATE_ADD BETWEEN @FechaInicio AND @FechaFin
        AND (@BodegaId IS NULL OR E.bodegaId = @BodegaId)
        AND (@ClienteId IS NULL OR E.cliente = @ClienteId)
    ORDER BY E.DATE_ADD DESC
END
GO