IF EXISTS (SELECT name FROM sysobjects WHERE name = 'PDF_ImpresionesBultoPartes' AND type = 'P')
BEGIN
	DROP PROCEDURE PDF_ImpresionesBultoPartes;
END
GO
CREATE PROCEDURE PDF_ImpresionesBultoPartes
(
	@noControl varchar(50) = '',
	@Type varchar(50) = ''
)
WITH ENCRYPTION
AS
BEGIN
 if @Type = 'pallet'
 begin 
WITH BaseData AS (
    SELECT 
        c.Nom, 
        l.tranombre as nombre, 
        e.caja,
        e.[control] as 'no_control',
        inv.peso/inv.cantidad as PESO,
        e.factura,
        e.numero_orden, 
        e.BL,
        e.referencia_cliente,
        e.entrada,
        e.gate_pass,
        CONVERT(varchar, E.fecha_llegada, 120) AS Fecha_Llegada,
        inv.cantidad,
        u.descripcion AS unidad1,
        inv.cantidad_bulto,
        u2.descripcion AS unidad2,
        '' as 'Referencia', 
        e.id as ID,
        inv.descripcion as 'Mercancia',
        inv.no_parte,
        inv.packlist,
        CAST(inv.cantidad AS INT) as CantidadTotal,
        isnull(inv.Subdivision,0) as Subdivision,
        inv. Cantidad_bulto_original,
        inv.Fecha_subdivision, 
        isnull(inv.ID_Sub,0) as ID_Sub,
        Inv.ConsecutivoEntrada
    FROM Entrada e
    LEFT JOIN inventariovivo inv ON e.[control] = inv.no_control
    LEFT JOIN Cliente c ON e.cliente = c.id
    LEFT JOIN [Transfer] l ON e.linea = l.traclave
    LEFT JOIN cto_unidad u ON inv.unidad = u.id
    LEFT JOIN cto_unidad u2 ON inv.unidad_bulto = u2.id
    WHERE e.[control] = @noControl
),
Numbers AS (
    SELECT TOP (SELECT MAX(CantidadTotal) FROM BaseData WHERE CantidadTotal IS NOT NULL)
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.objects a
    CROSS JOIN sys.objects b
    WHERE (SELECT MAX(CantidadTotal) FROM BaseData) > 0
),
ExpandedData AS (
    SELECT 
        b.*,
        n.n,
        COUNT(*) OVER () AS TotalGeneral,
        SUM(b.CantidadTotal) OVER (PARTITION BY b.no_parte) AS TotalPorParte
    FROM BaseData b
    CROSS APPLY (
        SELECT TOP (b.CantidadTotal) n
        FROM Numbers
        ORDER BY n
    ) AS n
)

SELECT 
    Nom,
    nombre,
    caja,
    no_control,
    PESO,
    factura,
    numero_orden,
    BL,
    referencia_cliente,
    entrada,
    gate_pass,
    Fecha_Llegada,
    1 as cantidad,
    unidad1,
    cantidad_bulto,
    unidad2,
    Referencia,
    ID,
    Mercancia,
    no_parte,
    packlist,
    CAST(ConsecutivoEntrada AS VARCHAR) + ' / ' + 
    CAST(TotalGeneral AS VARCHAR)  as Regs,
    Subdivision,
    Cantidad_bulto_original,
    ID_Sub,
    ConsecutivoEntrada
FROM ExpandedData
ORDER BY no_control,ConsecutivoEntrada, n;
 end
 else
 begin 
  	select c.Nom, l.tranombre as nombre, e.caja,e.[control] as 'no_control',
				sum(inv.peso) as PESO,
				e.factura,e.numero_orden, e.BL,e.referencia_cliente, e.entrada,e.gate_pass,
					(CONVERT(varchar, E.fecha_llegada, 120))
					AS Fecha_Llegada,
					 MAX(u.descripcion) AS DESCB,
					 '' as 'Referencia', e.id as ID
				from Entrada e
				left join inventariovivo inv on e.[control] = inv.no_control
				left join Cliente c on e.cliente= c.id
				left join [Transfer] l on e.linea= l.traclave
				left join cto_unidad u on e.Unidadg = u.ID
				where e.[control] = @noControl
				group by  e.fecha_llegada,c.Nom, l.tranombre, e.caja,e.[control],e.factura,e.numero_orden,
				e.BL,e.referencia_cliente, e.entrada,E.fecha_llegada,E.hora_llegada,e.gate_pass, e.id
 end 


END
GO
GRANT EXEC ON PDF_ImpresionesBultoPartes TO Public;
GO