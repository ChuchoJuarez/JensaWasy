IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_AnidadaPalletInfo' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_AnidadaPalletInfo;
END
GO
CREATE PROCEDURE SPS_AnidadaPalletInfo
(
	@ControlS varchar(35) ='',
	@ControlSalida varchar(35) =''
)
WITH ENCRYPTION
AS

BEGIN
select 	
				i.no_parte as 'Part',i.descripcion as 'Descrption',i.peso as 'Weigth',U.descripcion as Unit,sum(i.Cantidad_Salida) as Qty
				from  inventarioDesalida i
				LEFT JOIN cto_unidad U ON U.ID = i.unidad
				where i.no_pallet = @ControlS
				group by i.no_parte, i.descripcion, i.peso, u.descripcion
END
GO
GRANT EXEC ON SPS_AnidadaPalletInfo TO Public;
GO