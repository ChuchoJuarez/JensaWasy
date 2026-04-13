IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_MonitorLlegadas' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_MonitorLlegadas;
END
GO
CREATE PROCEDURE SPS_MonitorLlegadas
(
     @fechaInicio SMALLDATETIME = ''
    ,@fechaFinal SMALLDATETIME = ''
	,@Opcion  int
	,@IdSalida  int
)
WITH ENCRYPTION
AS
BEGIN

if @Opcion = 1	
begin		
select distinct '' as '<span class="fas fa-info-circle"></span>',
	reg.id as 'ID',
	reg.NumOperacion as 'Pass IN',	
	reg.Nombre_Chofer as 'Driver',
	reg.Licencia_chofer as 'License',	
	reg.Telefono_Chofer as 'Phone',				
	reg.numtruck  as 'Truck' ,
	reg.PlacasTrck as 'Truck Plates',
	isnull(reg.NumVehiculo,'N/A')	as 'Trailer',
	isnull(reg.PlacasCaja,'N/A') as 'Trailer Plates',
	isnull(con.desc_cont,'N/A') as 'Type', 
	tr.tranombre as 'Carrier', 
	convert(varchar(10),reg.FechaReg,101)+' '+convert(varchar(5),reg.FechaReg,108) as Arrival,	
	mot.Descripcion as Reason,
	case(isnull(reg.Vacia,0)) when 1 then 'EMPTY' else 'LOADED' end as 'Arrival Status',
	isnull(reg.Pallets,0) as Qty,				
	isnull(um.descripcion,'N/A') 'Bundle', 
	isnull(reg.sello,'N/A') as Seal,	
	pat.nombre as 'Yard',
	anden.Anden as 'Dock',
	'' as 'Print Gate Pass',
	(select count(*) from Llegadas_guias_registro where id_registro = reg.id) as Trackings,
	(select count(*) from [llegadas_files] where LlegadaId = reg.id) as Docs,
	isnull(reg.salio,0) as 'Exit',
	isnull(s.PassOut,'') as 'Pass OUT',
	isnull(mots.Descripcion,'') as 'Reason Out',
	convert(varchar(10),s.fechareg,101) +' '+convert(varchar(5),s.fechareg,108) as Dispatch,
	case isnull(s.Caja,'') when '' then 'N/A' else s.Caja end as 'Out Trailer',
	case isnull(s.Placa_caja,'') when '' then 'N/A' else s.Placa_caja end as 'Out Trailer Plates',
	case isnull(cons.desc_cont,'')when '' then 'N/A' else  cons.desc_cont end as 'Out Trailer Type',
	isnull(s.Truck,'') as 'Out Truck',
	isnull(s.Placa_truck,'') as 'Out Truck Plates',
	case isnull(s.Sello,'') when '' then 'N/A' else s.Sello end as 'Out Seal',
	 isnull(s.Vacia,0) as 'Out Status',
	case isnull(s.Oc,'') when '' then 'N/A' else  s.Oc end as 'Load Order',	
   isnull(trs.tranombre, '') as 'Out Carrier',
   isnull(reg.salida,0) as 'ExitID',
reg.id as 'Comments',
reg.NumOperacion as 'CommentPassIn',
isnull(s.PassOut,'') as 'CommentPassOut',
isnull(reg.salida,0) as 'CommentExitId',
	case(isnull(reg.Vacia,0)) when 1 then 'EMPTY' else 
	case(isnull(reg.Descargada,0)) when 1 then 'EMPTY' else 
	'LOADED'  end
	end as 'Yard Status',
    case(isnull(reg.Vacia,0)) when 1 then 'N/A' else 
	case(isnull(reg.Descargada,0)) when 1 then '<span class="fas fa-check-circle text-success"></span>' else 
	'<span class="fas fa-exclamation-circle text-warning"></span>'  end
	end as 'Downloaded',
	case when (isnull(reg.Vacia,0) = 1) then 
	  DATEDIFF(day,reg.FechaReg, getdate())
	else 
	case when (isnull(reg.Descargada,0)=1 and reg.salio=0)  
	then  DATEDIFF(day,reg.FechaReg,  getdate()) else 
	''  end
	end as 'Days in yard',
    reg.id as 'Notification'
from Llegadas_registro reg
left join [dbo].[cto_unidad] um on reg.UmCPallet = um.id
left join [dbo].[CONTENEDORES] con  on reg.TipoVehiculo = con.clave
left join [dbo].[Transfer] tr on reg.Linea= tr.traClave
left join [dbo].[PATIO] pat on reg.PatioId=pat.id
left join [dbo].[Patio_anden] anden on reg.Dock= anden.id
left join [dbo].[cto_motivos] mot on reg.motivo = mot.id
left join [dbo].[Llegadas_registro_despacho] s on reg.salida = s.id
left join [dbo].[cto_motivos] mots on s.motivo = mots.id
left join [dbo].[CONTENEDORES] cons  on s.TipoCaja = cons.clave
left join [dbo].[Transfer] trs on s.Linea= trs.traClave
where (reg.FechaReg BETWEEN @fechaInicio + '00:00:00' AND @fechaFinal + '23:59:59')  or
(reg.fecha_salida BETWEEN @fechaInicio + '00:00:00' AND @fechaFinal + '23:59:59')


end
else if @Opcion = 2	
begin
select * from Llegadas_registro_despacho where id = @IdSalida
end 

