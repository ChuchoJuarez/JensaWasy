IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_MonitorDescargos' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_MonitorDescargos;
END
GO
CREATE PROCEDURE SPS_MonitorDescargos
(
     @fechaInicio SMALLDATETIME = ''
    ,@fechaFinal SMALLDATETIME = ''
)
WITH ENCRYPTION
AS
BEGIN
	select
	reg.id as 'ID',
	reg.NumOperacion as 'Pass IN',	
	reg.Nombre_Chofer as 'Driver',
	/*reg.Licencia_chofer as 'License',	
	reg.Telefono_Chofer as 'Phone',	*/			
	reg.numtruck  as 'Truck' ,
	reg.PlacasTrck as 'Truck Plates',
	isnull(reg.NumVehiculo,'N/A')	as 'Trailer',
	isnull(reg.PlacasCaja,'N/A') as 'Trailer Plates',
	isnull(con.desc_cont,'N/A') as 'Type', 
	tr.tranombre as 'Carrier', 
	convert(varchar(10),reg.FechaReg,101)+' '+convert(varchar(5),reg.FechaReg,108) as Arrival,	
	--mot.Descripcion as Reason,
	isnull(reg.Pallets,0) as Qty,				
	isnull(um.descripcion,'N/A') 'Bundle', 
	isnull(reg.sello,'N/A') as Seal,	
	pat.nombre as 'Yard',
	anden.Anden as 'Dock',
	case when Inicia_descargo is null then	'<button type="button" class="btn btn-primary" 
	  onclick="Descargos('+convert(varchar(10),reg.id)+','+convert(varchar(10),isnull(reg.Bodega_Id,1))+',0,'''+reg.NumOperacion+''')">
	  <span class="fas fa-play"></span></button>'
	else convert(varchar(10),Inicia_descargo,101)+' '+
	convert(varchar(5),Inicia_descargo,108) end as 'Start',
	case when User_ini_descargo is null then '' 
	else ui.Nombre end as 'Start User',
	case when (Fecha_descargo is null and Inicia_descargo is not null)
	then '<button type="button" class="btn btn-success" 
	  onclick="Descargos('+convert(varchar(10),reg.id)+','+convert(varchar(10),isnull(reg.Bodega_Id,1))+',1,'''+reg.NumOperacion+''')">
	  <span class="fas fa-check-square"></span></button>'
	else convert(varchar(10),Fecha_descargo,101)+' '+
	convert(varchar(5),Fecha_descargo,108) end as 'Completed',
	case when User_ini_descargo is null then '' 
	else uf.Nombre end as 'Finish User'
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
left join [dbo].[Usuarios_general] ui on reg.User_ini_descargo = ui.id
left join [dbo].[Usuarios_general] uf on reg.User_descargo = uf.id
where (reg.FechaReg BETWEEN @fechaInicio + '00:00:00' AND @fechaFinal + '23:59:59' ) and
(reg.Vacia = 0) /*and (isnull(reg.Descargada,0) = 0) and reg.motivo = 2*/




END
GO
GRANT EXEC ON SPS_MonitorDescargos TO Public;
GO