IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_InfoBasicallegada' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_InfoBasicallegada;
END
GO
CREATE PROCEDURE SPS_InfoBasicallegada
(
@LlegadaID  as int,
@OP as int = 1
)
WITH ENCRYPTION
AS
BEGIN

if @OP =1
begin 
select 
	reg.NumOperacion,	
	reg.NumVehiculo	,
	reg.Nombre_Chofer,
	reg.Pallets,
	reg.EsDirecto,										
	convert(varchar(10),reg.FechaReg,101) as Fecha,	
	convert(varchar(5),reg.FechaReg,108) as Hora,	
	reg.Telefono_Chofer,				
	reg.Licencia_chofer,		
	isnull(reg.Vacia,0) as Vacia,
	um.descripcion, 
	con.desc_cont, 
	tr.tranombre, 
	pat.nombre,
	anden.Anden,
	reg.PlacasTrck,
	reg.PlacasCaja,
	reg.numtruck,
	reg.sello,
	mot.Descripcion as Motivo,
	(select count(*) from Llegadas_guias_registro where id_registro = reg.id) as Guias
from Llegadas_registro reg
left join [dbo].[cto_unidad] um on reg.UmCPallet = um.id
left join [dbo].[CONTENEDORES] con  on reg.TipoVehiculo = con.clave
left join [dbo].[Transfer] tr on reg.Linea= tr.traClave
left join [dbo].[PATIO] pat on reg.PatioId=pat.id
left join [dbo].[Patio_anden] anden on reg.Dock= anden.id
left join [dbo].[cto_motivos] mot on reg.motivo = mot.id
where reg.id = @LlegadaID
end
else
begin 
select 
	reg.NumOperacion,	
	reg.NumVehiculo	,
	reg.Nombre_Chofer,
	reg.Pallets,
	reg.EsDirecto,										
	convert(varchar(10),reg.FechaReg,101) as Fecha,	
	convert(varchar(5),reg.FechaReg,108) as Hora,	
	reg.Telefono_Chofer,				
	reg.Licencia_chofer,		
	isnull(reg.Vacia,0) as Vacia,
	um.descripcion, 
	con.desc_cont, 
	tr.tranombre, 
	pat.nombre,
	anden.Anden,
	reg.PlacasTrck,
	reg.PlacasCaja,
	reg.numtruck,
	reg.sello,
	mot.Descripcion as Motivo,
	(select count(*) from Llegadas_guias_registro where id_registro = reg.id) as Guias,
	mots.Descripcion as Motivo_Salida,
	convert(varchar(10),s.fechareg,101) as Fecha_Salida,
	convert(varchar(5),s.fechareg,108) as Hora_Salida,
	case isnull(s.Caja,'') when '' then 'N/A' else s.Caja end as caja_Salida,
	case isnull(s.Placa_caja,'') when '' then 'N/A' else s.Placa_caja end as Placa_cajaSalida,
	case isnull(cons.desc_cont,'')when '' then 'N/A' else  cons.desc_cont end as TipoCajaSalida,
	s.Truck as truckSalida,
	s.Placa_truck as PlacaTruckSalida,
	case isnull(s.Sello,'') when '' then 'N/A' else s.Sello end as SelloSalida,
	 isnull(s.Vacia,0) as VaciaSalida,
	case isnull(s.Oc,'') when '' then 'N/A' else  s.Oc end as OcSalida,
	s.PassOut as NoSalida,
   trs.tranombre as LineaSalida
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
where s.id = @LlegadaID

end 



END
GO
GRANT EXEC ON SPS_InfoBasicallegada TO Public;
GO