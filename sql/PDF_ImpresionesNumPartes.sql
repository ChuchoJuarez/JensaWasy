IF EXISTS (SELECT name FROM sysobjects WHERE name = 'PDF_ImpresionesNumPartes' AND type = 'P')
BEGIN
	DROP PROCEDURE PDF_ImpresionesNumPartes;
END
GO
CREATE PROCEDURE PDF_ImpresionesNumPartes
(
	@PackList varchar(50) = '',
	@Control varchar(30)=''

)
WITH ENCRYPTION
AS
BEGIN

select i.no_control as 'no_controlE',TRIM(i.serie) AS 'serie',TRIM(i.Packlist) as 'Packlist',
i.no_parte,i.descripcion,i.cantidad, i.cantidad_bulto,i.peso,sec.descripcion as Seccion,
c.Nom as Cliente, i.id, CONVERT(VARCHAR(10),i.expirationdate,110) AS expirationdate, r.descripcion as Rack	
from inventariovivo i 
left join seccionesBodega sec on i.seccion = sec.ID 
left join racks r on i.rack = r.id
left join Cliente c on i.cliente= c.id
where TRIM(i.Packlist) = TRIM(@PackList) and i.no_control=@Control

	
END
GO
GRANT EXEC ON PDF_ImpresionesNumPartes TO Public;
GO