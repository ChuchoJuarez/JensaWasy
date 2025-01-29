IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_InfoBasicallegada' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_InfoBasicallegada;
END
GO
CREATE PROCEDURE SPS_InfoBasicallegada
(
@LlegadaID  as int
)
WITH ENCRYPTION
AS
BEGIN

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
	(select count(*) from Llegadas_guias_registro where id_registro = reg.id) as Guias
from Llegadas_registro reg
left join [dbo].[cto_unidad] um on reg.UmCPallet = um.id
left join [dbo].[CONTENEDORES] con  on reg.TipoVehiculo = con.clave
left join [dbo].[Transfer] tr on reg.Linea= tr.traClave
left join [dbo].[PATIO] pat on reg.PatioId=pat.id
left join [dbo].[Patio_anden] anden on reg.Dock= anden.id
where reg.id = @LlegadaID


END
GO
GRANT EXEC ON SPS_InfoBasicallegada TO Public;
GO