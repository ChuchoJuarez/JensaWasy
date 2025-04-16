IF EXISTS (SELECT name FROM sysobjects WHERE name = 'Sps_chargeswms' AND type = 'P')
BEGIN
	DROP PROCEDURE Sps_chargeswms;
END
GO
CREATE PROCEDURE Sps_chargeswms
(
	@Control varchar(50) = ''
)
WITH ENCRYPTION
AS
BEGIN	
select 
t.id as ID,
t.Concepto as ConceptoId,
g.Descrpcion as Concepto,
g.Codigo,
g.Costo,
t.Cantidad,
t.Responsable,
t.Para,
t.Mpg,
CAST((t.Cantidad*g.Costo)AS DECIMAL(10,2)) as Total
from CargosDeBodega t 
left join cto_gastos g on g.ID = t.Concepto
where t.Control = @Control
  END
GO
GRANT EXEC ON Sps_chargeswms TO Public;
GO