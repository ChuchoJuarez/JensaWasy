IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_InventarioPickin' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_InventarioPickin;
END
GO
CREATE PROCEDURE SPS_InventarioPickin
(
 @Tipo  as int,
 @ClienteId as varchar(10)='',
 @Bodega as varchar(10)=''
)
WITH ENCRYPTION
AS
BEGIN
Declare @StrSql as varchar(max) = 'SELECT ';


if @Tipo = 1
begin
set @StrSql = @StrSql +' '''' as ''Add'','
end

set @StrSql = @StrSql +'
c.Nom as Customer,
convert(varchar(10),en.fecha_llegada,101) AS ''Arrival date'',
en.control AS ''Entry'',
i.Packlist,
i.no_parte AS ''Part no'', 
i.descripcion as ''Description'',
i.serie AS ''Serial'',
i.cantidad AS ''Arrival Qty'',
u1.descripcion AS ''Unit'', 
i.peso AS ''Weight'',	
/*i.unidad_bulto AS ''Arrival Qty X Bundle'',
u2.descripcion AS ''Unit Bundle'',*/
I.cantidad_disponible AS ''Quantity Available'', 
en.po AS ''PO'',
';
if @Tipo = 0
begin
set @StrSql = @StrSql +' 
sec.descripcion AS ''Section'',
isnull(r.descripcion,'''') AS ''Rack'',';
end

set @StrSql = @StrSql +' 
i.Damage AS ''Damage'',
i.HAZMAT AS ''Hazmat'',
i.HAZMAT_CODE AS ''Hazmat code'',
DATEDIFF(day,en.fecha_llegada, getdate()) AS  ''Storage days'' ,
i.id as Id_inv
from inventariovivo i
left join Entrada en on i.no_control = en.control
left join cto_unidad u on en.Unidadg = u.ID
left join Usuarios_General us on en.USER_ADD = us.id';

if @Tipo = 0
begin
set @StrSql = @StrSql +' 
left join seccionesBodega sec on i.seccion = sec.ID 
left join racks r on i.rack = r.id
';
end

set @StrSql = @StrSql +' 
left join Cliente c on i.cliente= c.id
left join cto_unidad u1 on i.unidad = u1.ID
left join cto_unidad u2 on i.unidad_bulto = u2.ID
WHERE I.cantidad_disponible > 0 and En.TOTAL_TARIMAS > 0 
';

if Len(@Bodega) > 0
begin
set @StrSql = @StrSql +' AND  i.bodega = '''+@Bodega+'''';
end

if Len(trim(@ClienteId)) > 0
begin
set @StrSql = @StrSql +' AND  i.Cliente = '''+@ClienteId+'''';
end
set @StrSql = @StrSql +' 
order by en.fecha_llegada asc
';


print(@StrSql)
exec (@StrSql)

END
GO
GRANT EXEC ON SPS_InventarioPickin TO Public;
GO