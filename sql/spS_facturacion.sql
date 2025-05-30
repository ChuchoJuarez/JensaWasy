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
,@Control varchar(50)=''
)
WITH ENCRYPTION
AS
BEGIN
if @OP=1
begin  
SELECT 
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
ORDER BY TypeControl,c.control
end
else
begin 
/*Esta opcion no se usa para facturacion de momento */
select C.ID, 
g.Descrpcion,
g.Costo,
C.Cantidad,
CAST((g.costo*C.cantidad) AS DECIMAL(10,2)) as Total,
C.Para as 'To',
Case(C.Responsable) when 1 then 'Customer' when 2 then 'Supplier' else 'Forwarding' end as Responsible 
from CargosdeBodega C 
left join cto_gastos g on g.id=c.Concepto
where C.control =@Control and C.Bodega = @Bodega
end
  END
GO
GRANT EXEC ON spS_facturacion TO Public;
GO
