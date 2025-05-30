IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_MonitorEmbarquesDin' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_MonitorEmbarquesDin;
END
GO
CREATE PROCEDURE SPS_MonitorEmbarquesDin
(
 @Tipo  as int,
 @FechaF as varchar(10),
 @FechaT as varchar(10),
 @Embarque as varchar(20)='',
 @Trafico as varchar(20)='',
 @ClienteCode as varchar(50)='',
 @NoFacturdos as int =0,
 @PorVencerSta as int =0
)
WITH ENCRYPTION
AS
BEGIN
Declare @StrSql as varchar(max) = ''

Set @StrSql = '
WITH 
EmbarquesRecientes AS (
    SELECT 
        *,
        ROW_NUMBER() OVER (
            PARTITION BY ENTRYNO 
            ORDER BY Id DESC
        ) AS rn
    FROM Embarques
),
DocumentosAgregados AS (
    SELECT 
        docid,
        COUNT(CASE WHEN FormCode IN (''RBSCERO'',''RBSMANI'',''RBSINVO'',''RBSEXPC'') THEN 1 END) AS PreFileDocs,
        COUNT(CASE WHEN FormCode = ''RBS_7533'' THEN 1 END) AS CustForm7533,
        COUNT(CASE WHEN FormCode = ''MANI'' THEN 1 END) AS EManifest,
        COUNT(CASE WHEN FormCode = ''CBP20'' THEN 1 END) AS CBP20,
        COUNT(CASE WHEN FormCode = ''RBS_INV'' THEN 1 END) AS RBSInv,
        COUNT(*) AS TotalDocs
    FROM documentos
    GROUP BY docid
),
EntrySummRespRecientes AS (
    SELECT *,
        ROW_NUMBER() OVER (PARTITION BY EntryNo ORDER BY id DESC) AS rn
    FROM EntrySummResp
),
FacturasRecientes AS (
    SELECT *,
        ROW_NUMBER() OVER (PARTITION BY id ORDER BY date DESC) AS rn
    FROM Facturas
),
-- Nueva CTE para obtener el último CargoRelStatusNotif por EntryNo
CargoRelStatusNotifRecientes AS (
    SELECT *,
        ROW_NUMBER() OVER (PARTITION BY EntryNo ORDER BY Id DESC) AS rn
    FROM CargoRelStatusNotif
),
-- Nueva CTE para obtener el BillEventDatum relacionado con el último CargoRelStatusNotif
BillEventDatumRecientes AS (
    SELECT 
        bld.*,
        cnm.EntryNo
    FROM CargoRelStatusNotifRecientes cnm
    LEFT JOIN BillEventDatum bld 
        ON cnm.id = bld.CargoRelStatusNotifID 
        AND bld.Message = ''BILL ON FILE''
    WHERE cnm.rn = 1
)
SELECT 
    '''' AS ''<span class="fas fa-eye"></span>'',
    em.Id AS EmbarqueID,
    CONVERT(VARCHAR(10), em.CreationDate, 101) AS ''Date'',
    CONVERT(VARCHAR(5), em.CreationDate, 108) AS ''Time'',
    em.Traffic AS ''Traffic Number'',
    CASE da.PreFileDocs
        WHEN 3 THEN ''<button class="bbtn btn-outline-success" onclick="AbrirDocumentos(''''''+em.EntryNo+'''''',''''PRE'''')"><span class="fas fa-folder"></span></button>''
        WHEN 2 THEN ''<button class="btn btn-outline-warning" onclick="AbrirDocumentos(''''''+em.EntryNo+'''''',''''PRE'''')"><span class="fas fa-folder"></span></button>''
        ELSE ''<button class="btn btn-outline-danger" onclick="AbrirDocumentos(''''''+em.EntryNo+'''''',''''PRE'''')"><span class="fas fa-folder"></span></button>'' 
    END AS ''Docs-Pre-file'',
    ISNULL(em.CargoRelUser, '''') AS ''User'',
    CASE SUBSTRING(em.EntryNo, 0, 4)  
        WHEN ''EEE'' THEN ''Pre-File''
        ELSE ''?''
    END AS ''Name Document'',
    em.EntryNo AS ''Entry Number'',
    CONVERT(VARCHAR(10), em.EntryDate, 101) AS ''Entry Date'',
    CASE WHEN da.CustForm7533 > 0 
        THEN ''<button class="btn btn-outline-danger" onclick="AbrirDocumentos(''''''+em.EntryNo+'''''',''''RBS_7533'''')"><span class="far fa-file-pdf text-danger"></span></button>''
        ELSE ''''
    END AS ''Cust Form 7533'',
    ABS(DATEDIFF(DAY, em.EntryDate, ISNULL(em.CertDateTime/*RelDateTime*/, GETDATE()))) AS ''Process Due/Pre-File'',
    CASE WHEN da.EManifest > 0
        THEN ''<button class="btn btn-outline-warning" onclick="AbrirDocumentos(''''''+em.EntryNo+'''''',''''MANI'''')"><span class="far fa-file-pdf text-warning"></span></button>''
        ELSE ''''
    END AS ''E-manifest'',
