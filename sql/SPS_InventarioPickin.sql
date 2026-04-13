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

    if @Tipo = 0
    begin
        set @StrSql = @StrSql +'
    MAX(c.Nom) as Customer,
    MAX(convert(varchar(10),en.fecha_llegada,101)) AS ''Arrival date'',
    MAX(en.control) AS ''Entry'',
    MAX(i.Packlist) AS ''Packlist'',
    i.no_parte AS ''Part no'', 
    MAX(i.descripcion) as ''Description'',
    MAX(i.serie) as ''Serial'',
    SUM(i.cantidad) AS ''Arrival Qty'',
    MAX(u1.descripcion) AS ''Unit'', 
    SUM(i.peso) AS ''Weight'',    
    SUM(I.cantidad_disponible) AS ''Quantity Available'', 
    MAX(en.po) AS ''PO'',';
        set @StrSql = @StrSql +' 
        MAX(sec.descripcion) AS ''Section'',
        MAX(ISNULL(r.descripcion,'''')) AS ''Rack'',';
         set @StrSql = @StrSql +' 
    CASE WHEN MAX(CAST(i.Damage AS INT)) = 1 THEN ''Si'' ELSE ''No'' END AS ''Damage'',
    CASE WHEN MAX(CAST(i.HAZMAT AS INT)) = 1 THEN ''Si'' ELSE ''No'' END AS ''Hazmat'',
    MAX(i.HAZMAT_CODE) AS ''Hazmat code'',
    MAX(DATEDIFF(day,en.fecha_llegada, getdate())) AS  ''Storage days'' '
    end

    if @Tipo = 1
    begin
       set @StrSql = @StrSql +'
    c.Nom as Customer,
    convert(varchar(10),en.fecha_llegada,101) AS ''Arrival date'',
    -- Formatear el control usando consecutivoentrada
    CASE 
        WHEN COUNT(*) OVER (PARTITION BY en.control) > 1 
        THEN en.control + 
             RIGHT(''000'' + CAST(i.consecutivoentrada AS VARCHAR(3)), 3) + 
             RIGHT(''000'' + CAST(
                (SELECT MAX(consecutivoentrada) 
                 FROM inventariovivo iv 
                 WHERE iv.no_control = en.control
                ) AS VARCHAR(3)), 3)
        ELSE en.control
    END AS ''Entry'',
    i.Packlist AS ''Packlist'',
    i.no_parte AS ''Part no'', 
    i.descripcion as ''Description'',
    i.serie as ''Serial'',
    i.cantidad AS ''Arrival Qty'',
    u1.descripcion AS ''Unit'', 
    i.peso AS ''Weight'',    
    I.cantidad_disponible AS ''Quantity Available'', 
    en.po AS ''PO'',';

      set @StrSql = @StrSql +' 
    CASE WHEN CAST(i.Damage AS INT) = 1 THEN ''Si'' ELSE ''No'' END AS ''Damage'',
    CASE WHEN CAST(i.HAZMAT AS INT) = 1 THEN ''Si'' ELSE ''No'' END AS ''Hazmat'',
    i.HAZMAT_CODE AS ''Hazmat code'',
    DATEDIFF(day,en.fecha_llegada, getdate()) AS  ''Storage days'' '

         set @StrSql = @StrSql +'  ,i.id as Id_inv,
    i.cantidad_bulto as Qty_bulto,
    i.unidad_bulto AS ''IDUbulto'',
    u2.descripcion AS ''Ubulto'',
    ISNULL(Subdivision,0) as ''Subdivided'',
    ISNULL(Cantidad_bulto_original,0) as ''Original_Qty''';
    end 
    
    set @StrSql = @StrSql +' 
    ,en.referencia_cliente as Reference from inventariovivo i
    left join Entrada en on i.no_control = en.control
    left join cto_unidad u on en.Unidadg = u.ID
    left join Usuarios_General us on en.USER_ADD = us.id';

    if @Tipo = 0
    begin
        set @StrSql = @StrSql +' 
        left join seccionesBodega sec on i.seccion = sec.ID 
        left join racks r on i.rack = r.id';
    end

    set @StrSql = @StrSql +' 
    left join Cliente c on i.cliente= c.id
    left join cto_unidad u1 on i.unidad = u1.ID
    left join cto_unidad u2 on i.unidad_bulto = u2.ID
    WHERE isnull(en.Directo,0) = 0 and I.cantidad_disponible > 0 and En.TOTAL_TARIMAS > 0 ';

    if Len(@Bodega) > 0
    begin
        set @StrSql = @StrSql +' AND  i.bodega = '''+@Bodega+'''';
    end

    if Len(trim(@ClienteId)) > 0
    begin
        set @StrSql = @StrSql +' AND  i.Cliente = '''+@ClienteId+'''';
    end
    
    if @Tipo = 1
    begin
        set @StrSql = @StrSql +' ORDER BY en.control ASC, i.consecutivoentrada';
    end
    else
    begin
        set @StrSql = @StrSql +' 
        GROUP BY i.no_parte, i.Cliente
        ORDER BY MAX(i.no_parte) asc';
    end 

    print(@StrSql);
    exec (@StrSql);
END
GO
GRANT EXEC ON SPS_InventarioPickin TO Public;
GO