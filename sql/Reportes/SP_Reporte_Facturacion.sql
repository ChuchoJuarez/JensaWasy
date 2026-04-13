-- =============================================
-- SP_Reporte_Facturacion
-- Reporte de facturas y pagos
-- =============================================
IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_Reporte_Facturacion' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_Reporte_Facturacion;
END
GO
CREATE PROCEDURE [dbo].[SP_Reporte_Facturacion]
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL,
    @ClienteId INT = NULL,
    @Pagada BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @FechaInicio IS NULL SET @FechaInicio = DATEADD(MONTH, -1, GETDATE())
    IF @FechaFin IS NULL SET @FechaFin = GETDATE()

    SELECT 
        I.ID,
        C.Nom as Cliente,
        I.Folio,
        I.Total,
        I.Date_add as 'Fecha',
        I.Pagada,
        I.Fecha_Pago as 'Fecha Pago',
        I.Cancelada,
        I.Fecha_Cancela as 'Fecha Cancelada',
        I.MotivoCancelada as 'Motivo Cancelacion',
        UCancela.Nombre AS 'Usuario Cancela',
        UAdd.Nombre AS 'Usuario Creacion',
        DATEDIFF(DAY, I.Date_add, ISNULL(I.Fecha_Pago, GETDATE())) AS 'Dias Transcurridos',
        CASE 
            WHEN I.Pagada = 1 THEN 'Pagada'
            WHEN I.Cancelada = 1 THEN 'Cancelada'
            WHEN DATEDIFF(DAY, I.Date_add, GETDATE()) > 30 THEN 'Vencida'
            ELSE 'Pendiente'
        END AS 'Estatus Factura'
    FROM Invoice_ws I
    INNER JOIN Cliente C ON I.Cliente = C.Id
    LEFT JOIN Usuarios_General UAdd ON I.User_add = UAdd.ID
    LEFT JOIN Usuarios_General UCancela ON I.UserCancela = UCancela.ID
    WHERE I.Date_add BETWEEN @FechaInicio AND @FechaFin
        AND (@ClienteId IS NULL OR I.Cliente = @ClienteId)
        AND (@Pagada IS NULL OR I.Pagada = @Pagada)
    ORDER BY I.Date_add DESC
END
GO