case  when isnull(bld.Message,'''') <> '''' then ''<span class="fas fa-calendar-check text-success fa-lg"></span>'' else 
case isnull(convert(varchar(10),Em.RelDateTime,101),'''') when '''' then '''' else ''<span class="fas fa-calendar-check text-success fa-lg"></span>'' end
end as ''Bill on File'',
CONVERT(VARCHAR(10), em.RelDateTime, 101) + '' '' + CONVERT(VARCHAR(8),  em.RelDateTime, 108) as ''Notice Arrival'',
''<button class="btn btn-outline-primary" onclick="AbrirDocumentos(''''''+em.EntryNo+'''''',''''CUST'''')"><span class=" fas fa-archive text-primary"></span></button>'' as ''Docs Custom'',
CONVERT(VARCHAR(10), em.RelDateTime, 101) + '' '' + CONVERT(VARCHAR(8),  em.RelDateTime, 108) as ''Release Date(Custom)'',
isnull(em.EntrySummUser,'''') as ''Es User'',
convert(varchar(10),Em.RelDateTime,101) as ''Date Cargo Release'',
convert(varchar(10),Em.RelDateTime,108) as ''Time Release'',
isnull(Erm.StatusMsg ,
case isnull(convert(varchar(10),Em.RelDateTime,101),'''') when '''' then '''' else ''ACCEPTED'' end
) as ''Entry Summary Response'',
case (select count(*) from documentos where docid = Em.EntryNo and FormCode =''CBP20'')
when 0 then 
'''' 
else 
''<button class="btn btn-info" onclick="AbrirDocumentos(''''''+em.EntryNo+'''''',''''CBP20'''')"><span class="far fa-file-pdf "></span></button>''
end as ''Summary Acepted 7501'',
isnull(em.TotalPayable,'''') as ''Total Aumont Duties'',
convert(varchar(10),Em.PmtDate,101) as ''Payment Date (Duty)'',
abs(datediff(day,em.RelDateTime,em.PmtDate ))  as ''Process Payment Duty'',
convert(varchar(10),au.PmtDate,101) as ''Statement Payment Date'',
abs(datediff(day,em.RelDateTime,isnull(au.PmtDate,GETDATE()))) as ''Process and Closed'',
im.Name as ''Importer'',
Em.CustomerRef as ''Cust Reference'',	
Tr.Code as ''Carrier SCAC'',
Bl.Number as ''BL Number'',
Bl.Quantity as ''BL Quantity'',
Bl.UOM as ''UOM'',
Em.Port as ''Port'',
isnull(Bo.Type,''N/A'') as ''Bond Type'',
Em.GenMdseDesc as ''GEN Desc'',	
case when isnull(Fcl.Id,0) =0 then 
''<label><u><span class="fas fa-ban text-danger"></span> ''+Cl.name+''</u></label>''
else 
case when Fcl.Fecha_Vencimiento <= getdate()
then 
''<label><u><span class="fas fa-check-circle text-success"></span> ''+Cl.name+''</u></label>'' 
else 
''<label><u><span class="fas fa-exclamation-circle text-warning"></span>''+Cl.name+''</u></label>'' 
end 
end  as ''Customer'',
cg.Name as ''Consignee'',
''$''+convert(varchar(10),Em.EnteredValue) as ''Entere Value ($)'',	
Em.GrossWeight as ''Gross Wt (Kgs)'',	
case isnull(Em.TrailerNo,'''') when '''' then ''Vessel'' else ''Trailer'' end as ''Type Transport'',
isnull(Em.TrailerNo,Em.VesselNo) as ''Vessel No /Plates'',
Em.LocGoods as ''Loc Goods'',
case 
when Left(isnull(Fac.[Date],''0001-01-01''), 4) = ''0001'' then '''' else 
convert(varchar(10),Fac.Date,101) end as ''Date Invoice''
,isnull(fac.Number,'''') as ''Invoice Number'',
case (select count(*) from documentos where docid = Em.EntryNo and FormCode =''RBS_INV'')
when 0 then 
'''' 
else 
''<button class="btn btn-outline-primary" onclick="AbrirDocumentos(''''''+em.EntryNo+'''''',''''RBS_INV'''')"><span class="fas fa-print text-primary"></span></button>''
end as ''Attach Invoice'',
''$''+convert(varchar(10),isnull(fac.Amount,0))  as  ''Amount Invoice'' 
,'''' as ''Status Invoice'',

case (select count(*) from documentos where docid = Em.EntryNo)
when 0 then 
''<button class="btn btn-outline-danger" onclick="AbrirDocumentos(''''''+em.EntryNo+'''''',''''ALL'''')"><span class="fas fa-folder text-danger"></span></button>'' 
else 
''<button class="btn btn-outline-success" onclick="AbrirDocumentos(''''''+em.EntryNo+'''''',''''ALL'''')"><span class="fas fa-folder"></span></button>'' 
end as ''General Documents'',
abs(datediff(day,em.RelDateTime, 
case 
when Left(isnull(Fac.[Date],''0001-01-01''), 4) = ''0001'' then  GETDATE() 
else Fac.[Date] end
)) as ''Process Billed''
FROM EmbarquesRecientes em
LEFT JOIN DocumentosAgregados da ON em.EntryNo = da.docid
LEFT JOIN EntrySummRespRecientes erm ON em.EntryNo = erm.EntryNo AND erm.rn = 1
LEFT JOIN FacturasRecientes fac ON em.InvoiceID = fac.ID AND fac.rn = 1
left join Importadores Im on Em.ImporterIdJ = Im.Idj
left join Clientes Cl on Em.CustomerIdJ = Cl.Idj
left join Consignatarios Cg on Em.ConsigneeIdJ = Cg.Idj
left join Transportista Tr on Em.CarrierIDJ = Tr.Idj
left join BillOfLadings Bl on Em.BillOfLadingID = Bl.ID
left join Bond Bo on Em.BondID =Bo.ID
left join CargoRelResp Crm on Em.EntryNo = Crm.EntryNo
left join CargoRelStatusNotif Cnm on Em.EntryNo = Cnm.EntryNo
LEFT JOIN BillEventDatumRecientes bld ON em.EntryNo = bld.EntryNo
left join FilesCliente Fcl on Cl.[Key]=Fcl.KeyCLiente and Fcl.TipoFile=1
left join PayEntries py on em.entryno = py.entryno
left join ACHDebitAuthResp au on py.ACHDebitAuthRespID = au.id
WHERE em.rn = 1
/*and em.Id  = (select top 1 id from Embarques where EntryNo= Em.EntryNo order by id desc)*/';
if @Tipo = 1
begin
set @StrSql = @StrSql +' AND em.CreationDate BETWEEN '''+@FechaF+' 00:00:00'' and '''+@FechaT+' 23:59:59'' '

if @NoFacturdos = 1
begin
set @StrSql = @StrSql +' AND em.InvoiceID is null'
end 

if @PorVencerSta = 1
begin
set @StrSql = @StrSql +' AND abs(datediff(day,em.RelDateTime,isnull(au.PmtDate,GETDATE()))) > 5 and convert(varchar(10),au.PmtDate,101) is null   '
end 

if Len(@ClienteCode) > 0
begin
set @StrSql = @StrSql +' AND em.CustomerIDJ in  (
select IDJ from Clientes where [key] =  '''+@ClienteCode+''')';
end 

end 
else 
begin 

if Len(@Embarque) =0
begin 
set @StrSql = @StrSql +' AND em.Traffic = '''+@Embarque+'''';
end 
else
begin 
set @StrSql = @StrSql +' AND em.EntryNo like ''%'+@Embarque+'%''';
end


end 



set @StrSql = @StrSql +' GROUP BY em.Id,em.CreationDate,em.Traffic,da.PreFileDocs,em.EntryNo,
da.PreFileDocs,em.CargoRelUser, em.CertDateTime, da.CustForm7533, em.EntryDate, em.RelDateTime, da.EManifest, Erm.StatusMsg,
em.EntrySummUser, em.TotalPayable, em.PmtDate,au.PmtDate, im.Name, em.CustomerRef, Tr.Code, bl.Number
, bl.Quantity, bl.UOM, em.Port, bo.Type, em.GenMdseDesc, fcl.ID, fcl.Fecha_vencimiento, cl.Name, cg.Name, em.EnteredValue,
em.GrossWeight, em.TrailerNo,bld.Message, em.VesselNo, em.LocGoods, fac.Date, fac.Number, fac.Amount
ORDER BY em.CreationDate asc';

print(@StrSql)
exec (@StrSql)

END
GO
GRANT EXEC ON SPS_MonitorEmbarquesDin TO Public;
GO