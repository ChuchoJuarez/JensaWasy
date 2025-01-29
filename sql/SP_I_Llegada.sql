IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_I_Llegada' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_I_Llegada;
END
GO
CREATE PROCEDURE SP_I_Llegada
(
@NumOperacion as varchar(15),
@NumVehiculo as varchar(10),
@TipoVehiculo as int,			
@Linea as int,
@Nombre_Chofer as varchar(80),
@Pallets as int,
@Dock as varchar(35),
@EsDirecto as int,
@EsVacio as int,
@PatioId as int,
@Telefono_Chofer as varchar(50),
@Licencia_chofer as varchar(50),
@NumVehiculoTrk as varchar(20),
@UmCPallet as int
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  
DECLARE @ID BIGINT
		Insert into Llegadas_registro (
				[NumOperacion],
				[NumVehiculo],
				[TipoVehiculo],			
				[Linea],
				[Nombre_Chofer],
				[Pallets],
				[Dock],
				[EsDirecto],
				[PatioId],
				[Telefono_Chofer],
				[Licencia_chofer],
				[UmCPallet],
				[Vacia],
				[PlacasTrck]
				)
				values (
				@NumOperacion ,
				@NumVehiculo ,
				@TipoVehiculo ,			
				@Linea ,
				@Nombre_Chofer ,
				@Pallets ,
				@Dock ,
				@EsDirecto ,
				@PatioId ,
				@Telefono_Chofer ,
				@Licencia_chofer ,
				@UmCPallet ,
				@EsVacio,
				@NumVehiculoTrk
				)
				SELECT @ID = SCOPE_IDENTITY()

				Select 1 as Exito,convert(varchar(10),@ID)+ '-Register is successfully' as Descripcion
COMMIT TRANSACTION 
END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON SP_I_Llegada TO Public;
GO