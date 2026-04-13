IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_Monitorentradas' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_Monitorentradas;
END
GO
CREATE PROCEDURE SPS_Monitorentradas
(
     @fechaInicio SMALLDATETIME = ''
    ,@fechaFinal SMALLDATETIME = ''
    ,@ClienteID int
	,@Opcion  int
	,@Control  varchar(50)	
)
WITH ENCRYPTION
AS
BEGIN

if @Opcion = 1	
begin		
select distinct '' as '<span class="fas fa-info-circle"></span>',e.bodegaid, e.Id as Id,e.[control] as 'Entry',e.gate_pass as 'Gate Pass', c.Nom as Customer,
l.tranombre as Carrier,
			e.factura as Invoice,e.numero_orden as PO, e.BL as Bl,e.referencia_cliente as 'RB Reference', 
				(CONVERT(varchar, E.fecha_llegada, 120))
				AS 'Arrival Date',
				(CONVERT(varchar, E.DATE_ADD, 120))
				AS 'Capture Date',
				us.nombre as 'User',
				max(total_tarimas ) as Qty,
				 MAX(u.descripcion) AS Bundles,
				 e.Directo as 'Is Direct',
				   e.Transbordo as 'Is Transbord',
				 '' as 'Edit Entry', 
				 '' as 'Print Label',
				 e.CAPTURAFINALIZADA as 'Closed', 
				 case isnull(e.LTL,0) when 0 then 'LTL' else 'FTL' end as 'Type',
				 '' as  'Delete'
			from Entrada e
			left join Cliente c on e.cliente= c.id
			left join [Transfer] l on e.linea= l.traclave
			left join cto_unidad u on e.Unidadg = u.ID
			left join Usuarios_General us on e.USER_ADD = us.id
			WHERE E.DATE_ADD BETWEEN @fechaInicio + '00:00:00' AND @fechaFinal + '23:59:59'  
			and e.cliente = CASE WHEN @ClienteID<>'-1' THEN @ClienteID ELSE e.cliente END 
			group by  e.fecha_llegada,c.Nom, l.tranombre, e.caja,e.[control],e.factura,e.numero_orden,
			e.BL,e.referencia_cliente, e.entrada,E.fecha_llegada,E.hora_llegada,e.gate_pass, 
			e.id,E.DATE_ADD,us.nombre,e.bodegaid,e.CAPTURAFINALIZADA,e.Directo,e.Transbordo,e.LTL


end
else 
begin
select i.no_control as 'no_controlE',TRIM(i.serie) AS 'Serial',TRIM(i.Packlist) as 'Packlist',
i.no_parte,i.descripcion,i.cantidad, i.cantidad_bulto,i.peso,sec.descripcion as Seccion,
c.Nom as Cliente, i.id, CONVERT(VARCHAR(10),i.expirationdate,110) AS expirationdate,
r.descripcion as Rack,
u1.descripcion as u1, u2.descripcion as u2
from inventariovivo i 
left join seccionesBodega sec on i.seccion = sec.ID 
left join racks r on i.rack = r.id
left join Cliente c on i.cliente= c.id
left join cto_unidad u1 on i.unidad = u1.ID
left join cto_unidad u2 on i.unidad_bulto = u2.ID
where  i.no_control=@Control
end 


END
GO
GRANT EXEC ON SPS_Monitorentradas TO Public;
GO