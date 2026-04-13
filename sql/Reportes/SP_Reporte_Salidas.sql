-- =============================================
-- SP_Reporte_Salidas
-- Reporte detallado de salidas y despachos
-- =============================================
IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_Reporte_Salidas' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_Reporte_Salidas;
END
GO
CREATE PROCEDURE [dbo].[SP_Reporte_Salidas]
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
        S.ID,
          C.Nom AS Cliente,
        B.NOMBRE AS Bodega,
        Cons.Nombre AS Consignatario,
        L.nombre AS Linea,
        S.no_control as 'Salida',       
         convert(varchar(16), S.fecha_salida,120)as 'Fecha Salida',        
        S.caja as Caja,
        S.placas as Placas,
        S.sellos as Sellos,
        S.OC,
        S.PO,
        S.ORDERNUMBER as 'Orden',        
        S.Cantidad_Salida_Tarimas as Canitdad,       
       case isnull(S.Finalizada,0) when 1  then '<span class="fas fa-check text-success"></span>' else '<span class="fas fa-ban text-danger"></span>' end as Finalizada,
       case isnull(S.Directo,0) when 1  then '<span class="fas fa-check text-success"></span>' else '<span class="fas fa-ban text-danger"></span>' end as Directa,        
      
        U.Nombre AS 'Usuario Registro',
        ISNULL((SELECT SUM(Cantidad_Salida) FROM inventarioDesalida WHERE no_controls = S.no_control), 0) AS 'Total Unidades',
        CASE 
            WHEN S.Finalizada = 1 THEN 'Completada'
            WHEN S.cancelado = 1 THEN 'Cancelada'
            ELSE 'En Proceso'
        END AS Estatus
    FROM Salidas S
    INNER JOIN Cliente C ON S.cliente = C.Id
    INNER JOIN BODEGAS B ON S.bodega = B.ID
    LEFT JOIN ConsignatariosBodega Cons ON S.Consignatario = Cons.ID
    LEFT JOIN LineasBodega L ON S.linea = L.Id
    INNER JOIN Usuarios_General U ON S.USER_ADD = U.ID
    WHERE S.DATE_ADD BETWEEN @FechaInicio AND @FechaFin
        AND S.cancelado = 0
        AND (@BodegaId IS NULL OR S.bodega = @BodegaId)
        AND (@ClienteId IS NULL OR S.cliente = @ClienteId)
    ORDER BY S.DATE_ADD DESC
END
GO