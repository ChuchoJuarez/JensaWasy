-- =============================================
-- SP_Reporte_OrdenesCarga
-- Reporte de órdenes de carga y su estado
-- =============================================
IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_Reporte_OrdenesCarga' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_Reporte_OrdenesCarga;
END
GO
CREATE PROCEDURE [dbo].[SP_Reporte_OrdenesCarga]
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
        OC.Id,
             C.Nom  as 'Cliente',
        B.NOMBRE AS 'Bodega'  ,
        T.tranombre AS 'Transportista',
        OC.Folio,
        OC.Carrier,
        OC.Caja,
        OC.Activa,
        OC.Fecha_Cierre as 'Fecha Cierre',
        OC.Fecha_salida_real as 'Fecha salida_real',
        OC.Despachada,
        OC.Cancelada,
   
        UAdd.Nombre AS 'Usuario Creacion',
        UCierra.Nombre AS 'Usuario Cierre',
        (SELECT COUNT(*) FROM Pallets WHERE Orden_carga = OC.Id) AS 'Total Bultos',
        (SELECT ISNULL(SUM(cantidad_bulto), 0) FROM inventarioDesalida IDS 
         INNER JOIN Pallets P ON IDS.no_pallet = P.no_pallet 
         WHERE P.Orden_carga = OC.Id) AS 'Cantidad en Bultos'
    FROM OrdenesDeCarga OC
    INNER JOIN Cliente C ON OC.Cliente = C.Id
    INNER JOIN BODEGAS B ON OC.Bodega = B.ID
    LEFT JOIN Transfer T ON OC.Carrier = T.traClave
    LEFT JOIN Usuarios_General UAdd ON OC.UserAdd = UAdd.ID
    LEFT JOIN Usuarios_General UCierra ON OC.UserCierra = UCierra.ID
    WHERE OC.DateADD BETWEEN @FechaInicio AND @FechaFin
        AND (@BodegaId IS NULL OR OC.Bodega = @BodegaId)
        AND (@ClienteId IS NULL OR OC.Cliente = @ClienteId)
    ORDER BY OC.DateADD DESC
END
GO