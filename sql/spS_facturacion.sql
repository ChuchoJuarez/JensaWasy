IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spS_facturacion' AND type = 'P')
BEGIN
	DROP PROCEDURE spS_facturacion;
END
GO
CREATE PROCEDURE spS_facturacion
(
@fechaInicio SMALLDATETIME = ''
,@fechaFinal SMALLDATETIME = ''
,@ClienteID int =0
,@Bodega int=1
,@OP int=1
,@Control varchar(50)='',
@FacturaID int = 0
)
WITH ENCRYPTION
AS
BEGIN
if @OP=1
begin  
SELECT 
c.id as ID,
CASE 
    WHEN substring(c.control, 1, 2) = 'IN' THEN 'ARRIVALS' 
    ELSE 'DISPATCHES' 
END as TypeControl,
c.control as 'Control', 
g.Descrpcion as 'Description',
C.cantidad as Moves,
g.costo as 'Unit Value'
,CAST((g.costo*C.cantidad) AS DECIMAL(10,2)) as Total,
C.Para as 'To',
Case(C.Responsable) when 1 then 'Customer' when 2 then 'Supplier' else 'Forwarding' end as Responsible ,
'' AS 'Add'
from cargosdebodega c
left join cto_gastos g on g.id=c.Concepto
WHERE 
c.Date_Add between @fechaInicio and @fechaFinal  and
c.clienteid = @ClienteID and isnull(C.FacturaID,0) = 0
and C.responsable = 1
ORDER BY TypeControl,c.control
end
else
begin 

select i.Folio, CONVERT(varchar(15),i.Date_add,101) as FechaFactura, d.Referencia, c.Nom,
c.Dir+' '+c.col +', '+c.cd+' '+ c.Edo+' '+c.Pais+', Zip:'+c.CP as ClientAddress,
ISNULL(c.RFC, 'N/A')as RFC,
Control, g.Descrpcion as Cargo, d.Cantidad, g.Costo as PrecioU, (g.Costo*d.Cantidad) as Total ,
d.Referencia
from [Invoice_ws] i
left join Cliente c on i.Cliente = c.id
left join CargosDeBodega d on i.id = d.FacturaId
left join cto_gastos g on d.Concepto = g.Id
where FacturaId = @FacturaID

end
  END
GO
GRANT EXEC ON spS_facturacion TO Public;
GO
