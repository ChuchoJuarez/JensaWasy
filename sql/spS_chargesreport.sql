IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spS_chargesreport' AND type = 'P')
BEGIN
	DROP PROCEDURE spS_chargesreport;
END
GO
CREATE PROCEDURE spS_chargesreport
(
	@fechaInicio SMALLDATETIME = ''
   ,@fechaFinal SMALLDATETIME = ''
     ,@ClienteID int =0
	 	    ,@Bodega int
			  ,@OP int
			    ,@Control varchar(50)
)
WITH ENCRYPTION
AS
BEGIN
if @OP=1
begin 
SELECT/* C.Id,*/isnull(ce.id, cs.id) as CustomerID,C.bodega,
case(isnull(e.control,'0')) when '0' then 'DISPATCHS' else 'ARRIVALS' end as TypeControl,
isnull(ce.Nom, cs.Nom) as Customer,
C.Control,count(g.id) as Moves,CAST(sum(g.costo*C.cantidad) AS DECIMAL(10,2)) as Total,
'' AS Actions
from cargosdebodega c
left join cto_gastos g on g.id=c.Concepto
left join entrada e on e.control = c.Control and e.bodegaid= c.bodega
left join salidas s on s.no_control = c.Control and s.bodega= c.bodega
left join cliente Ce on Ce.id = e.cliente
left join Cliente Cs on Cs.id = s.cliente
WHERE 
c.Date_Add between @fechaInicio and @fechaFinal  
--and (e.cliente = 8 or s.cliente = 8)
and 
(
e.cliente=CASE WHEN @ClienteID<>'-1' THEN @ClienteID ELSE e.cliente END 
or 
s.cliente=CASE WHEN @ClienteID<>'-1' THEN @ClienteID ELSE s.cliente END
)
and
(
E.bodegaid=CASE WHEN @Bodega<>'-1' THEN @Bodega ELSE E.bodegaid END
or 
S.bodega=CASE WHEN @Bodega<>'-1' THEN @Bodega ELSE S.bodega END
)
     
group by C.Control,ce.Nom,cs.Nom, c.bodega,ce.id,cs.id,e.control
	ORDER BY ce.Nom,cs.Nom
end
else
begin 

--select * from dst_salida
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
GRANT EXEC ON spS_chargesreport TO Public;
GO