else if @Opcion = 3	
begin
select * from Llegadas_guias_registro where id = @IdSalida
end 

else if @Opcion = 4	
begin
select ll.id as ID, pf.Descripcion as Tfile, ll.FileNamedoc as 'File Name'
from llegadas_files ll 
left join [cto_tipo_filespass] pf on ll.TipoFile = pf.id
where ll.LlegadaId = @IdSalida
end 

else if @Opcion = 5	
begin
select [base64] as 'FormContent'
from llegadas_files  
where id = @IdSalida
end 

else if @Opcion = 6
begin
select (select count(anden)
from Patio_anden) as Total,
(select COUNT(anden)
from Patio_anden where Ocupado = 1) as Ocupado
end 

else if @Opcion = 7
begin


select distinct '' as '<span class="fas fa-info-circle"></span>',
	reg.id as 'ID',
	reg.NumOperacion as 'Pass IN',	
	reg.Nombre_Chofer as 'Driver',
	reg.Licencia_chofer as 'License',	
	reg.Telefono_Chofer as 'Phone',				
	reg.numtruck  as 'Truck' ,
	reg.PlacasTrck as 'Truck Plates',
	isnull(reg.NumVehiculo,'N/A')	as 'Trailer',
	isnull(reg.PlacasCaja,'N/A') as 'Trailer Plates',
	isnull(con.desc_cont,'N/A') as 'Type', 
	tr.tranombre as 'Carrier', 
	convert(varchar(10),reg.FechaReg,101)+' '+convert(varchar(5),reg.FechaReg,108) as Arrival,	
	mot.Descripcion as Reason,
	case(isnull(reg.Vacia,0)) when 1 then 'EMPTY' else 'LOADED' end as 'Arrival Status',
	isnull(reg.Pallets,0) as Qty,				
	isnull(um.descripcion,'N/A') 'Bundle', 
	isnull(reg.sello,'N/A') as Seal,	
	pat.nombre as 'Yard',
	anden.Anden as 'Dock',
	'' as 'Print Gate Pass',
	(select count(*) from Llegadas_guias_registro where id_registro = reg.id) as Trackings,
	(select count(*) from [llegadas_files] where LlegadaId = reg.id) as Docs,
	isnull(reg.salio,0) as 'Exit',
	isnull(s.PassOut,'') as 'Pass OUT',
	isnull(mots.Descripcion,'') as 'Reason Out',
	convert(varchar(10),s.fechareg,101) +' '+convert(varchar(5),s.fechareg,108) as Dispatch,
	case isnull(s.Caja,'') when '' then 'N/A' else s.Caja end as 'Out Trailer',
	case isnull(s.Placa_caja,'') when '' then 'N/A' else s.Placa_caja end as 'Out Trailer Plates',
	case isnull(cons.desc_cont,'')when '' then 'N/A' else  cons.desc_cont end as 'Out Trailer Type',
	isnull(s.Truck,'') as 'Out Truck',
	isnull(s.Placa_truck,'') as 'Out Truck Plates',
	case isnull(s.Sello,'') when '' then 'N/A' else s.Sello end as 'Out Seal',
	 isnull(s.Vacia,0) as 'Out Status',
	case isnull(s.Oc,'') when '' then 'N/A' else  s.Oc end as 'Load Order',	
   isnull(trs.tranombre, '') as 'Out Carrier',
   isnull(reg.salida,0) as 'ExitID',
reg.id as 'Comments',
reg.NumOperacion as 'CommentPassIn',
isnull(s.PassOut,'') as 'CommentPassOut',
isnull(reg.salida,0) as 'CommentExitId',
	case(isnull(reg.Vacia,0)) when 1 then 'EMPTY' else 
	case(isnull(reg.Descargada,0)) when 1 then 'EMPTY' else 
	'LOADED'  end
	end as 'Yard Status',
    case(isnull(reg.Vacia,0)) when 1 then 'N/A' else 
	case(isnull(reg.Descargada,0)) when 1 then '<span class="fas fa-check-circle text-success"></span>' else 
	'<span class="fas fa-exclamation-circle text-warning"></span>'  end
	end as 'Downloaded',
	case when (isnull(reg.Vacia,0) = 1) then 
	  DATEDIFF(day,reg.FechaReg, getdate())
	else 
	case when (isnull(reg.Descargada,0)=1 and reg.salio=0)  
	then  DATEDIFF(day,reg.FechaReg,  getdate()) else 
	''  end
	end as 'Days in yard',
    reg.id as 'Notification',
	reg.Linea as LineaID
from Llegadas_registro reg
left join [dbo].[cto_unidad] um on reg.UmCPallet = um.id
left join [dbo].[CONTENEDORES] con  on reg.TipoVehiculo = con.clave
left join [dbo].[Transfer] tr on reg.Linea= tr.traClave
left join [dbo].[PATIO] pat on reg.PatioId=pat.id
left join [dbo].[Patio_anden] anden on reg.Dock= anden.id
left join [dbo].[cto_motivos] mot on reg.motivo = mot.id
left join [dbo].[Llegadas_registro_despacho] s on reg.salida = s.id
left join [dbo].[cto_motivos] mots on s.motivo = mots.id
left join [dbo].[CONTENEDORES] cons  on s.TipoCaja = cons.clave
left join [dbo].[Transfer] trs on s.Linea= trs.traClave
where reg.ID = @IdSalida;

end 

END
GO
GRANT EXEC ON SPS_MonitorLlegadas TO Public;
GO