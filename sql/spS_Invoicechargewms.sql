IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spS_Invoicechargewms' AND type = 'P')
BEGIN
	DROP PROCEDURE spS_Invoicechargewms;
END
GO
CREATE PROCEDURE spS_Invoicechargewms
(
@Id int,
@Control varchar(30)='',
@Bodega int=0
)
WITH ENCRYPTION
AS
BEGIN

IF @Id <> 0
	BEGIN
			SELECT C.ID, 
				g.Descrpcion,
				g.Costo,
				C.Cantidad,
				g.Codigo,
				CAST((g.costo*C.cantidad)as decimal(10,2)) as Total,
				C.Para as 'To',
				C.control as 'Control',
				convert(varchar(20),C.date_add) as DateF,
				isnull(ce.Nom, cs.Nom) as Customer,
				Case(C.Responsable) when 1 then 'Customer' when 2 then 'Supplier' else 'Forwarding' end as Responsible,
				u.nombre as UserName
				FROM CargosDeBodega C 
				left join cto_gastos g on g.id=c.Concepto
				left join entrada e on e.control = c.Control and e.bodegaid= c.bodega
				left join salidas s on s.no_control = c.Control and s.bodega= c.bodega
				left join usuarios_general u on u.id=c.User_Add
				left join cliente Ce on Ce.id = e.cliente
				left join cliente Cs on Cs.id = s.cliente
				WHERE C.Id=@Id

	END
ELSE
	BEGIN
			SELECT C.ID, 
				g.Descrpcion,
				g.Costo,
				C.Cantidad,
				g.Codigo,
				CAST((g.costo*C.cantidad)as decimal(10,2)) as Total,
				C.Para as 'To',
				C.control as 'Control',
				convert(varchar(20),C.date_add) as DateF,
				isnull(ce.Nom, cs.Nom) as Customer,
				Case(C.Responsable) when 1 then 'Customer' when 2 then 'Supplier' else 'Forwarding' end as Responsible,
				u.nombre as UserName
				FROM CargosDeBodega C 
				left join cto_gastos g on g.id=c.Concepto
				left join entrada e on e.control = c.Control and e.bodegaid= c.bodega
				left join salidas s on s.no_control = c.Control and s.bodega= c.bodega
				left join usuarios_general u on u.id=c.User_Add
				left join cliente Ce on Ce.id = e.cliente
				left join cliente Cs on Cs.id = s.cliente
				WHERE c.Control=@Control and C.Bodega=@Bodega
	END
END
GO
GRANT EXEC ON spS_Invoicechargewms TO Public;
GO


