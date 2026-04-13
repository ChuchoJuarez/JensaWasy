-- =============================================
-- SP_Reporte_InventarioUbicacion
-- Reporte de inventario por rack y sección
-- =============================================
IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_Reporte_InventarioUbicacion' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_Reporte_InventarioUbicacion;
END
GO
CREATE PROCEDURE [dbo].[SP_Reporte_InventarioUbicacion]
    @BodegaId INT = NULL,
    @SeccionId INT = NULL,
    @RackId INT = NULL,
    @ClienteId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        I.ID,
        C.Nom AS 'Cliente Nombre',
        I.no_control as 'Entrada',
        I.no_parte as 'No Parte',
        I.descripcion as 'Descripcion',
        I.cantidad_disponible as 'Cantidad Disponible',
        I.cantidad as 'Cantidad Entrada',
        U.abrev AS Umc,
        I.no_pallet as 'Pallet',
        I.lote_tarima as 'Lote X Tarima' ,
        I.lote_cliente as 'Lote Cliente',
        I.LOTE as 'Lote',
        I.EXPIRATIONDATE as 'Expiracion',
        I.temperature as 'Temperatura',
        case isnull( I.Damage,0) when 0  then '' else '<span class="fas fa-exclamation text-danger"></span>' end as Damage, 
        case isnull(  I.HAZMAT,0) when 0  then '' else '<span class="fas fa-biohazard text-danger"></span>' end as HAZMAT, 
        R.descripcion AS Rack,
        S.descripcion AS Seccion,
        B.NOMBRE AS Bodega    
    FROM inventariovivo I
    INNER JOIN BODEGAS B ON I.bodega = B.ID
    LEFT JOIN Racks R ON I.rack = R.ID
    LEFT JOIN SeccionesBodega S ON I.seccion = S.ID
    LEFT JOIN Cliente C ON I.Cliente = C.Id
    LEFT JOIN cto_unidad U ON I.unidad = U.id
    WHERE I.STATUS = 'ACTIVO'
        AND I.cantidad_disponible > 0
        AND (@BodegaId IS NULL OR I.bodega = @BodegaId)
        AND (@SeccionId IS NULL OR I.seccion = @SeccionId)
        AND (@RackId IS NULL OR I.rack = @RackId)
        AND (@ClienteId IS NULL OR I.Cliente = @ClienteId)
    ORDER BY B.NOMBRE, S.descripcion, R.descripcion, I.no_parte
END
GO