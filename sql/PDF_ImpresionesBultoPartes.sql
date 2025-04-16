IF EXISTS (SELECT name FROM sysobjects WHERE name = 'PDF_ImpresionesBultoPartes' AND type = 'P')
BEGIN
	DROP PROCEDURE PDF_ImpresionesBultoPartes;
END
GO
CREATE PROCEDURE PDF_ImpresionesBultoPartes
(
	@noControl varchar(50) = ''
)
WITH ENCRYPTION
AS
BEGIN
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

END
GO
GRANT EXEC ON PDF_ImpresionesBultoPartes TO Public;
GO