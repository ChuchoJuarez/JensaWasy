IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_MonitorEmbarquesGraf' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_MonitorEmbarquesGraf;
END
GO
CREATE PROCEDURE SPS_MonitorEmbarquesGraf
(
 @Tipo  as int,
 @FechaF as varchar(10),
 @FechaT as varchar(10),
 @PedEmbID  as int,
 @Embarque as varchar(20)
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
isnull(em.EntrySummUser,'') as 'User',
case SUBSTRING(Em.EntryNo ,0,4)  when 'EEE' then 'Pre-File'
else '?' end as 'Name Document',
--'?' as 'Date (PRE-FILE)',	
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
--'?' as 'Due Date Pre-File',	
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
Em.EnteredValue as 'Entere Value ($)',	
Em.GrossWeight as 'Gross Wt (Kgs)',	
isnull(Em.TrailerNo,Em.VesselNo) as 'Vessel/Conv',
/*'' as 'Export CO	',
'' as 'Origin CO	',
'' as 'US PORT UNLD	',*/
Em.LocGoods as 'Loc Goods',
'<button class="btn btn-outline-primary" onclick="AbrirDocumentos('''+Em.EntryNo+''')"><span class="fas fa-folder text-primary"></span></button>' as 'Documents'
/*,'' as 'HTS	',
'' as 'FTA	',
'' as 'Description	',
'' as 'Value ($)	',
'' as 'Quantity 1	',
'' as 'Cargo Release ',
'' as 'Status Notification	',
'' as 'Date of Bill on file	',
'' as 'Time Bill on File	',
'' as 'Status Notification	',
'' as 'Date to Realsed',
'' as 'Time Released',	
'' as 'FDA'*/
from Embarques Em
left join Importadores Im on Em.ImporterIdJ = Im.Idj
left join Clientes Cl on Em.CustomerIdJ = Cl.Idj
left join Consignatarios Cg on Em.ConsigneeIdJ = Cg.Idj
left join Transportista Tr on Em.CarrierIDJ = Tr.Idj
left join BillOfLadings Bl on Em.BillOfLadingID = Bl.ID
left join Bond Bo on Em.BondID =Bo.ID
left join EntrySummResp Erm on Em.EntryNo = Erm.EntryNo
left join CargoRelResp Crm on Em.EntryNo = Crm.EntryNo
where convert(date,em.EntryDate)  between @FechaF and @FechaT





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
--'?' as 'Date (PRE-FILE)',	
Em.EntryNo as 'Entry Number',
convert(varchar(10),Em.EntryDate,120) as 'Entry Date',
convert(varchar(5),Em.RelDateTime,108)  as 'Time File',
Erm.StatusMsg as 'Entry Summary Response',
convert(varchar(10),Em.AcceptedDate,101) as 'Accepted Date',
convert(varchar(5),Em.AcceptedDate,108) as 'Accepted Time',
'<button class="btn btn-outline-danger" onclick="AbrirDocumentos('''+Em.EntryNo+''',1)"><span class="far fa-file-pdf text-danger"></span></button>' as 'Cust Form 7533',
datediff(day,em.RelDateTime, GETDATE() ) as 'Process Due/Pre-File', 
'<button class="btn btn-outline-warning" onclick="AbrirDocumentos('''+Em.EntryNo+''',1)"><span class="far fa-file-pdf text-warning"></span></button>' as 'E manifest',
'<button class="btn btn-outline-success" onclick="AbrirDocumentos('''+Em.EntryNo+''',1)"><span class="far fa-file-pdf text-success"></span></button>' as 'Notice Arrival (APHIS)',
'<button class="btn btn-outline-primary" onclick="AbrirDocumentos('''+Em.EntryNo+''',1)"><span class="fas fa-archive text-primary"></span></button>' as 'DIS',
/*,'' as 'HTS	',*/
isnull(Crm.StatusMsg,'---') as 'Cargo Release Response',
'?' as 'Date Cargo Release',
'?' as 'Time Release',
--'?' as 'Due Date Pre-File',	
im.Name as 'Importer',
Em.CustomerRef as 'Cust Reference',	
Tr.Code as 'Carrier SCAC',
Bl.Number as 'BL Number	',
Bl.Quantity as 'BL Quantity',
Bl.UOM as 'UOM',
Em.Port as 'Port',
isnull(Bo.Type,'N/A') as 'Bond Type',
Em.GenMdseDesc as 'GEN Desc',	
cl.Name as 'Customer',
cg.Name as 'Consignee',
'?' as 'Manuf ID',
Em.EnteredValue as 'Entere Value ($)',	
Em.GrossWeight as 'Gross Wt (Kgs)',	
isnull(Em.TrailerNo,Em.VesselNo) as 'Vessel/Conv',
/*'' as 'Export CO	',
'' as 'Origin CO	',
'' as 'US PORT UNLD	',*/
Em.LocGoods as 'Loc Goods',
'<button class="btn btn-outline-primary" onclick="AbrirDocumentos('''+Em.EntryNo+''')"><span class="fas fa-folder text-primary"></span></button>' as 'Documents'/*,'' as 'HTS	',
'' as 'FTA	',
'' as 'Description	',
'' as 'Value ($)	',
'' as 'Quantity 1	',
'' as 'Cargo Release ',
'' as 'Status Notification	',
'' as 'Date of Bill on file	',
'' as 'Time Bill on File	',
'' as 'Status Notification	',
'' as 'Date to Realsed',
'' as 'Time Released',	
'' as 'FDA'*/
from Embarques Em
left join Importadores Im on Em.ImporterIdJ = Im.Idj
left join Clientes Cl on Em.CustomerIdJ = Cl.Idj
left join Consignatarios Cg on Em.ConsigneeIdJ = Cg.Idj
left join Transportista Tr on Em.CarrierIDJ = Tr.Idj
left join BillOfLadings Bl on Em.BillOfLadingID = Bl.ID
left join Bond Bo on Em.BondID =Bo.ID
left join EntrySummResp Erm on Em.EntryNo = Erm.EntryNo
left join CargoRelResp Crm on Em.EntryNo = Crm.EntryNo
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
select ID,	DocType,	FormCode,	FileName from [dbo].[Documentos] where DocId = @Embarque
end 
else if @Tipo=5
begin
select FormContent,MIMEType from [dbo].[Documentos] where ID = @PedEmbID
end 
else if @Tipo=6
begin
SELECT SUM(CASE when SUBSTRING(EntryNo ,0,4) = 'EEE' THEN 1 ELSE 0 END) as 'PreFiles'
    ,  SUM(CASE when SUBSTRING(EntryNo ,0,4) = 'S94' THEN 1 ELSE 0 END) as 'Shipper'
	,  SUM(CASE when SUBSTRING(EntryNo ,0,4) = 'INB' THEN 1 ELSE 0 END) as 'Inbond'
	,  SUM(CASE when SUBSTRING(EntryNo ,0,4) = 'XXX' THEN 1 ELSE 0 END) as 'ISF'
	,isnull(EntrySummUser,'No data') as Usern
FROM Embarques
where convert(date,EntryDate)  between @FechaF and @FechaT
group by EntrySummUser
end 
else 
begin 
Select '' as Otros
end 
END
GO
GRANT EXEC ON SPS_MonitorEmbarques TO Public;
GO