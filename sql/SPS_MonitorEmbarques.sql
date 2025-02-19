IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_MonitorEmbarques' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_MonitorEmbarques;
END
GO
CREATE PROCEDURE SPS_MonitorEmbarques
(
 @Tipo  as int,
 @FechaF as varchar(10),
 @FechaT as varchar(10),
 @PedEmbID  as int,
 @Embarque as varchar(20)='',
 @Clave as varchar(20)=''
)
WITH ENCRYPTION
AS
BEGIN

if @Tipo=1
begin 
 	
select distinct
'' as '<span class="fas fa-eye"></span>',
em.Id as EmbarqueID,
convert(varchar(10),Em.CreationDate,101) as 'Date',
convert(varchar(5),Em.CreationDate,108) as 'Time',
Em.Traffic as 'Traffic Number',
case (select count(*) from documentos where docid = Em.EntryNo and  FormCode in('RBSCERO','RBSMANI','RBSINVO'))
when 3 then 
'<button class="btn btn-success" onclick="AbrirDocumentos('''+Em.EntryNo+''',''PRE'')"><span class="fas fa-folder"></span></button>'
when 2 then 
'<button class="btn btn-warning" onclick="AbrirDocumentos('''+Em.EntryNo+''',''PRE'')"><span class="fas fa-folder"></span></button>' 
else 
'<button class="btn btn-danger" onclick="AbrirDocumentos('''+Em.EntryNo+''',''PRE'')"><span class="fas fa-folder"></span></button>' 
end as 'Docs-Pre-file',
isnull(em.CargoRelUser,'') as 'User',
case SUBSTRING(Em.EntryNo ,0,4)  when 'EEE' then 'Pre-File'
else '?' end as 'Name Document',
Em.EntryNo as 'Entry Number',
convert(varchar(10),Em.CertDateTime,101) as 'Entry Date',
convert(varchar(5),Em.CertDateTime,108)   as 'Time File',
'<button class="btn btn-outline-danger" onclick="AbrirDocumentos('''+Em.EntryNo+''',''RBS_7533'')"><span class="far fa-file-pdf text-danger"></span></button>' as 'Cust Form 7533',
datediff(day, isnull(em.CertDateTime,GETDATE()),Em.EntryDate ) as 'Process Due/Pre-File', 
'<button class="btn btn-outline-warning" onclick="AbrirDocumentos('''+Em.EntryNo+''',''MANI'')"><span class="far fa-file-pdf text-warning"></span></button>' as 'E-manifest',
case Erm.StatusMsg when 'Bill on File' then '<span class="far fa-check-circle text-success"></span>' else '<span class="far fa-circle text-success"></span>' end as 'Bill on File',
CONVERT(VARCHAR(10), em.RelDateTime, 101) + ' ' + CONVERT(VARCHAR(8),  em.RelDateTime, 108) as 'Notice Arrival',
'<button class="btn btn-outline-primary" onclick="AbrirDocumentos('''+Em.EntryNo+''',''CUST'')"><span class=" fas fa-archive text-primary"></span></button>' as 'Docs Custom',
CONVERT(VARCHAR(10), em.RelDateTime, 101) + ' ' + CONVERT(VARCHAR(8),  em.RelDateTime, 108) as 'Release Date(Custom)',
--Erm.StatusMsg as 'Pre-File 7533',
--convert(varchar(10),Em.AcceptedDate,101) as 'Accepted Date',
--convert(varchar(5),Em.AcceptedDate,108) as 'Accepted Time',
isnull(em.EntrySummUser,'') as 'Es User',
convert(varchar(10),Em.RelDateTime,101) as 'Date Cargo Release',
convert(varchar(10),Em.RelDateTime,108) as 'Time Release',
isnull(Erm.StatusMsg ,
case isnull(convert(varchar(10),Em.RelDateTime,101),'') when '' then '' else 'ACCEPTED' end
) as 'Entry Summary Response',
'<button class="btn btn-info" onclick="AbrirDocumentos('''+Em.EntryNo+''',''CBP20'')"><span class="far fa-file-pdf "></span></button>' as 'Summary Acepted 7501',
--isnull(Crm.StatusMsg,'---') as 'Entry Summary Response',
isnull(em.TotalPayable,'') as 'Total Aumont Duties',
convert(varchar(10),Em.PmtDate,101) as 'Payment Date (Duty)',
--datediff(day,em.PmtDate, GETDATE() )  as 'Process Payment Duty',
datediff(day,em.RelDateTime,em.PmtDate )  as 'Process Payment Duty',
datediff(day,em.RelDateTime,isnull(au.PmtDate,GETDATE())) as 'Process Payment and Closed',
im.Name as 'Importer',
Em.CustomerRef as 'Cust Reference',	
Tr.Code as 'Carrier SCAC',
Bl.Number as 'BL Number',
Bl.Quantity as 'BL Quantity',
Bl.UOM as 'UOM',
Em.Port as 'Port',
isnull(Bo.Type,'N/A') as 'Bond Type	',
Em.GenMdseDesc as 'GEN Desc',	
case when isnull(Fcl.Id,0) =0 then 
'<label><u><span class="fas fa-ban text-danger"></span> '+Cl.name+'</u></label>'
else 
case when Fcl.Fecha_Vencimiento <= getdate()
then 
'<label><u><span class="fas fa-check-circle text-success"></span> '+Cl.name+'</u></label>' 
else 
'<label><u><span class="fas fa-exclamation-circle text-warning"></span> '+Cl.name+'</u></label>' 
end 
end  as 'Customer',
cg.Name as 'Consignee',
--'?' as 'Manuf ID',
'$'+convert(varchar(10),Em.EnteredValue) as 'Entere Value ($)',	
Em.GrossWeight as 'Gross Wt (Kgs)',	
case isnull(Em.TrailerNo,'') when '' then 'Vessel' else 'Trailer' end as 'Type Transport',
isnull(Em.TrailerNo,Em.VesselNo) as 'Vessel No /Plates',
Em.LocGoods as 'Loc Goods',
case 
when Left(isnull(Fac.[Date],'0001-01-01'), 4) = '0001' then '' else 
convert(varchar(10),Fac.Date,101) end as 'Date Invoice'
,isnull(fac.Number,'') as 'Invoice Number'
,'<button class="btn btn-outline-primary" onclick="AbrirDocumentos('''+Em.EntryNo+''',''RBS_INV'')"><span class="fas fa-print text-primary"></span></button>' as 'Attach Invoice'
,'$'+convert(varchar(10),isnull(fac.Amount,0))  as 'Amount Invoice'
,'' as 'Status Invoice',
'<button class="btn btn-outline-primary" onclick="AbrirDocumentos('''+Em.EntryNo+''',''ALL'')"><span class="fas fa-folder text-primary"></span></button>' as 'General Documents',
datediff(day,em.RelDateTime, 
case 
when Left(isnull(Fac.[Date],'0001-01-01'), 4) = '0001' then  GETDATE() 
else Fac.[Date] end
) as 'Process Billed',
convert(varchar(10),au.PmtDate,101) as 'Statement Date'
from Embarques Em
left join Importadores Im on Em.ImporterIdJ = Im.Idj
left join Clientes Cl on Em.CustomerIdJ = Cl.Idj
left join Consignatarios Cg on Em.ConsigneeIdJ = Cg.Idj
left join Transportista Tr on Em.CarrierIDJ = Tr.Idj
left join BillOfLadings Bl on Em.BillOfLadingID = Bl.ID
left join Bond Bo on Em.BondID =Bo.ID
left join EntrySummResp Erm on Em.EntryNo = Erm.EntryNo
left join CargoRelResp Crm on Em.EntryNo = Crm.EntryNo
left join Facturas Fac on em.InvoiceID=FAC.ID
left join FilesCliente Fcl on Cl.[Key]=Fcl.KeyCLiente and Fcl.TipoFile=1
left join PayEntries py on em.entryno = py.entryno
left join ACHDebitAuthResp au on py.ACHDebitAuthRespID = au.id
where convert(date,em.EntryDate)  between @FechaF and @FechaT
and em.Id  = (select top 1 id from Embarques where EntryNo= Em.EntryNo order by id desc)
order by 'Date'


end 
else if @Tipo=2
begin 

select distinct
'' as '<span class="fas fa-eye"></span>',
em.Id as EmbarqueID,

convert(varchar(10),Em.CreationDate,101) as 'Date',
convert(varchar(5),Em.CreationDate,108) as 'Time',
Em.Traffic as 'Traffic Number',
isnull(em.EntrySummUser,'') as 'User',
case SUBSTRING(Em.EntryNo ,0,4)  when 'EEE' then 'Pre-File'
else '?' end as 'Name Document',
Em.EntryNo as 'Entry Number',
convert(varchar(10),Em.EntryDate,101) as 'Entry Date',
convert(varchar(5),Em.RelDateTime,108)  as 'Time File',
Erm.StatusMsg as 'Entry Summary Response',
convert(varchar(10),Em.AcceptedDate,101) as 'Accepted Date',
convert(varchar(5),Em.AcceptedDate,108) as 'Accepted Time',
'<button class="btn btn-outline-danger" onclick="AbrirDocumentos('''+Em.EntryNo+''',1)"><span class="far fa-file-pdf text-danger"></span></button>' as 'Cust Form 7533',
datediff(day,em.RelDateTime, GETDATE() ) as 'Process Due/Pre-File', 
'<button class="btn btn-outline-warning" onclick="AbrirDocumentos('''+Em.EntryNo+''',1)"><span class="far fa-file-pdf text-warning"></span></button>' as 'E-manifest',
'<button class="btn btn-outline-success" onclick="AbrirDocumentos('''+Em.EntryNo+''',1)"><span class="far fa-file-pdf text-success"></span></button>' as 'Notice Arrival (APHIS)',
'<button class="btn btn-outline-primary" onclick="AbrirDocumentos('''+Em.EntryNo+''',1)"><span class=" fas fa-archive text-primary"></span></button>' as 'DIS',
isnull(Crm.StatusMsg,'---') as 'Cargo Release Response',
'?' as 'Date Cargo Release',
'?' as 'Time Release',
im.Name as 'Importer',
Em.CustomerRef as 'Cust Reference',	
Tr.Code as 'Carrier SCAC',
Bl.Number as 'BL Number',
Bl.Quantity as 'BL Quantity',
Bl.UOM as 'UOM',
Em.Port as 'Port',
isnull(Bo.Type,'N/A') as 'Bond Type	',
Em.GenMdseDesc as 'GEN Desc',	
cl.Name as 'Customer',
cg.Name as 'Consignee',
'?' as 'Manuf ID',
'$'+convert(varchar(10),Em.EnteredValue) as 'Entere Value ($)',	
Em.GrossWeight as 'Gross Wt (Kgs)',	
isnull(Em.TrailerNo,Em.VesselNo) as 'Vessel/Conv',
Em.LocGoods as 'Loc Goods',
'<button class="btn btn-outline-primary" onclick="AbrirDocumentos('''+Em.EntryNo+''')"><span class="fas fa-folder text-primary"></span></button>' as 'Documents'
,convert(varchar(10),Fac.Date,101) as 'Date Invoice'
,isnull(fac.Number,'') as 'Invoice Number'
,'<button class="btn btn-outline-primary" onclick="AbrirDocumentos('''+Em.EntryNo+''')"><span class="fas fa-print text-primary"></span></button>' as 'Attach Invoice'
,'$'+convert(varchar(10),isnull(fac.Amount,0))  as 'Amount Invoice'
,'Payment' as 'Status Invoice'
from Embarques Em
left join Importadores Im on Em.ImporterIdJ = Im.Idj
left join Clientes Cl on Em.CustomerIdJ = Cl.Idj
left join Consignatarios Cg on Em.ConsigneeIdJ = Cg.Idj
left join Transportista Tr on Em.CarrierIDJ = Tr.Idj
left join BillOfLadings Bl on Em.BillOfLadingID = Bl.ID
left join Bond Bo on Em.BondID =Bo.ID
left join EntrySummResp Erm on Em.EntryNo = Erm.EntryNo
left join CargoRelResp Crm on Em.EntryNo = Crm.EntryNo
left join Facturas Fac on em.InvoiceID=FAC.ID
where convert(date,em.EntryDate)  between @FechaF and @FechaT

end 

else if @Tipo=3
begin 
select ExporCo as 'Expor CO',
OriginCo as 'Origin CO',
MID as 'MID', 
Hts as 'HTS',
FTA as 'FTA', 
Description as 'Description',
Value as 'Value', 
Qty1 as 'Qty 1'
from [dbo].[Mercancias]
where EmbarqueID = @PedEmbID
end 
else if @Tipo=4
begin

if @Clave = 'PRE'
begin 
select ID,	DocType,	FormCode,	FileName from [dbo].[Documentos] where DocId = @Embarque and FormCode like 'RBS%' and FormContent is not null
end 
else if  @Clave = 'CUST'
begin 
select ID,	DocType,	FormCode,	FileName from [dbo].[Documentos] where DocId = @Embarque and FormCode like 'CBP%' and FormContent is not null
end 
else 
begin
select ID,	DocType,	FormCode,	FileName from [dbo].[Documentos] where DocId = @Embarque and FormContent is not null
end

end 
else if @Tipo=5
begin
select FormContent,MIMEType from [dbo].[Documentos] where ID = @PedEmbID and FormContent is not null
end 
else if @Tipo=55
begin
select top 1 FormContent,MIMEType from [dbo].[Documentos] where DocId = @Embarque and FormCode =@Clave and FormContent is not null order by id desc
end 
else if @Tipo=6
begin
SELECT SUM(CASE when SUBSTRING(EntryNo ,0,4) = 'EEE' THEN 1 ELSE 0 END) as 'PreFiles'
    ,  SUM(CASE when SUBSTRING(EntryNo ,0,4) = 'S94' THEN 1 ELSE 0 END) as 'Shipper'
	,  SUM(CASE when SUBSTRING(EntryNo ,0,4) = 'INB' THEN 1 ELSE 0 END) as 'Inbond'
	,  SUM(CASE when SUBSTRING(EntryNo ,0,4) = 'XXX' THEN 1 ELSE 0 END) as 'ISF'
	,isnull(CargoRelUser,'No data') as Usern
FROM Embarques
where convert(date,EntryDate)  between @FechaF and @FechaT
group by CargoRelUser
end 
else 
begin 
Select '' as Otros
end 
END
GO
GRANT EXEC ON SPS_MonitorEmbarques TO Public;
GO